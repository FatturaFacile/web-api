// <copyright file="InvoiceMatchGrIrInvoicedQuantities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Reads the quantity of the supplier invoices per order line up to a date for the GR/IR closing (Laravel "GrIrOpenItemReader":
/// the invoices dated up to the date whose current matching run is not blocked, credit notes excluded).
/// </summary>
/// <param name="lines">The lines of the matching runs.</param>
/// <param name="runs">The matching runs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="executor">The query executor.</param>
public sealed class InvoiceMatchGrIrInvoicedQuantities(
    IRepository<InvoiceMatchLine> lines,
    IRepository<InvoiceMatchingRun> runs,
    IRepository<PassiveInvoice> invoices,
    IQueryExecutor executor) : IGrIrInvoicedQuantityReader
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, decimal>> ReadAsync(Guid tenantId, DateOnly asOf, IReadOnlyCollection<Guid> orderLineIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orderLineIds);
        return ReadCoreAsync(tenantId, asOf, [.. orderLineIds], cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ReadCoreAsync(Guid tenantId, DateOnly asOf, List<Guid> orderLineIds, CancellationToken cancellationToken)
    {
        var blocking = InvoiceMatchStatuses.Blocking;
        const string credit = PassiveInvoiceStatuses.CreditNoteDocumentType;
        var query =
            from line in lines.Query()
            join run in runs.Query() on line.RunId equals run.Id
            join invoice in invoices.Query() on run.PassiveInvoiceId equals invoice.Id
            where line.TenantId == tenantId && run.TenantId == tenantId && run.IsCurrent && !blocking.Contains(run.Status)
            where invoice.Date <= asOf && invoice.DocumentType != credit
            where line.PurchaseOrderLineId != null && orderLineIds.Contains(line.PurchaseOrderLineId.Value)
            select new { OrderLineId = line.PurchaseOrderLineId!.Value, line.InvoicedQuantity };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(r => r.OrderLineId).ToDictionary(g => g.Key, g => MatchAmounts.Round(g.Sum(r => r.InvoicedQuantity), 4));
    }
}
