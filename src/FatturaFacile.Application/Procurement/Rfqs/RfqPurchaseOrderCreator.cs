// <copyright file="RfqPurchaseOrderCreator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Creates the draft purchase order of one winning supplier (Laravel "CreatePurchaseOrderFromAwardAction"): the order takes
/// the bid terms (currency, exchange rate, payment terms, incoterms), one line per awarded RFQ line at the net unit price of
/// the bid, and is linked to the RFQ and to the RFQ and bid lines it comes from.
/// </summary>
/// <param name="writer">The purchase order writer.</param>
/// <param name="orders">The purchase order repository.</param>
/// <param name="orderLines">The purchase order line repository.</param>
/// <param name="catalogs">The supplier catalogue repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RfqPurchaseOrderCreator(
    PurchaseOrderWriter writer,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<SupplierCatalog> catalogs,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const decimal DefaultTaxRate = 22m;

    /// <summary>
    /// Creates the order of a supplier.
    /// </summary>
    /// <param name="rfq">The awarded RFQ.</param>
    /// <param name="supplierId">The winning supplier.</param>
    /// <param name="items">The items the supplier won.</param>
    /// <param name="expectedDelivery">The delivery day the buyer asked for, if any.</param>
    /// <param name="notes">The notes of the order, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored order.</returns>
    public Task<PurchaseOrder> CreateAsync(Rfq rfq, Guid supplierId, IReadOnlyList<AwardedItem> items, DateOnly? expectedDelivery, string? notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(items);
        return CreateCoreAsync(rfq, supplierId, items, expectedDelivery, notes, cancellationToken);
    }

    private static decimal NetUnitPriceOf(RfqBidLine line) => line.NetUnitPrice > 0m ? line.NetUnitPrice : line.UnitPrice;

    private async Task<PurchaseOrder> CreateCoreAsync(Rfq rfq, Guid supplierId, IReadOnlyList<AwardedItem> items, DateOnly? expectedDelivery, string? notes, CancellationToken cancellationToken)
    {
        var representative = items[0].Bid;
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var maxLeadTime = 0;
        var lines = new List<PurchaseOrderLineInput>();
        foreach (var item in items)
        {
            var leadTime = Math.Max(0, item.BidLine.LeadTimeDays ?? representative.LeadTimeDays ?? 1);
            maxLeadTime = Math.Max(maxLeadTime, leadTime);
            lines.Add(new PurchaseOrderLineInput
            {
                Description = item.RfqLine.Description,
                QuantityOrdered = item.BidLine.Quantity,
                UnitPrice = NetUnitPriceOf(item.BidLine),
                TaxRate = item.BidLine.TaxRate is > 0m ? item.BidLine.TaxRate : DefaultTaxRate,
                Uom = item.RfqLine.Uom,
                SupplierCatalogId = await CatalogOfAsync(supplierId, item.RfqLine, cancellationToken).ConfigureAwait(false),
                ExpectedDeliveryDate = item.BidLine.PromisedDeliveryDate ?? item.RfqLine.RequiredByDate ?? expectedDelivery,
            });
        }

        var delivery = expectedDelivery ?? rfq.ExpectedDeliveryDate ?? today.AddDays(Math.Max(1, maxLeadTime));
        var input = new PurchaseOrderInput
        {
            SupplierId = new Optional<Guid?>(supplierId),
            OrderDate = new Optional<DateOnly?>(today),
            ExpectedDeliveryDate = new Optional<DateOnly?>(delivery),
            Currency = new Optional<string?>(string.IsNullOrWhiteSpace(representative.Currency) ? rfq.Currency : representative.Currency),
            ExchangeRate = new Optional<decimal?>(representative.ExchangeRateToRfq > 0m ? representative.ExchangeRateToRfq : 1m),
            PaymentTermsCode = new Optional<string?>(representative.PaymentTermsDays > 0 ? "NET" + representative.PaymentTermsDays.ToString(CultureInfo.InvariantCulture) : null),
            Incoterms = new Optional<string?>(representative.Incoterms ?? rfq.Incoterms),
            Notes = new Optional<string?>(string.IsNullOrWhiteSpace(notes) ? "Awarded from " + rfq.RfqNumber : notes),
            CostCenterId = new Optional<Guid?>(rfq.CostCenterId),
            PurchaseRequisitionId = new Optional<Guid?>(rfq.PurchaseRequisitionId),
            Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines),
        };
        var order = await writer.CreateAsync(input, cancellationToken).ConfigureAwait(false);
        order.LinkRfq(rfq.Id);
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var ids = (await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).Select(l => l.Id);
        var created = await TrackedEntities.LoadAsync(orderLines, ids, cancellationToken).ConfigureAwait(false);
        for (var index = 0; index < created.Count && index < items.Count; index++)
        {
            created[index].LinkRfqLine(items[index].RfqLine.Id, items[index].BidLine.Id);
            orderLines.Update(created[index]);
        }

        return order;
    }

    private async Task<Guid?> CatalogOfAsync(Guid supplierId, RfqLine line, CancellationToken cancellationToken)
    {
        var sku = line.InternalSku ?? line.CustomItemCode;
        if (string.IsNullOrEmpty(sku))
        {
            return null;
        }

        var entries = await catalogs.ListAsync(c => c.SupplierId == supplierId && c.InternalSku == sku, cancellationToken).ConfigureAwait(false);
        return entries.Select(c => (Guid?)c.Id).FirstOrDefault();
    }
}
