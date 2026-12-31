// <copyright file="ConsolidateDssCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="ConsolidateDssCommand"/>: counts the source documents and reconciles.</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="timeEntries">The time entries.</param>
/// <param name="movements">The stock movements.</param>
public sealed class ConsolidateDssCommandHandler(
    DssLedgerReader ledger,
    DssReconciler reconciler,
    IRepository<Invoice> invoices,
    IRepository<PrjTimeEntry> timeEntries,
    IRepository<StockMovement> movements)
    : IRequestHandler<ConsolidateDssCommand, DssConsolidationDto>
{
    /// <inheritdoc/>
    public Task<DssConsolidationDto> Handle(ConsolidateDssCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DssConsolidationDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var documents = await ledger.CountEntriesAsync(cancellationToken).ConfigureAwait(false);
        documents += await invoices.CountAsync(i => i.PostedAt != null && i.InvoiceType != InvoiceTypes.Proforma, cancellationToken).ConfigureAwait(false);
        documents += await timeEntries.CountAsync(t => t.Status == PrjTimesheetVocabulary.EntryApproved, cancellationToken).ConfigureAwait(false);
        documents += await movements.CountAsync(m => m.Type == StockMovement.Out, cancellationToken).ConfigureAwait(false);

        return new DssConsolidationDto(documents, await reconciler.ReconcileAsync(cancellationToken).ConfigureAwait(false));
    }
}
