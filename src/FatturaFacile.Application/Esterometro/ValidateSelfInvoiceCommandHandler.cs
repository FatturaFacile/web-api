// <copyright file="ValidateSelfInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="ValidateSelfInvoiceCommand"/>.</summary>
/// <param name="finder">The finder.</param>
/// <param name="finalizer">The builder of the file.</param>
/// <param name="logs">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ValidateSelfInvoiceCommandHandler(
    SelfInvoiceFinder finder,
    SelfInvoiceFinalizer finalizer,
    IRepository<SelfInvoiceSdiLog> logs,
    SelfInvoicePresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<ValidateSelfInvoiceCommand, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(ValidateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(ValidateSelfInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!SelfInvoiceStateRules.CanEdit(invoice.Status))
        {
            throw EsterometroErrors.InvalidStateTransition(invoice.Status, SelfInvoiceStatuses.Validated);
        }

        var previous = invoice.Status;
        await finalizer.ValidateAndBuildAsync(invoice, request.ReconcileVat, cancellationToken).ConfigureAwait(false);
        await logs.AddAsync(
            new SelfInvoiceSdiLog { SelfInvoiceId = invoice.Id, EventType = "VALIDATED", FromStatus = previous, ToStatus = SelfInvoiceStatuses.Validated },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }
}
