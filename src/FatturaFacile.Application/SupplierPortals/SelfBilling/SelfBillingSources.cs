// <copyright file="SelfBillingSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using PurchaseOrderLine = FatturaFacile.Domain.Procurement.PurchaseOrderLine;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The billable records of an agreement: approved goods receipts or certified work statements of its supplier that no run
/// has claimed yet. A receipt is approved when it needs no inspection or the inspection passed (wholly or with
/// conditions); the billable quantity is the released one, or the accepted quantity not returned, at the price of the
/// order line.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The order lines.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The receipt lines.</param>
/// <param name="links">The claimed sources.</param>
/// <param name="sal">The certified work statements.</param>
public sealed class SelfBillingSources(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<SelfBillingSourceLink> links,
    ISelfBillingSalSource sal)
{
    /// <summary>The unbilled records of an agreement, oldest first.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="from">The first day of performance, when limited.</param>
    /// <param name="to">The last day of performance, when limited.</param>
    /// <param name="sourceIds">The chosen records, when only some are wanted (the period is then ignored).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<SelfBillingSourceItem>> UnbilledAsync(SelfBillingAgreement agreement, DateOnly? from, DateOnly? to, IReadOnlyList<Guid>? sourceIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return UnbilledCoreAsync(agreement, from, to, sourceIds, cancellationToken);
    }

    private static bool IsBillable(SelfBillingSourceItem item, HashSet<Guid> claimed) => !claimed.Contains(item.SourceId) && item.Quantity > 0m && item.NetAmount > 0m;

    private static bool InPeriod(DateOnly day, DateOnly? from, DateOnly? to) => (from is null || day >= from) && (to is null || day <= to);

    private async Task<IReadOnlyList<SelfBillingSourceItem>> UnbilledCoreAsync(SelfBillingAgreement agreement, DateOnly? from, DateOnly? to, IReadOnlyList<Guid>? sourceIds, CancellationToken cancellationToken)
    {
        var isSal = string.Equals(agreement.SourceType, SelfBillingVocabulary.Sal, StringComparison.Ordinal);
        var kind = isSal ? SelfBillingVocabulary.SalKind : SelfBillingVocabulary.ReceiptLineKind;
        var claimed = (await links.ListAsync(l => l.SourceKind == kind, cancellationToken).ConfigureAwait(false)).Select(l => l.SourceId).ToHashSet();
        var items = isSal
            ? await sal.ListAsync(agreement, cancellationToken).ConfigureAwait(false)
            : await ReceiptsAsync(agreement, cancellationToken).ConfigureAwait(false);
        var wanted = sourceIds?.ToHashSet();
        return
        [
            .. items
                .Where(i => IsBillable(i, claimed) && (wanted?.Contains(i.SourceId) ?? InPeriod(i.PerformanceDate, from, to)))
                .OrderBy(i => i.PerformanceDate)
                .ThenBy(i => i.Reference, StringComparer.Ordinal)
                .ThenBy(i => i.SourceId),
        ];
    }

    private async Task<IReadOnlyList<SelfBillingSourceItem>> ReceiptsAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken)
    {
        var supplierId = agreement.SupplierId;
        var currency = agreement.Currency;
        var own = (await orders.ListAsync(o => o.SupplierId == supplierId && o.Currency == currency, cancellationToken).ConfigureAwait(false)).Select(o => o.Id).ToList();
        if (own.Count == 0)
        {
            return [];
        }

        var approved = (await receipts
                .ListAsync(r => own.Contains(r.PurchaseOrderId) && (!r.InspectionRequired || r.InspectionStatus == PurchaseReceipt.PassedInspection || r.InspectionStatus == PurchaseReceipt.ConditionalInspection), cancellationToken)
                .ConfigureAwait(false))
            .ToDictionary(r => r.Id);
        var receiptIds = approved.Keys.ToList();
        var lines = await receiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var orderLineIds = lines.Select(l => l.PurchaseOrderLineId).Distinct().ToList();
        var priced = (await orderLines.ListAsync(l => orderLineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);

        return
        [
            .. lines.Where(l => priced.ContainsKey(l.PurchaseOrderLineId)).Select(line =>
            {
                var receipt = approved[line.PurchaseReceiptId];
                var ordered = priced[line.PurchaseOrderLineId];
                var quantity = SelfBillingMath.Quantity(receipt.InspectionRequired ? line.QuantityReleased : line.QuantityAccepted - line.QuantityReturned);
                var price = SelfBillingMath.Quantity(ordered.UnitPrice);
                var rate = SelfBillingMath.Amount(ordered.TaxRate);
                return new SelfBillingSourceItem(
                    SelfBillingVocabulary.ReceiptLineKind,
                    line.Id,
                    receipt.Id,
                    receipt.ReceiptNumber,
                    ordered.Description,
                    quantity,
                    ordered.Uom,
                    price,
                    SelfBillingMath.Amount(quantity * price),
                    rate,
                    rate == 0m ? agreement.DefaultVatNature : null,
                    receipt.ReceivedDate,
                    currency);
            }),
        ];
    }
}
