// <copyright file="ReconcileSelfInvoiceVatCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="ReconcileSelfInvoiceVatCommand"/>.</summary>
/// <param name="finder">The finder.</param>
/// <param name="lines">The lines.</param>
/// <param name="reconciler">The reconciler of the VAT registers.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ReconcileSelfInvoiceVatCommandHandler(
    SelfInvoiceFinder finder,
    IRepository<SelfInvoiceLine> lines,
    SelfInvoiceVatReconciler reconciler,
    SelfInvoicePresenter presenter) : IRequestHandler<ReconcileSelfInvoiceVatCommand, SelfInvoiceDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceDto> Handle(ReconcileSelfInvoiceVatCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceDto> HandleCoreAsync(ReconcileSelfInvoiceVatCommand request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!SelfInvoiceStateRules.CanReconcile(invoice.Status))
        {
            throw EsterometroErrors.InvalidStateTransition(invoice.Status, "VAT_RECONCILED");
        }

        var rows = await lines.ListAsync(l => l.SelfInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        await reconciler.ReconcileAsync(invoice, rows, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(invoice, request.IncludeXml, cancellationToken).ConfigureAwait(false);
    }
}
