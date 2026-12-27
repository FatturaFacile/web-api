// <copyright file="RetryOaiInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>
/// Handles <see cref="RetryOaiInvoiceCommand"/>. A fiscal document must not be submitted twice: only a transmission that
/// failed without an identifier can be queued again, a failure that may have delivered it needs a confirmation, and a
/// document already known to the service under the same number and date is refused.
/// </summary>
/// <param name="rows">The invoices.</param>
/// <param name="repository">The invoice repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetryOaiInvoiceCommandHandler(
    OaiInvoices rows,
    IRepository<OaiInvoice> repository,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<RetryOaiInvoiceCommand, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(RetryOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsDelivered(OaiInvoice twin, DateOnly? issued) =>
        twin.RemoteId is not null && twin.IssueDate == issued
        && string.Equals(twin.Direction, "outgoing", StringComparison.Ordinal)
        && !string.Equals(twin.State, OaiInvoiceStates.Error, StringComparison.Ordinal);

    private static bool SameIssuer(string? left, string? right) =>
        string.IsNullOrEmpty(left) || string.IsNullOrEmpty(right)
        || left.EndsWith(right, StringComparison.OrdinalIgnoreCase) || right.EndsWith(left, StringComparison.OrdinalIgnoreCase);

    private async Task<OaiInvoiceDto> HandleCoreAsync(RetryOaiInvoiceCommand request, CancellationToken cancellationToken)
    {
        var row = await rows.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (row is not { State: OaiInvoiceStates.Failed, RemoteId: null })
        {
            throw OaiErrors.InvoiceNotRetryable();
        }

        if (request.ConfirmNotDelivered != true && !OaiDeliveryRules.WasRefused(row.ErrorCode))
        {
            throw OaiErrors.InvoiceDeliveryUnknown();
        }

        if (await IsKnownRemotelyAsync(row, cancellationToken).ConfigureAwait(false))
        {
            throw OaiErrors.InvoiceAlreadyReceived();
        }

        row.State = OaiInvoiceStates.Queued;
        row.ErrorCode = null;
        row.ErrorMessage = null;
        row.ClaimedAt = null;
        row.NextAttemptAt = clock.UtcNow;
        row.Attempts = 0;

        // The concurrency token lets only one of two simultaneous retries through.
        row.LockVersion++;
        await rows.RecordAsync(row, "retry", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiInvoiceDto>(row);
    }

    private async Task<bool> IsKnownRemotelyAsync(OaiInvoice row, CancellationToken cancellationToken)
    {
        if (row.DocumentNumber is not { Length: > 0 } number)
        {
            return false;
        }

        var (company, country, issued) = (row.CompanyId, row.Country, row.IssueDate);
        var numbered = await repository.ListAsync(
            i => i.CompanyId == company && i.Country == country && i.DocumentNumber == number,
            cancellationToken).ConfigureAwait(false);
        return numbered.Any(t => IsDelivered(t, issued) && SameIssuer(t.FiscalId, row.FiscalId));
    }
}
