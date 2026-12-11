// <copyright file="GoodsReceiptVoucherBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// Builds the internal goods receipt voucher of a posted receipt (Laravel "GoodsReceiptVoucherService::payload").
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="views">The view builder.</param>
/// <param name="references">The records the receipt refers to.</param>
/// <param name="clock">The clock.</param>
public sealed class GoodsReceiptVoucherBuilder(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    GoodsReceiptViewBuilder views,
    ReceiptReferences references,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the voucher of a receipt.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The voucher.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The receipt is not posted.</exception>
    public Task<GoodsReceiptVoucherDto> BuildAsync(Guid id, CancellationToken cancellationToken) => BuildCoreAsync(id, cancellationToken);

    private static VoucherLineDto PresentLine(GoodsReceiptLineDto line) =>
        new(
            line.LineNumber,
            line.ItemSku,
            line.Description,
            line.UnitOfMeasure,
            line.OrderedQuantity,
            line.PreviouslyReceivedQuantity,
            line.ReceivedQuantity,
            line.AcceptedQuantity,
            line.QuarantinedQuantity,
            line.RejectedQuantity,
            line.ToleranceStatus,
            line.QualityStatus,
            line.RequiresQualityControl && string.Equals(line.QualityStatus, QualityStatuses.PendingInspection, StringComparison.Ordinal),
            line.DestinationLocationCode,
            [.. line.Tracking.Select(t => new VoucherTrackingDto(t.LotNumber, t.SerialNumber, t.ExpirationDate, t.ManufacturingDate, t.Quantity, t.StorageLocationCode))]);

    private async Task<GoodsReceiptVoucherDto> BuildCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await book.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.DownloadVoucher, cancellationToken).ConfigureAwait(false);
        var view = (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
        var suppliers = await references.SuppliersByIdAsync([receipt.SupplierId], cancellationToken).ConfigureAwait(false);
        _ = suppliers.TryGetValue(receipt.SupplierId, out var supplier);
        Warehouse? warehouse = null;
        if (receipt.WarehouseId is { } warehouseId)
        {
            var found = await references.WarehousesByIdAsync([warehouseId], cancellationToken).ConfigureAwait(false);
            _ = found.TryGetValue(warehouseId, out warehouse);
        }

        return new GoodsReceiptVoucherDto(
            view.ReceiptNumber,
            view.Status,
            clock.UtcNow,
            view.PurchaseOrderNumber,
            new VoucherPartyDto(receipt.SupplierId, supplier?.SupplierCode, supplier?.CompanyName),
            warehouse is null ? null : new VoucherPartyDto(warehouse.Id, warehouse.Code, warehouse.Name),
            view.SupplierDdtNumber,
            view.SupplierDdtDate,
            view.PhysicalArrivalDate,
            view.CarrierName,
            view.TrackingNumber,
            view.PackageCount,
            view.PackageCondition,
            view.PackageConditionNotes,
            view.Notes,
            [.. (view.Lines ?? []).Select(PresentLine)]);
    }
}
