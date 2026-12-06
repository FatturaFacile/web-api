// <copyright file="PurchaseOrderJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The numbering and the event log of the purchase orders: the gapless "purchase_order" series and the document events
/// (Laravel "ProcurementNumberingService" and "ProcurementAuditLedgerService").
/// </summary>
/// <param name="sequence">The gapless document numbers.</param>
/// <param name="events">The document event log.</param>
public sealed class PurchaseOrderJournal(IDocumentSequence sequence, IDocumentEventRecorder events)
{
    /// <summary>
    /// Reserves the next number of the series in the year of the order date.
    /// </summary>
    /// <param name="orderDate">The date of the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number, for example "PO-2026-0001".</returns>
    public Task<string> NextNumberAsync(DateOnly orderDate, CancellationToken cancellationToken) => NextCoreAsync(orderDate, cancellationToken);

    /// <summary>
    /// Records an event of an order.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="name">The event name (created, updated, submitted, approved, rejected, cancelled, sent).</param>
    /// <param name="payload">The facts of the event, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is recorded.</returns>
    public Task RecordAsync(Guid orderId, string name, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken) =>
        events.RecordAsync(DocumentTypes.PurchaseOrder, orderId, name, payload, cancellationToken);

    private async Task<string> NextCoreAsync(DateOnly orderDate, CancellationToken cancellationToken) =>
        (await sequence.NextAsync(DocumentTypes.PurchaseOrder, orderDate.Year, cancellationToken).ConfigureAwait(false)).Number;
}
