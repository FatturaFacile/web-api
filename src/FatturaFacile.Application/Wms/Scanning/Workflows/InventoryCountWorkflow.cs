// <copyright file="InventoryCountWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Inventory counting: the bin, then the items. A typed quantity replaces the counted one; a plain scan adds to it.
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="lines">The count lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="recorder">The count recorder.</param>
/// <param name="burst">The burst of scans.</param>
/// <param name="currentUser">The current user.</param>
public sealed class InventoryCountWorkflow(
    ScanFlowSupport support,
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryCountLine> lines,
    IRepository<StockItem> items,
    InventoryCountRecorder recorder,
    InventoryCountBurst burst,
    ICurrentUserService currentUser) : IScanWorkflow
{
    /// <inheritdoc />
    public string Workflow => WmsScanWorkflows.InventoryCount;

    /// <inheritdoc />
    public Task<ScanVerdict> VerifyAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(resolution);
        return VerifyCoreAsync(data, resolution, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ScanVerdict> CommitAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        return CommitCoreAsync(data, context, cancellationToken);
    }

    /// <summary>Presents a count line the way the scanner flow shows it.</summary>
    /// <param name="line">The count line.</param>
    /// <param name="hideSystem">Whether the book quantity is hidden (blind count).</param>
    /// <returns>The values of the line.</returns>
    internal static Dictionary<string, object?> Present(InventoryCountLine line, bool hideSystem) =>
        ScanValues.Of(
            ("line_id", line.Id),
            ("bin_id", line.WarehouseBinId),
            ("stock_item_id", line.StockItemId),
            ("lot_id", line.LotId),
            ("counted_quantity", line.CountedQuantity),
            ("system_quantity", hideSystem ? null : line.SystemQuantity),
            ("discrepancy_quantity", hideSystem || line.CountedQuantity is null ? null : line.DiscrepancyQuantity),
            ("recount_required", line.RecountRequired));

    private async Task<ScanVerdict> VerifyCoreAsync(ScanFlowData data, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var session = await SessionAsync(data, cancellationToken).ConfigureAwait(false);
        if (resolution is { Bin: { } scannedBin, Item: null })
        {
            return ScanVerdict.Success("count_bin_ok", "item", ScanValues.Of(("code", scannedBin.Code)), ScanValues.Of(("bin", scannedBin)));
        }

        var (item, warnings) = ScanFlowSupport.Usable(resolution);
        InventoryCountLine? line = null;
        if (data.BinCode is not null)
        {
            var (bin, _) = await support.BinAsync(data.BinCode, cancellationToken).ConfigureAwait(false);
            line = await LineAsync(session.Id, bin.Id, item.Id, resolution.Lot?.Id, cancellationToken).ConfigureAwait(false);
        }

        return ScanFlowSupport.Passed(
            "count_item_ok",
            warnings,
            "item",
            ScanValues.Of(("sku", item.Sku)),
            ScanValues.Of(("item", item), ("line", line is null ? null : Present(line, session.IsBlind || data.Blind == true))));
    }

    private async Task<ScanVerdict> CommitCoreAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        var session = await SessionAsync(data, cancellationToken).ConfigureAwait(false);
        if (data.Scans is { Count: > 0 })
        {
            return await burst.RunAsync(session, data, context, cancellationToken).ConfigureAwait(false);
        }

        var (scan, resolution) = await support.ReadAsync(data.Scan, session.WarehouseId, cancellationToken).ConfigureAwait(false);
        var (item, warnings) = ScanFlowSupport.Usable(resolution);
        var (bin, place) = await support.BinAsync(data.BinCode, cancellationToken).ConfigureAwait(false);
        if (place.WarehouseId != session.WarehouseId)
        {
            throw ScanRefusedException.Because("wrong_warehouse");
        }

        var lotId = data.LotId ?? resolution.Lot?.Id;
        var line = await LineAsync(session.Id, bin.Id, item.Id, lotId, cancellationToken).ConfigureAwait(false);
        if (line is null)
        {
            var stockItem = await items.GetByIdAsync(item.Id, cancellationToken).ConfigureAwait(false) ?? throw ScanRefusedException.Because("unknown_item");
            line = new InventoryCountLine(session.Id, bin.Id, item.Id, lotId, systemQuantity: 0m, StockLedgerPoster.UnitCostOf(0m, stockItem));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        }

        var quantity = ScanFlowSupport.Quantity(data, scan);
        var replace = string.Equals(data.Mode, "set", StringComparison.Ordinal) || (data.Mode is null && data.Quantity is not null);
        var counted = replace ? quantity : (line.CountedQuantity ?? 0m) + quantity;
        var recorded = await recorder.RecordAsync(session, new CountRecord(line.Id, counted, context.EventId, Notes: null, context.DeviceUid), currentUser.UserId, cancellationToken)
            .ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        var blind = session.IsBlind || data.Blind == true;
        return ScanFlowSupport.Passed(
            "counted",
            warnings,
            "item",
            ScanValues.Of(("units", quantity.ToString("0.####", CultureInfo.InvariantCulture))),
            ScanValues.Of(("session_id", session.Id), ("blind", blind), ("lines", new[] { Present(recorded, blind) }), ("counted_units", quantity)));
    }

    private async Task<InventoryCountSession> SessionAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var session = (data.SessionId is { } id ? await sessions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw ScanRefusedException.Because("unknown_session");
        return string.Equals(session.Status, InventoryCountSession.InProgress, StringComparison.Ordinal)
            ? session
            : throw ScanRefusedException.Because("session_closed", ScanValues.Of(("status", session.Status)));
    }

    private async Task<InventoryCountLine?> LineAsync(Guid sessionId, Guid binId, Guid itemId, Guid? lotId, CancellationToken cancellationToken) =>
        (await lines.ListAsync(l => l.InventoryCountSessionId == sessionId && l.WarehouseBinId == binId && l.StockItemId == itemId && l.LotId == lotId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Id)
            .FirstOrDefault();
}
