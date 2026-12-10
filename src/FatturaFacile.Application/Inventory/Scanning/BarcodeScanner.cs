// <copyright file="BarcodeScanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Resolves the raw data of a scan to the single thing it stands for (the legacy "BarcodeScannerService"): a bin, a serial
/// number, a lot, a stock item or, failing those, a GS1 composite; otherwise the scan is unknown. Bins are tried before serials,
/// serials before lots and lots before items.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="lots">The lots.</param>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="locator">The bin locator.</param>
public sealed partial class BarcodeScanner(
    IRepository<WarehouseBin> bins,
    IRepository<StockSerialNumber> serials,
    IRepository<StockLot> lots,
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    BinLocator locator)
{
    [GeneratedRegex(@"\(01\)(?<value>\d{14})", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex GtinPattern { get; }

    [GeneratedRegex(@"\(10\)(?<value>[A-Za-z0-9\-_]+)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LotPattern { get; }

    [GeneratedRegex(@"\(17\)(?<value>\d{6})", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ExpiryPattern { get; }

    [GeneratedRegex(@"\(21\)(?<value>[A-Za-z0-9\-_]+)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SerialPattern { get; }

    /// <summary>
    /// Resolves a scan.
    /// </summary>
    /// <param name="rawPayload">The raw scan data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The "type" of the match ("bin", "serial_number", "lot", "item", "gs1_composite" or "unknown"), the matched
    /// "entity" and its summary "data".</returns>
    public Task<IReadOnlyDictionary<string, object?>> ScanAsync(string rawPayload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rawPayload);
        return ScanCoreAsync(rawPayload.Trim(), cancellationToken);
    }

    private static Dictionary<string, object?> ParseComposite(string raw)
    {
        var result = new Dictionary<string, object?>(StringComparer.Ordinal);
        Capture(result, "gtin", GtinPattern.Match(raw));
        Capture(result, "lot", LotPattern.Match(raw));
        Capture(result, "expiry_yymmdd", ExpiryPattern.Match(raw));
        Capture(result, "serial", SerialPattern.Match(raw));
        return result;
    }

    private static void Capture(Dictionary<string, object?> result, string key, Match match)
    {
        if (match.Success)
        {
            result[key] = match.Groups["value"].Value;
        }
    }

    private static Dictionary<string, object?> Result(string type, Dictionary<string, object?> entity, Dictionary<string, object?> data) =>
        new(StringComparer.Ordinal) { ["type"] = type, ["entity"] = entity, ["data"] = data };

    private static string? Date(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> BinEntity(WarehouseBin bin) =>
        new(StringComparer.Ordinal)
        {
            ["id"] = bin.Id,
            ["warehouse_rack_id"] = bin.WarehouseRackId,
            ["code"] = bin.Code,
            ["barcode"] = bin.Barcode,
            ["bin_type"] = bin.BinType,
            ["storage_type"] = bin.StorageType,
            ["is_locked"] = bin.IsLocked,
            ["block_reason"] = bin.BlockReason,
            ["pick_sequence"] = bin.PickSequence,
        };

    private static Dictionary<string, object?> SerialResult(StockSerialNumber serial) =>
        Result(
            "serial_number",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = serial.Id,
                ["stock_item_id"] = serial.StockItemId,
                ["serial_number"] = serial.SerialNumber,
                ["status"] = serial.Status,
                ["current_warehouse_bin_id"] = serial.CurrentWarehouseBinId,
                ["lot_id"] = serial.LotId,
            },
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["serial_id"] = serial.Id,
                ["serial_number"] = serial.SerialNumber,
                ["stock_item_id"] = serial.StockItemId,
                ["status"] = serial.Status,
            });

    private static Dictionary<string, object?> LotResult(StockLot lot) =>
        Result(
            "lot",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = lot.Id,
                ["stock_item_id"] = lot.StockItemId,
                ["lot_number"] = lot.LotNumber,
                ["supplier_lot_number"] = lot.SupplierLotNumber,
                ["manufacturing_date"] = Date(lot.ManufacturingDate),
                ["expiration_date"] = Date(lot.ExpirationDate),
                ["is_quarantined"] = lot.IsQuarantined,
            },
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["lot_id"] = lot.Id,
                ["lot_number"] = lot.LotNumber,
                ["stock_item_id"] = lot.StockItemId,
                ["expiration_date"] = Date(lot.ExpirationDate),
            });

    private static Dictionary<string, object?> ItemResult(StockItem item, decimal totalAvailable) =>
        Result(
            "item",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = item.Id,
                ["product_id"] = item.ProductId,
                ["category_id"] = item.CategoryId,
                ["sku"] = item.Sku,
                ["barcode_ean13"] = item.BarcodeEan13,
                ["barcode_custom"] = item.BarcodeCustom,
                ["name"] = item.Name,
                ["uom"] = item.Uom,
                ["tracking_type"] = item.TrackingType,
                ["is_active"] = item.IsActive,
            },
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["item_id"] = item.Id,
                ["sku"] = item.Sku,
                ["name"] = item.Name,
                ["uom"] = item.Uom,
                ["tracking_type"] = item.TrackingType,
                ["total_available"] = totalAvailable,
            });

    private async Task<IReadOnlyDictionary<string, object?>> ScanCoreAsync(string raw, CancellationToken cancellationToken)
    {
        var bin = (await bins.ListAsync(b => b.Barcode == raw, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (bin is not null)
        {
            var located = await locator.LocateAsync([bin.Id], cancellationToken).ConfigureAwait(false);
            return Result(
                "bin",
                BinEntity(bin),
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["bin_id"] = bin.Id,
                    ["bin_code"] = bin.Code,
                    ["warehouse_id"] = located.TryGetValue(bin.Id, out var location) ? location.WarehouseId : null,
                });
        }

        var serial = (await serials.ListAsync(s => s.SerialNumber == raw, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (serial is not null)
        {
            return SerialResult(serial);
        }

        var lot = (await lots.ListAsync(l => l.LotNumber == raw || l.SupplierLotNumber == raw, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (lot is not null)
        {
            return LotResult(lot);
        }

        var item = (await items.ListAsync(i => i.BarcodeEan13 == raw || i.Sku == raw || i.BarcodeCustom == raw, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (item is not null)
        {
            var itemId = item.Id;
            var itemQuants = await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false);
            return ItemResult(item, Math.Max(0m, itemQuants.Sum(q => q.QuantityOnHand) - itemQuants.Sum(q => q.QuantityReserved)));
        }

        var looksComposite = raw.Contains("(01)", StringComparison.Ordinal) || raw.StartsWith("01", StringComparison.Ordinal);
        var parsed = looksComposite ? ParseComposite(raw) : null;
        return parsed is { Count: > 0 }
            ? new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = "gs1_composite", ["data"] = parsed }
            : new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = "unknown", ["raw"] = raw };
    }
}
