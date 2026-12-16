// <copyright file="InventoryCountBurst.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Applies a burst of count scans to a session: each scan adds one unit (or the count its code carries) to the count line of the
/// current bin; a bin code switches the bin; a tag or a serial read twice counts once; in "set" mode the typed quantity replaces
/// the count of the line.
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="lines">The count lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="recorder">The count recorder.</param>
/// <param name="currentUser">The current user.</param>
public sealed class InventoryCountBurst(
    ScanFlowSupport support,
    IRepository<InventoryCountLine> lines,
    IRepository<StockItem> items,
    InventoryCountRecorder recorder,
    ICurrentUserService currentUser)
{
    /// <summary>Applies the scans.</summary>
    /// <param name="session">The count session, in progress.</param>
    /// <param name="data">The burst: the bin, the mode and the scans.</param>
    /// <param name="context">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counted lines and the feedback.</returns>
    public Task<ScanVerdict> RunAsync(InventoryCountSession session, ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        return RunCoreAsync(session, data, context, cancellationToken);
    }

    private static Guid EntryId(Guid eventId, int index) =>
        new(SHA256.HashData(Encoding.UTF8.GetBytes($"{eventId:N}#{index.ToString(CultureInfo.InvariantCulture)}"))[..16]);

    private static decimal CountOf(ScanBurstEntry entry, DecodedScan decoded) =>
        entry.Quantity
        ?? (decimal.TryParse(decoded.Attribute("count"), NumberStyles.Number, CultureInfo.InvariantCulture, out var counted) ? counted : 1m);

    private async Task<ScanVerdict> RunCoreAsync(InventoryCountSession session, ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        var blind = session.IsBlind || data.Blind == true;
        var replace = string.Equals(data.Mode, "set", StringComparison.Ordinal);
        WarehouseBin? bin = null;
        if (!string.IsNullOrWhiteSpace(data.BinCode))
        {
            (bin, _) = await support.BinAsync(data.BinCode, cancellationToken).ConfigureAwait(false);
        }

        var deltas = new Dictionary<string, BurstDelta>(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var unresolved = new List<string>();
        var duplicates = 0;
        var scans = data.Scans ?? [];
        foreach (var entry in scans)
        {
            var raw = entry.Scan ?? string.Empty;
            var (decoded, resolution) = await support.ReadAsync(raw, session.WarehouseId, cancellationToken).ConfigureAwait(false);
            if (resolution is { Bin: { } scanned, Item: null })
            {
                (bin, _) = await support.BinAsync(scanned.Code, cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (resolution.Item is not { } item || bin is null || string.Equals(resolution.Expiry.Status, "expired", StringComparison.Ordinal))
            {
                unresolved.Add(raw);
                continue;
            }

            var identity = decoded.Epc?.Uri ?? (string.Equals(item.TrackingType, "serial", StringComparison.Ordinal) ? decoded.Attribute("serial") ?? resolution.Serial?.SerialNumber : null);
            if (identity is not null && !seen.Add(identity))
            {
                duplicates++;
                continue;
            }

            var quantity = CountOf(entry, decoded);
            var lotId = resolution.Lot?.Id;
            var key = $"{bin.Id}|{item.Id}|{lotId}";
            deltas[key] = new BurstDelta(bin, item.Id, lotId, replace || !deltas.TryGetValue(key, out var earlier) ? quantity : earlier.Quantity + quantity);
        }

        if (deltas.Count == 0 && unresolved.Count > 0)
        {
            throw ScanRefusedException.Because("nothing_counted", ScanValues.Of(("count", unresolved.Count)), ScanValues.Of(("unresolved", unresolved)));
        }

        var touched = new List<Dictionary<string, object?>>();
        var index = 0;
        foreach (var delta in deltas.Values)
        {
            var line = await LineAsync(session, delta, cancellationToken).ConfigureAwait(false);
            var counted = replace ? delta.Quantity : (line.CountedQuantity ?? 0m) + delta.Quantity;
            var recorded = await recorder.RecordAsync(session, new CountRecord(line.Id, counted, EntryId(context.EventId, index++), Notes: null, context.DeviceUid), currentUser.UserId, cancellationToken)
                .ConfigureAwait(false);
            touched.Add(InventoryCountWorkflow.Present(recorded, blind));
        }

        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        var units = deltas.Values.Sum(d => d.Quantity);
        var result = ScanValues.Of(
            ("session_id", session.Id),
            ("blind", blind),
            ("lines", touched),
            ("scans", scans.Count),
            ("counted_units", units),
            ("duplicates", duplicates),
            ("unresolved", unresolved),
            ("current_bin", bin is null ? null : ScanValues.Of(("id", bin.Id), ("code", bin.Code))));
        return unresolved.Count > 0
            ? ScanVerdict.Warning("count_partial", "item", ScanValues.Of(("count", unresolved.Count)), ScanValues.Of(("unresolved", unresolved)), result)
            : ScanVerdict.Success("counted", "item", ScanValues.Of(("units", units.ToString("0.####", CultureInfo.InvariantCulture))), result);
    }

    private async Task<InventoryCountLine> LineAsync(InventoryCountSession session, BurstDelta delta, CancellationToken cancellationToken)
    {
        var sessionId = session.Id;
        var binId = delta.Bin.Id;
        var itemId = delta.ItemId;
        var lotId = delta.LotId;
        var found = (await lines.ListAsync(l => l.InventoryCountSessionId == sessionId && l.WarehouseBinId == binId && l.StockItemId == itemId && l.LotId == lotId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Id)
            .FirstOrDefault();
        if (found is not null)
        {
            return found;
        }

        var stockItem = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw ScanRefusedException.Because("unknown_item");
        var created = new InventoryCountLine(sessionId, binId, itemId, lotId, systemQuantity: 0m, StockLedgerPoster.UnitCostOf(0m, stockItem));
        await lines.AddAsync(created, cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }

    private sealed record BurstDelta(WarehouseBin Bin, Guid ItemId, Guid? LotId, decimal Quantity);
}
