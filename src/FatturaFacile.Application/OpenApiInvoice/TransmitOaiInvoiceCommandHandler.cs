// <copyright file="TransmitOaiInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="TransmitOaiInvoiceCommand"/>.</summary>
/// <param name="repository">The invoice repository.</param>
/// <param name="rows">The invoices.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="companies">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransmitOaiInvoiceCommandHandler(
    IRepository<OaiInvoice> repository,
    OaiInvoices rows,
    OaiInvoiceTransmitter transmitter,
    ICompanyBranchProvider companies,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<TransmitOaiInvoiceCommand, bool>
{
    private const string Interrupted = "The transmission was interrupted: check at OpenAPI.com before retrying.";

    /// <inheritdoc/>
    public Task<bool> Handle(TransmitOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var row = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (row is not { IsDeleted: false, State: OaiInvoiceStates.Queued, RemoteId: null }
            || row.ClaimedAt > now - OaiInvoiceTransmitter.ClaimTimeout
            || (row.ClaimedAt is null && row.NextAttemptAt > now))
        {
            return false;
        }

        companies.SetCompanyScope(row.CompanyId, allowedCompanyIds: null);
        var abandoned = row.ClaimedAt is not null;
        row.ClaimedAt = now;
        row.LockVersion++;
        if (abandoned)
        {
            // The earlier attempt may have reached the service: it is not sent again on its own.
            await rows.FailAsync(row, "transmission_interrupted", Interrupted, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            // The concurrency token lets only one worker claim the invoice.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ConflictException)
        {
            return false;
        }

        if (abandoned)
        {
            return false;
        }

        _ = await transmitter.TransmitAsync(row, signatureUser: null, signaturePassword: null, queued: true, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
