// <copyright file="NcrDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.ProductionOrders;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Creates the documents of a disposition through the commands of the owning modules.</summary>
/// <param name="sender">The mediator.</param>
/// <param name="manufactured">The manufacturing items.</param>
/// <param name="lots">The lots.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="receipts">The purchase receipts.</param>
/// <param name="receiptLines">The purchase receipt lines.</param>
/// <param name="clock">The clock.</param>
#pragma warning disable S107 // One store per document a disposition reads.
public sealed class NcrDocuments(
    ISender sender,
    IRepository<ManufacturingItem> manufactured,
    IRepository<StockLot> lots,
    BinLocator locator,
    IRepository<QualityInspection> inspections,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IDateTimeProvider clock)
#pragma warning restore S107
{
    private const int ReworkDays = 7;

    private const string ScrapReason = "scrap";

    private const string ReceiptSource = "purchase_receipt";

    /// <summary>Plans the production order of a rework.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    public Task<Guid> ReworkAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ReworkCoreAsync(record, cancellationToken);
    }

    /// <summary>Writes the quantity off the stock.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inventory adjustment.</returns>
    public Task<Guid> ScrapAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ScrapCoreAsync(record, cancellationToken);
    }

    /// <summary>Returns the quantity to the supplier against the inspected receipt.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The purchase return.</returns>
    public Task<Guid> ReturnAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ReturnCoreAsync(record, cancellationToken);
    }

    private static decimal Quantity(QualityNonconformity record) =>
        record.AffectedQuantity is { } quantity and > 0m ? quantity : throw InspectionErrors.DispositionQuantityRequired();

    private async Task<Guid> ReworkCoreAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        var productId = record.ProductId ?? throw InspectionErrors.ReworkProductMissing();
        var found = await manufactured.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false);
        var item = found.Count > 0 ? found[0] : throw InspectionErrors.ReworkItemNotManufactured();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var order = await sender.Send(
            new CreateProductionOrderCommand
            {
                MfgItemId = new(item.Id),
                TargetQuantity = new(Quantity(record)),
                PlannedStartDate = new(today),
                PlannedEndDate = new(today.AddDays(ReworkDays)),
                Notes = new("Rework of " + record.Number),
            },
            cancellationToken).ConfigureAwait(false);
        return order.Id;
    }

    private async Task<Guid> ScrapCoreAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        var quantity = Quantity(record);
        var binId = record.QuarantineLocationId ?? record.OriginLocationId ?? throw InspectionErrors.ScrapStockUnresolved();
        var lot = record.StockLotId is { } lotId ? await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) : null;
        var located = await locator.LocateAsync([binId], cancellationToken).ConfigureAwait(false);
        if (lot is null || !located.TryGetValue(binId, out var location))
        {
            throw InspectionErrors.ScrapStockUnresolved();
        }

        var line = new AdjustmentLineInput(new(lot.StockItemId), new(binId), new(-quantity), new(record.UnitCost), new(lot.Id));
        var adjustment = await sender.Send(
            new CreateInventoryAdjustmentCommand
            {
                WarehouseId = new(location.WarehouseId),
                Reason = new(ScrapReason),
                Notes = new(record.Number),
                Lines = new([line]),
            },
            cancellationToken).ConfigureAwait(false);
        return adjustment.Id;
    }

    private async Task<Guid> ReturnCoreAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        var quantity = Quantity(record);
        var inspection = record.InspectionId is { } inspectionId ? await inspections.GetByIdAsync(inspectionId, cancellationToken).ConfigureAwait(false) : null;
        var receipt = inspection is { SourceId: { } sourceId } && string.Equals(inspection.SourceType, ReceiptSource, StringComparison.Ordinal)
            ? await receipts.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false)
            : null;
        _ = receipt ?? throw InspectionErrors.SupplierReturnSourceMissing();
        var receiptId = receipt.Id;
        var lines = await receiptLines.ListAsync(l => l.PurchaseReceiptId == receiptId, cancellationToken).ConfigureAwait(false);
        var line = lines.FirstOrDefault(l => record.LotNumber is not null && string.Equals(l.LotNumber, record.LotNumber, StringComparison.Ordinal))
            ?? (lines.Count == 1 ? lines[0] : throw InspectionErrors.SupplierReturnSourceMissing());
        var input = new ReturnInput
        {
            PurchaseReceiptId = receiptId,
            SupplierId = record.SupplierId,
            ReturnDate = DateOnly.FromDateTime(clock.UtcNow),
            Reason = record.Number,
            Lines = [new ReturnLineInput { PurchaseReceiptLineId = line.Id, QuantityReturned = quantity, Reason = record.Title }],
        };
        var purchaseReturn = await sender.Send(new ReturnProcurementGoodsCommand(receipt.PurchaseOrderId, input), cancellationToken).ConfigureAwait(false);
        return purchaseReturn.Id;
    }
}
