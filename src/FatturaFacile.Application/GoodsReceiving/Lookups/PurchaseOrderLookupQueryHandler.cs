// <copyright file="PurchaseOrderLookupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Handles <see cref="PurchaseOrderLookupQuery"/> (Laravel "PurchaseOrderLookupService::lookup"): every line comes with its open
/// quantity, the tracking and quality-control requirements of its item and the delivery tolerance that applies to it.
/// </summary>
/// <param name="finder">The order finder.</param>
/// <param name="references">The records the orders refer to.</param>
/// <param name="itemIndex">The stock item of the order lines.</param>
/// <param name="tolerances">The delivery tolerances.</param>
/// <param name="quality">The quality gate.</param>
public sealed class PurchaseOrderLookupQueryHandler(
    PurchaseOrderFinder finder,
    ReceiptReferences references,
    OrderLineItemIndex itemIndex,
    ToleranceResolver tolerances,
    QualityGate quality) : IRequestHandler<PurchaseOrderLookupQuery, IReadOnlyList<PurchaseOrderLookupDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseOrderLookupDto>> Handle(PurchaseOrderLookupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Remaining(PurchaseOrderLine line) =>
        Math.Max(0m, ToleranceEvaluator.Round(line.QuantityOrdered - line.QuantityCancelled - line.QuantityReceived));

    private async Task<IReadOnlyList<PurchaseOrderLookupDto>> HandleCoreAsync(PurchaseOrderLookupQuery request, CancellationToken cancellationToken)
    {
        Guid? supplier = Guid.TryParse(request.SupplierId, out var supplierId) ? supplierId : null;
        var found = await finder.FindAsync(request.Query, request.Barcode, supplier, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return [];
        }

        var supplierRows = await references.SuppliersByIdAsync([.. found.Select(o => o.SupplierId).Distinct()], cancellationToken).ConfigureAwait(false);
        var lines = await references.OpenLinesAsync([.. found.Select(o => o.Id)], cancellationToken).ConfigureAwait(false);
        var itemByLine = await itemIndex.ForLinesAsync([.. lines], cancellationToken).ConfigureAwait(false);
        var result = new List<PurchaseOrderLookupDto>(found.Count);
        foreach (var order in found)
        {
            var views = new List<PurchaseOrderLookupLineDto>();
            foreach (var line in lines.Where(l => l.PurchaseOrderId == order.Id).OrderBy(l => l.LineNumber))
            {
                views.Add(await PresentLineAsync(order, line, itemByLine, cancellationToken).ConfigureAwait(false));
            }

            _ = supplierRows.TryGetValue(order.SupplierId, out var supplierRow);
            result.Add(new PurchaseOrderLookupDto(
                order.Id,
                order.PoNumber ?? order.OrderNumber,
                order.Status,
                order.SupplierId,
                supplierRow?.CompanyName,
                supplierRow?.SupplierCode,
                order.Date,
                order.ExpectedDeliveryDate ?? order.DeliveryDueDate,
                views));
        }

        return result;
    }

    private async Task<PurchaseOrderLookupLineDto> PresentLineAsync(
        PurchaseOrder order,
        PurchaseOrderLine line,
        IReadOnlyDictionary<Guid, StockItem?> itemByLine,
        CancellationToken cancellationToken)
    {
        _ = itemByLine.TryGetValue(line.Id, out var item);
        var tolerance = await tolerances.ResolveAsync(line.Id, item?.Id, order.SupplierId, cancellationToken).ConfigureAwait(false);
        var inspect = await quality.RequiresInspectionAsync(item, order.SupplierId, cancellationToken).ConfigureAwait(false);
        return new PurchaseOrderLookupLineDto(
            line.Id,
            line.LineNumber,
            item?.Id,
            item?.Sku,
            item?.BarcodeEan13 ?? item?.BarcodeCustom,
            line.Description,
            line.Uom,
            ToleranceEvaluator.Round(line.QuantityOrdered - line.QuantityCancelled),
            ToleranceEvaluator.Round(line.QuantityReceived),
            Remaining(line),
            inspect,
            TrackingRequirements.Of(item),
            tolerance.Over,
            tolerance.Under,
            tolerance.Mode);
    }
}
