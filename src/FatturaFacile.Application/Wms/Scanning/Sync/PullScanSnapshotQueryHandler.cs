// <copyright file="PullScanSnapshotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Handles <see cref="PullScanSnapshotQuery"/>.
/// </summary>
/// <param name="items">The items.</param>
/// <param name="products">The products.</param>
/// <param name="bins">The bins.</param>
/// <param name="pickLists">The pick lists.</param>
/// <param name="pickLines">The pick lines.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="countLines">The count lines.</param>
/// <param name="transfers">The transfers.</param>
/// <param name="devices">The devices.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="locator">The locator.</param>
/// <param name="policies">The policies.</param>
/// <param name="clock">The clock.</param>
/// <param name="sender">The sender.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One read model per part of the snapshot.")]
public sealed class PullScanSnapshotQueryHandler(
    IRepository<StockItem> items,
    IRepository<CatalogProduct> products,
    IRepository<WarehouseBin> bins,
    IRepository<StockPickList> pickLists,
    IRepository<StockPickLine> pickLines,
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryCountLine> countLines,
    IRepository<TransferOrder> transfers,
    IRepository<ScannerDevice> devices,
    IRepository<ScannerProfile> profiles,
    BinLocator locator,
    ScanConflictPolicyReader policies,
    IDateTimeProvider clock,
    ISender sender)
    : IRequestHandler<PullScanSnapshotQuery, ScanSnapshotDto>
{
    private const int DefaultLimit = 1000;
    private const int MaxBins = 10000;
    private const int MaxPickLines = 500;
    private const int MaxSessions = 20;
    private const int MaxTransfers = 50;

    /// <inheritdoc />
    public Task<ScanSnapshotDto> Handle(PullScanSnapshotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static System.Text.Json.Nodes.JsonNode? Json(string? text) => text is null ? null : System.Text.Json.Nodes.JsonNode.Parse(text);

    private static Dictionary<string, object?> Describe(ScannerProfile profile) =>
        ScanValues.Of(
            ("code", profile.Code),
            ("config", Json(profile.ConfigJson)),
            ("symbologies", Json(profile.SymbologiesJson)),
            ("feedback_rules", Json(profile.FeedbackRulesJson)),
            ("wedge", Json(profile.WedgeJson)));

    private async Task<ScanSnapshotDto> HandleCoreAsync(PullScanSnapshotQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var since = request.Since?.ToUniversalTime();
        var limit = request.Limit ?? DefaultLimit;
        var offset = request.Offset ?? 0;

        var changed = await items.ListAsync(i => since == null || i.UpdatedAt >= since || i.CreatedAt >= since, cancellationToken).ConfigureAwait(false);
        var page = changed.OrderBy(i => i.Id).Skip(offset).Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        page = [.. page.Take(limit)];
        var productIds = page.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList();
        var barcodes = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.Barcode);

        var policy = await policies.ForDeviceAsync(request.DeviceUid, cancellationToken).ConfigureAwait(false);
        var snapshotItems = page.ConvertAll(i => new ScanSnapshotItemDto(
                i.Id,
                i.Sku,
                i.Name,
                i.Uom,
                i.TrackingType,
                i.BarcodeEan13,
                i.BarcodeCustom,
                i.ProductId is { } product ? barcodes.GetValueOrDefault(product) : null));
        var identifiers = Gs1Catalog.All.OrderBy(a => a.Key, StringComparer.Ordinal)
            .Select(a => ScanValues.Of(("ai", a.Key), ("kind", a.Value.Kind), ("length", a.Value.Length), ("max", a.Value.Max), ("key", a.Value.Key), ("unit", a.Value.Unit)))
            .ToList();
        return new ScanSnapshotDto
        {
            ServerTime = now,
            Cursor = now,
            Full = since is null,
            HasMore = hasMore,
            NextOffset = hasMore ? offset + limit : null,
            Items = snapshotItems,
            Bins = await BinsAsync(request.WarehouseId, since, cancellationToken).ConfigureAwait(false),
            Gs1Rules = ScanValues.Of(
                ("near_expiry_days", ScanResolver.NearExpiryDays),
                ("group_separator_ascii", (int)Gs1Catalog.GroupSeparator),
                ("internal_roles", Gs1Catalog.InternalRoles),
                ("application_identifiers", identifiers),
                ("pharma_aic", ScanValues.Of(
                    ("length", AicCode.Length),
                    ("code39_prefix", "A"),
                    ("gtin13_prefix", AicCode.GtinPrefix),
                    ("gtin14_prefix", "0" + AicCode.GtinPrefix)))),
            Sync = ScanValues.Of(("conflict_policy", policy)),
            Tasks = ScanValues.Of(
                ("pick_lines", await PickLinesAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false)),
                ("count_sessions", await SessionsAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false)),
                ("transfer_orders", await TransfersAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false))),
            Device = await DeviceAsync(request.DeviceUid, cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<IReadOnlyList<ScannedBinInfo>> BinsAsync(Guid? warehouseId, DateTime? since, CancellationToken cancellationToken)
    {
        var rows = await bins.ListAsync(b => since == null || b.UpdatedAt >= since || b.CreatedAt >= since, cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync([.. rows.Select(b => b.Id)], cancellationToken).ConfigureAwait(false);
        return rows
            .Where(b => warehouseId is null || located.GetValueOrDefault(b.Id)?.WarehouseId == warehouseId)
            .OrderBy(b => b.Code, StringComparer.Ordinal)
            .Take(MaxBins)
            .Select(b => new ScannedBinInfo(
                b.Id,
                b.Code,
                b.Barcode,
                b.BinType,
                located.GetValueOrDefault(b.Id)?.WarehouseId,
                located.GetValueOrDefault(b.Id)?.ZoneId,
                located.GetValueOrDefault(b.Id)?.ZoneType,
                b.IsLocked))
            .ToList()
            .AsReadOnly();
    }

    private async Task<IReadOnlyList<Dictionary<string, object?>>> PickLinesAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var pending = await pickLines.ListAsync(l => l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false);
        var listIds = pending.Select(l => l.StockPickListId).Distinct().ToList();
        var closed = new List<string> { "completed", "cancelled", "shipped" };
        var lists = (await pickLists.ListAsync(
            p => listIds.Contains(p.Id) && !closed.Contains(p.Status) && (warehouseId == null || p.WarehouseId == warehouseId),
            cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return pending
            .Where(l => lists.ContainsKey(l.StockPickListId))
            .OrderBy(l => l.StockPickListId)
            .ThenBy(l => l.SequenceNumber)
            .Take(MaxPickLines)
            .Select(l => ScanValues.Of(
                ("pick_line_id", l.Id),
                ("pick_list_id", l.StockPickListId),
                ("pick_list_number", lists[l.StockPickListId].PickListNumber),
                ("sequence", l.SequenceNumber),
                ("bin_id", l.WarehouseBinId),
                ("stock_item_id", l.StockItemId),
                ("lot_id", l.LotId),
                ("quantity_to_pick", l.QuantityToPick)))
            .ToList()
            .AsReadOnly();
    }

    private async Task<List<Dictionary<string, object?>>> SessionsAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var open = (await sessions.ListAsync(
            s => s.Status == InventoryCountSession.InProgress && (warehouseId == null || s.WarehouseId == warehouseId),
            cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Id).Take(MaxSessions).ToList();
        var ids = open.ConvertAll(s => s.Id);
        var lines = (await countLines.ListAsync(l => ids.Contains(l.InventoryCountSessionId), cancellationToken).ConfigureAwait(false))
            .ToLookup(l => l.InventoryCountSessionId);
        return open.ConvertAll(s => ScanValues.Of(
            ("id", s.Id),
            ("session_number", s.SessionNumber),
            ("warehouse_id", s.WarehouseId),
            ("is_blind", s.IsBlind),
            ("lines", lines[s.Id].Take(MaxPickLines).Select(l => ScanValues.Of(
                ("line_id", l.Id),
                ("bin_id", l.WarehouseBinId),
                ("stock_item_id", l.StockItemId),
                ("lot_id", l.LotId),
                ("system_quantity", s.IsBlind ? null : l.SystemQuantity),
                ("counted_quantity", l.CountedQuantity))).ToList())));
    }

    private async Task<List<TransferOrderDto>> TransfersAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var statuses = new List<string> { TransferOrder.Approved, TransferOrder.InTransit, TransferOrder.PartiallyReceived };
        var open = await transfers.ListAsync(
            o => statuses.Contains(o.Status)
                && (warehouseId == null || o.SourceWarehouseId == warehouseId || o.DestinationWarehouseId == warehouseId),
            cancellationToken).ConfigureAwait(false);
        var result = new List<TransferOrderDto>();
        foreach (var order in open.OrderBy(o => o.Id).Take(MaxTransfers))
        {
            result.Add(await sender.Send(new GetTransferOrderQuery(order.Id), cancellationToken).ConfigureAwait(false));
        }

        return result;
    }

    private async Task<Dictionary<string, object?>?> DeviceAsync(string? deviceUid, CancellationToken cancellationToken)
    {
        if (deviceUid is null
            || (await devices.ListAsync(d => d.DeviceUid == deviceUid, cancellationToken).ConfigureAwait(false)).FirstOrDefault() is not { } device)
        {
            return null;
        }

        var profile = device.ProfileId is { } id ? await profiles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var described = profile is null ? null : Describe(profile);
        return ScanValues.Of(
            ("id", device.Id),
            ("device_uid", device.DeviceUid),
            ("vendor_driver", device.VendorDriver),
            ("warehouse_id", device.WarehouseId),
            ("profile", described));
    }
}
