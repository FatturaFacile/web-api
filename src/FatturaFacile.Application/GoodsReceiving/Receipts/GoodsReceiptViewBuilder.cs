// <copyright file="GoodsReceiptViewBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Builds the views of goods receipts (Laravel "GoodsReceiptService::decorate" and the resources): the display names of the
/// order, supplier, warehouse and approver, the lines and the tracking, loaded in a handful of queries for a whole page.
/// </summary>
/// <param name="references">The records the receipts refer to.</param>
/// <param name="lines">The receipt lines.</param>
/// <param name="tracking">The tracking entries.</param>
/// <param name="users">The user directory.</param>
/// <param name="access">The authorization rules.</param>
public sealed class GoodsReceiptViewBuilder(
    ReceiptReferences references,
    IRepository<GoodsReceivingLine> lines,
    IRepository<GoodsReceivingTracking> tracking,
    IUserDirectory users,
    GoodsReceivingAccess access)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Serialises the tolerance warnings of a receipt, as they are stored.
    /// </summary>
    /// <param name="warnings">The warnings.</param>
    /// <returns>The JSON array, or <see langword="null"/> when there are none.</returns>
    public static string? SerializeWarnings(IReadOnlyList<ToleranceWarningDto> warnings)
    {
        ArgumentNullException.ThrowIfNull(warnings);
        return warnings.Count == 0 ? null : JsonSerializer.Serialize(warnings, JsonOptions);
    }

    /// <summary>
    /// Builds the views of receipts.
    /// </summary>
    /// <param name="receipts">The receipts.</param>
    /// <param name="withLines">Whether the lines and their tracking are part of the views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the receipts.</returns>
    public Task<IReadOnlyList<GoodsReceiptDto>> BuildAsync(IReadOnlyList<GoodsReceivingReceipt> receipts, bool withLines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipts);
        return BuildCoreAsync(receipts, withLines, cancellationToken);
    }

    private static IReadOnlyList<ToleranceWarningDto> ReadWarnings(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<ToleranceWarningDto>>(json, JsonOptions) ?? [];

    private static GoodsReceiptTrackingDto PresentTracking(GoodsReceivingTracking part, IReadOnlyDictionary<Guid, string> codes)
    {
        string? code = null;
        if (part.StorageLocationId is { } location)
        {
            _ = codes.TryGetValue(location, out code);
        }

        return new GoodsReceiptTrackingDto(part.Id, part.LotNumber, part.SerialNumber, part.ExpirationDate, part.ManufacturingDate, part.Quantity, part.StorageLocationId, code);
    }

    private static GoodsReceiptLineDto PresentLine(
        GoodsReceivingLine line,
        StockItem? item,
        string? description,
        string? destinationCode,
        IReadOnlyList<GoodsReceiptTrackingDto> parts)
    {
        var remaining = Math.Max(0m, line.OrderedQuantity - line.PreviouslyReceivedQuantity - (line.ReceivedQuantity - line.RejectedQuantity));
        return new GoodsReceiptLineDto(
            line.Id,
            line.PurchaseOrderLineId,
            line.LineNumber,
            line.ItemId,
            item?.Sku,
            description ?? item?.Name,
            line.OrderedQuantity,
            line.PreviouslyReceivedQuantity,
            line.ReceivedQuantity,
            line.AcceptedQuantity,
            line.QuarantinedQuantity,
            line.RejectedQuantity,
            line.UnitOfMeasure,
            remaining,
            line.ToleranceStatus,
            line.VariancePct,
            line.OverDeliveryPctApplied,
            line.UnderDeliveryPctApplied,
            line.EnforcementMode,
            line.IsFinalDelivery,
            line.RequiresQualityControl,
            line.QualityStatus,
            line.QualityInspectionId,
            QualityInspectionNumber: null,
            QualityInspectionStatus: null,
            line.QualityResolvedAt,
            line.QualityResolutionNotes,
            NcrId: null,
            NcrNumber: null,
            NcrSeverity: null,
            NcrRaisedAt: null,
            line.DestinationLocationId,
            destinationCode,
            line.Notes,
            TrackingRequirements.Of(item),
            parts);
    }

    private async Task<IReadOnlyList<GoodsReceiptDto>> BuildCoreAsync(IReadOnlyList<GoodsReceivingReceipt> receipts, bool withLines, CancellationToken cancellationToken)
    {
        if (receipts.Count == 0)
        {
            return [];
        }

        var receiptIds = receipts.Select(r => r.Id).ToList();
        var orderRows = await references.OrdersByIdAsync([.. receipts.Select(r => r.PurchaseOrderId).Distinct()], cancellationToken).ConfigureAwait(false);
        var supplierRows = await references.SuppliersByIdAsync([.. receipts.Select(r => r.SupplierId).Distinct()], cancellationToken).ConfigureAwait(false);
        var warehouseRows = await references.WarehousesByIdAsync([.. receipts.Where(r => r.WarehouseId is not null).Select(r => r.WarehouseId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var lineRows = await lines.ListAsync(l => receiptIds.Contains(l.GoodsReceiptId), cancellationToken).ConfigureAwait(false);
        var linesByReceipt = lineRows.GroupBy(l => l.GoodsReceiptId).ToDictionary(g => g.Key, g => g.OrderBy(l => l.LineNumber).ToList());
        var approvers = await ApproverNamesAsync(receipts, cancellationToken).ConfigureAwait(false);
        var isBuyer = await access.IsBuyerAsync(cancellationToken).ConfigureAwait(false);
        var lineViews = withLines
            ? await BuildLinesAsync(lineRows, cancellationToken).ConfigureAwait(false)
            : [];

        var result = new List<GoodsReceiptDto>(receipts.Count);
        foreach (var receipt in receipts)
        {
            _ = orderRows.TryGetValue(receipt.PurchaseOrderId, out var order);
            _ = supplierRows.TryGetValue(receipt.SupplierId, out var supplier);
            Warehouse? warehouse = null;
            if (receipt.WarehouseId is { } warehouseId)
            {
                _ = warehouseRows.TryGetValue(warehouseId, out warehouse);
            }

            _ = linesByReceipt.TryGetValue(receipt.Id, out var own);
            own ??= [];
            string? approver = null;
            if (receipt.ToleranceApprovedBy is { } approvedBy)
            {
                _ = approvers.TryGetValue(approvedBy, out approver);
            }

            result.Add(new GoodsReceiptDto(
                receipt.Id,
                receipt.ReceiptNumber,
                receipt.Status,
                receipt.PurchaseOrderId,
                order is null ? null : order.PoNumber ?? order.OrderNumber,
                receipt.SupplierId,
                supplier?.CompanyName,
                receipt.WarehouseId,
                warehouse?.Name,
                receipt.SupplierDdtNumber,
                receipt.SupplierDdtDate,
                receipt.PhysicalArrivalDate,
                receipt.CarrierName,
                receipt.TrackingNumber,
                receipt.PackageCount,
                receipt.PackageCondition,
                receipt.PackageConditionNotes,
                receipt.ToleranceDecision,
                approver,
                receipt.ToleranceApprovedAt,
                receipt.ToleranceApprovalNotes,
                receipt.ToleranceRejectedAt,
                receipt.ToleranceRejectionNotes,
                receipt.InternalVoucherGeneratedAt,
                receipt.PostedAt,
                receipt.Notes,
                own.Count,
                own.Exists(l => l.RequiresQualityControl),
                ReadWarnings(receipt.ToleranceWarnings),
                access.Abilities(receipt, isBuyer),
                receipt.CreatedAt,
                receipt.UpdatedAt,
                withLines ? [.. own.Select(l => lineViews[l.Id])] : null));
        }

        return result;
    }

    private async Task<Dictionary<Guid, string>> ApproverNamesAsync(IReadOnlyList<GoodsReceivingReceipt> receipts, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var id in receipts.Where(r => r.ToleranceApprovedBy is not null).Select(r => r.ToleranceApprovedBy!.Value).Distinct())
        {
            var user = await users.FindAsync(id, cancellationToken).ConfigureAwait(false);
            if (user is not null)
            {
                names[id] = user.Name;
            }
        }

        return names;
    }

    private async Task<Dictionary<Guid, GoodsReceiptLineDto>> BuildLinesAsync(IReadOnlyList<GoodsReceivingLine> lineRows, CancellationToken cancellationToken)
    {
        var views = new Dictionary<Guid, GoodsReceiptLineDto>();
        if (lineRows.Count == 0)
        {
            return views;
        }

        var lineIds = lineRows.Select(l => l.Id).ToList();
        var entries = await tracking.ListAsync(t => lineIds.Contains(t.GoodsReceiptLineId), cancellationToken).ConfigureAwait(false);
        var entriesByLine = entries.GroupBy(t => t.GoodsReceiptLineId).ToDictionary(g => g.Key, g => g.ToList());
        var locationIds = lineRows.Where(l => l.DestinationLocationId is not null).Select(l => l.DestinationLocationId!.Value)
            .Concat(entries.Where(t => t.StorageLocationId is not null).Select(t => t.StorageLocationId!.Value))
            .Distinct()
            .ToList();
        var codes = await references.BinCodesAsync(locationIds, cancellationToken).ConfigureAwait(false);
        var itemRows = await references.ItemsByIdAsync([.. lineRows.Where(l => l.ItemId is not null).Select(l => l.ItemId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var descriptions = await references.LineDescriptionsAsync([.. lineRows.Select(l => l.PurchaseOrderLineId).Distinct()], cancellationToken).ConfigureAwait(false);

        foreach (var line in lineRows)
        {
            StockItem? item = null;
            if (line.ItemId is { } itemId)
            {
                _ = itemRows.TryGetValue(itemId, out item);
            }

            string? destinationCode = null;
            if (line.DestinationLocationId is { } destination)
            {
                _ = codes.TryGetValue(destination, out destinationCode);
            }

            _ = descriptions.TryGetValue(line.PurchaseOrderLineId, out var description);
            _ = entriesByLine.TryGetValue(line.Id, out var own);
            IReadOnlyList<GoodsReceiptTrackingDto> parts = [.. (own ?? []).Select(t => PresentTracking(t, codes))];
            views[line.Id] = PresentLine(line, item, description, destinationCode, parts);
        }

        return views;
    }
}
