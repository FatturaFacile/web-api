// <copyright file="ScanResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Finds the records a decoded scan points at, inside the active company.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="products">The catalog products.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="bins">The bins.</param>
/// <param name="units">The load units.</param>
/// <param name="quants">The stock records.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One read model per record kind.")]
public sealed class ScanResolver(
    IRepository<StockItem> items,
    IRepository<CatalogProduct> products,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<WarehouseBin> bins,
    IRepository<LoadUnit> units,
    IRepository<StockQuant> quants,
    BinLocator locator,
    IDateTimeProvider clock)
{
    /// <summary>The days before expiry that raise a warning.</summary>
    public const int NearExpiryDays = 30;

    /// <summary>Decodes a text with the current date.</summary>
    /// <param name="raw">The text.</param>
    /// <returns>The decoded scan.</returns>
    public DecodedScan Decode(string raw) => ScanCodeDecoder.Decode(raw, DateOnly.FromDateTime(clock.UtcNow));

    /// <summary>Resolves a decoded scan.</summary>
    /// <param name="scan">The scan.</param>
    /// <param name="warehouseId">Limits the stock to a warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<ScanResolution> ResolveAsync(DecodedScan scan, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scan);
        return ResolveCoreAsync(scan, warehouseId, cancellationToken);
    }

    /// <summary>Describes a bin with its place in the warehouse.</summary>
    /// <param name="bin">The bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<ScannedBinInfo> DescribeAsync(WarehouseBin bin, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bin);
        return DescribeCoreAsync(bin, cancellationToken);
    }

    private static List<string> GtinVariants(string gtin)
    {
        var trimmed = gtin.TrimStart('0');
        var variants = new List<string> { gtin };
        if (gtin.Length == 14)
        {
            variants.Add(gtin[1..]);
        }

        if (trimmed.Length > 0)
        {
            variants.Add(trimmed.PadLeft(13, '0'));
            variants.Add(trimmed.PadLeft(12, '0'));
            variants.Add(trimmed.PadLeft(8, '0'));
        }

        return [.. variants.Distinct(StringComparer.Ordinal)];
    }

    private static string? Plain(DecodedScan scan) =>
        string.Equals(scan.Kind, "code", StringComparison.Ordinal) && scan.Normalized.Length > 0 ? scan.Normalized : null;

    private async Task<ScanResolution> ResolveCoreAsync(DecodedScan scan, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var matched = new List<string>();
        var item = await FindItemAsync(scan, matched, cancellationToken).ConfigureAwait(false);
        var bin = await FindBinAsync(scan, matched, cancellationToken).ConfigureAwait(false);
        var unit = await FindUnitAsync(scan, matched, cancellationToken).ConfigureAwait(false);
        var lotNumber = scan.Attribute("lot") ?? (item is null ? Plain(scan) : null);
        var lot = await FindLotAsync(lotNumber, item?.Id, cancellationToken).ConfigureAwait(false);
        if (lot is not null)
        {
            matched.Add("lot");
        }

        var serial = await FindSerialAsync(scan.Attribute("serial") ?? (item is null ? Plain(scan) : null), item?.Id, cancellationToken).ConfigureAwait(false);
        if (serial is not null)
        {
            matched.Add("serial");
        }

        // A lot or serial number scanned alone reveals its item.
        var revealed = lot?.StockItemId ?? serial?.StockItemId;
        if (item is null && revealed is { } revealedId)
        {
            item = await items.GetByIdAsync(revealedId, cancellationToken).ConfigureAwait(false);
        }

        var entity = (unit, bin, item, serial, lot) switch
        {
            ({ }, _, _, _, _) => "load_unit",
            (_, { }, null, _, _) => "bin",
            (_, _, _, { }, _) => "serial",
            (_, _, { }, _, { }) => "lot",
            (_, _, { }, _, _) => "item",
            (_, _, _, _, { }) => "lot",
            _ => "unknown",
        };

        var expiryText = scan.Attribute("expiry_date") ?? scan.Attribute("best_before_date");
        var expiry = DateOnly.TryParseExact(expiryText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var scanned)
            ? scanned
            : lot?.ExpirationDate;
        var printedLot = scan.Attribute("lot");
        ScannedLotInfo? lotInfo = null;
        if (lot is not null)
        {
            lotInfo = new ScannedLotInfo(lot.Id, lot.LotNumber, Exists: true, lot.ExpirationDate, lot.IsQuarantined, AutoCreateEligible: false);
        }
        else if (printedLot is not null)
        {
            var eligible = string.Equals(item?.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal)
                || string.Equals(item?.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal);
            lotInfo = new ScannedLotInfo(Id: null, printedLot, Exists: false, ExpirationDate: null, IsQuarantined: false, eligible);
        }

        return new ScanResolution
        {
            Resolved = !string.Equals(entity, "unknown", StringComparison.Ordinal),
            EntityType = entity,
            MatchedBy = [.. matched.Distinct(StringComparer.Ordinal)],
            Item = item is null ? null : new ScannedItemInfo(item.Id, item.Sku, item.Name, item.Uom, item.TrackingType, item.BarcodeEan13, item.ProductId),
            Lot = lotInfo,
            Serial = serial is null ? null : new ScannedSerialInfo(serial.Id, serial.SerialNumber, serial.Status, serial.CurrentWarehouseBinId, serial.LotId),
            Bin = bin is null ? null : await DescribeAsync(bin, cancellationToken).ConfigureAwait(false),
            LoadUnit = unit is null ? null : new ScannedLoadUnitInfo(unit.Id, unit.Lpn, unit.Sscc, unit.Status, unit.ContainerType, unit.WarehouseId, unit.BinId),
            Expiry = Expiry(expiry),
            ScannedQuantity = scan.Attribute("count"),
            Weights = scan.Attributes.Where(a => string.Equals(a.Key, "net_weight_kg", StringComparison.Ordinal) || string.Equals(a.Key, "gross_weight_kg", StringComparison.Ordinal)).ToDictionary(StringComparer.Ordinal),
            Stock = item is null ? null : await StockAsync(item.Id, lot?.Id, warehouseId, cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<ScannedBinInfo> DescribeCoreAsync(WarehouseBin bin, CancellationToken cancellationToken)
    {
        var located = await locator.LocateAsync([bin.Id], cancellationToken).ConfigureAwait(false);
        var place = located.GetValueOrDefault(bin.Id);
        return new ScannedBinInfo(bin.Id, bin.Code, bin.Barcode, bin.BinType, place?.WarehouseId, place?.ZoneId, place?.ZoneType, bin.IsLocked);
    }

    private ScannedExpiryInfo Expiry(DateOnly? date)
    {
        if (date is not { } day)
        {
            return new ScannedExpiryInfo(Date: null, "none", DaysLeft: null);
        }

        var left = day.DayNumber - DateOnly.FromDateTime(clock.UtcNow).DayNumber;
        var status = left switch { < 0 => "expired", <= NearExpiryDays => "near_expiry", _ => "valid" };
        return new ScannedExpiryInfo(day, status, left);
    }

    private async Task<StockItem?> FindItemAsync(DecodedScan scan, List<string> matched, CancellationToken cancellationToken)
    {
        var gtin = scan.Attribute("gtin") ?? scan.Attribute("content_gtin");
        var aic = scan.Attribute("aic");
        if (gtin is not null || aic is not null)
        {
            // An Italian pharmaceutical code is stored as its nine digits, with the Code 39 "A", or as one of its GTINs.
            var aicCodes = aic is null ? [] : AicCode.Variants(aic).ToList();
            var codes = (gtin is null ? [] : GtinVariants(gtin)).Union(aicCodes, StringComparer.Ordinal).ToList();
            var productIds = (await products.ListAsync(p => p.Barcode != null && codes.Contains(p.Barcode), cancellationToken).ConfigureAwait(false))
                .Select(p => (Guid?)p.Id).ToList();
            var found = await items.ListAsync(
                i => codes.Contains(i.BarcodeEan13!)
                    || codes.Contains(i.BarcodeCustom!)
                    || productIds.Contains(i.ProductId)
                    || aicCodes.Contains(i.Sku),
                cancellationToken).ConfigureAwait(false);
            if (found.Count > 0)
            {
                matched.Add(aic is null ? "gtin" : "aic");
                return found.OrderBy(i => i.Sku, StringComparer.Ordinal).First();
            }
        }

        var sku = scan.Attribute("internal_sku") ?? scan.Attribute("sku");
        var plain = sku ?? Plain(scan);
        if (plain is null)
        {
            return null;
        }

        var byCode = await items.ListAsync(
            i => i.Sku == plain || i.BarcodeCustom == plain || (sku == null && i.BarcodeEan13 == plain),
            cancellationToken).ConfigureAwait(false);
        if (byCode.Count == 0)
        {
            return null;
        }

        matched.Add("sku");
        return byCode.OrderBy(i => i.Sku, StringComparer.Ordinal).First();
    }

    private async Task<WarehouseBin?> FindBinAsync(DecodedScan scan, List<string> matched, CancellationToken cancellationToken)
    {
        var codes = new[] { scan.Attribute("location"), Plain(scan) }.OfType<string>().ToList();
        if (codes.Count == 0)
        {
            return null;
        }

        var bin = (await bins.ListAsync(b => codes.Contains(b.Barcode) || codes.Contains(b.Code), cancellationToken).ConfigureAwait(false))
            .OrderBy(b => codes.Contains(b.Barcode) ? 0 : 1)
            .FirstOrDefault();
        if (bin is not null)
        {
            matched.Add("bin");
        }

        return bin;
    }

    private async Task<LoadUnit?> FindUnitAsync(DecodedScan scan, List<string> matched, CancellationToken cancellationToken)
    {
        var sscc = scan.Attribute("sscc");
        var lpn = Plain(scan);
        if (sscc is null && lpn is null)
        {
            return null;
        }

        var unit = (await units.ListAsync(u => (sscc != null && u.Sscc == sscc) || (lpn != null && u.Lpn == lpn), cancellationToken).ConfigureAwait(false))
            .FirstOrDefault();
        if (unit is not null)
        {
            matched.Add(sscc is null ? "lpn" : "sscc");
        }

        return unit;
    }

    private async Task<StockLot?> FindLotAsync(string? number, Guid? itemId, CancellationToken cancellationToken) =>
        number is null
            ? null
            : (await lots.ListAsync(l => (itemId == null || l.StockItemId == itemId) && (l.LotNumber == number || l.SupplierLotNumber == number), cancellationToken).ConfigureAwait(false))
                .FirstOrDefault();

    private async Task<StockSerialNumber?> FindSerialAsync(string? number, Guid? itemId, CancellationToken cancellationToken) =>
        number is null
            ? null
            : (await serials.ListAsync(s => s.SerialNumber == number && (itemId == null || s.StockItemId == itemId), cancellationToken).ConfigureAwait(false))
                .FirstOrDefault();

    private async Task<ScannedStockInfo> StockAsync(Guid itemId, Guid? lotId, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var rows = await quants.ListAsync(q => q.StockItemId == itemId && (lotId == null || q.LotId == lotId), cancellationToken).ConfigureAwait(false);
        var held = rows.Where(q => q.QuantityOnHand > 0m).ToList();
        var binIds = held.Select(q => q.WarehouseBinId).Distinct().ToList();
        if (warehouseId is { } warehouse)
        {
            var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
            held = [.. held.Where(q => located.GetValueOrDefault(q.WarehouseBinId)?.WarehouseId == warehouse)];
        }

        var barcodes = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.Barcode);
        var onHand = held.Sum(q => q.QuantityOnHand);
        var reserved = held.Sum(q => q.QuantityReserved);
        var largest = held.OrderByDescending(q => q.QuantityOnHand)
            .Take(10)
            .Select(q => new ScannedStockBin(q.WarehouseBinId, barcodes.GetValueOrDefault(q.WarehouseBinId), q.LotId, q.QuantityOnHand, q.QuantityAvailable))
            .ToList();
        return new ScannedStockInfo(onHand, reserved, onHand - reserved, largest);
    }
}
