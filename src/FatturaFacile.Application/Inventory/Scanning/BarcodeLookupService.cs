// <copyright file="BarcodeLookupService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Resolves a scanned code for handhelds (the legacy "BarcodeLookupService"), read only: GS1-128 strings are decoded first;
/// plain codes are tried as GTIN-8/12/13/14 (on the stock item or the barcode of its catalogue product), SKU or internal
/// barcode, bin barcode, lot or supplier lot number and serial number. Every match carries its stock.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="bins">The bins.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="snapshots">The stock snapshot builder.</param>
/// <param name="locator">The bin locator.</param>
public sealed class BarcodeLookupService(
    IRepository<StockItem> items,
    IRepository<CatalogProduct> products,
    IRepository<WarehouseBin> bins,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    StockSnapshotBuilder snapshots,
    BinLocator locator)
{
    private static readonly int[] GtinLengths = [8, 12, 13, 14];

    /// <summary>
    /// Looks a code up.
    /// </summary>
    /// <param name="code">The scanned code.</param>
    /// <param name="warehouseId">The warehouse to limit the stock to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code, its GS1 elements and its matches.</returns>
    public Task<BarcodeLookupResult> LookupAsync(string code, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return LookupCoreAsync(code.Trim(), warehouseId, cancellationToken);
    }

    private static bool IsGtin(string code) => code.All(char.IsAsciiDigit) && GtinLengths.Contains(code.Length);

    private async Task<BarcodeLookupResult> LookupCoreAsync(string code, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var gs1 = Gs1Parser.Parse(code);
        var matches = new List<IReadOnlyDictionary<string, object?>>();
        if (gs1.Count > 0)
        {
            if (gs1.TryGetValue("gtin", out var gtin))
            {
                matches.AddRange(await ItemsAsync(Gs1Parser.GtinVariants(gtin), warehouseId, cancellationToken).ConfigureAwait(false));
            }

            if (gs1.TryGetValue("lot", out var lot))
            {
                matches.AddRange(await LotsAsync(lot, warehouseId, cancellationToken).ConfigureAwait(false));
            }

            if (gs1.TryGetValue("serial", out var serial))
            {
                matches.AddRange(await SerialsAsync(serial, cancellationToken).ConfigureAwait(false));
            }

            return new BarcodeLookupResult(code, gs1, matches);
        }

        var codes = IsGtin(code) ? Gs1Parser.GtinVariants(code) : [code];
        matches.AddRange(await BinsAsync(code, cancellationToken).ConfigureAwait(false));
        matches.AddRange(await ItemsAsync(codes, warehouseId, cancellationToken).ConfigureAwait(false));
        matches.AddRange(await LotsAsync(code, warehouseId, cancellationToken).ConfigureAwait(false));
        matches.AddRange(await SerialsAsync(code, cancellationToken).ConfigureAwait(false));
        return new BarcodeLookupResult(code, Array.Empty<string>(), matches);
    }

    private async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> ItemsAsync(IReadOnlyList<string> codes, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var codeArray = codes.ToArray();
        var productIds = (await products.ListAsync(p => p.Barcode != null && codeArray.Contains(p.Barcode), cancellationToken).ConfigureAwait(false)).Select(p => (Guid?)p.Id).ToArray();
        var rows = await items.ListAsync(
            i => codeArray.Contains(i.BarcodeEan13) || codeArray.Contains(i.Sku) || codeArray.Contains(i.BarcodeCustom) || productIds.Contains(i.ProductId),
            cancellationToken).ConfigureAwait(false);
        var result = new List<IReadOnlyDictionary<string, object?>>();
        foreach (var item in rows.OrderBy(i => i.Sku, StringComparer.Ordinal))
        {
            var itemId = item.Id;
            result.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["type"] = "item",
                ["stock_item_id"] = item.Id,
                ["product_id"] = item.ProductId,
                ["sku"] = item.Sku,
                ["name"] = item.Name,
                ["uom"] = item.Uom,
                ["tracking_type"] = item.TrackingType,
                ["stock"] = await snapshots.DescribeAsync(q => q.StockItemId == itemId, warehouseId, cancellationToken).ConfigureAwait(false),
            });
        }

        return result;
    }

    private async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> BinsAsync(string code, CancellationToken cancellationToken)
    {
        var rows = await bins.ListAsync(b => b.Barcode == code, cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync([.. rows.Select(b => b.Id)], cancellationToken).ConfigureAwait(false);
        var result = new List<IReadOnlyDictionary<string, object?>>();
        foreach (var bin in rows)
        {
            _ = located.TryGetValue(bin.Id, out var location);
            var binId = bin.Id;
            result.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["type"] = "bin",
                ["warehouse_bin_id"] = bin.Id,
                ["warehouse_id"] = location?.WarehouseId,
                ["code"] = bin.Code,
                ["barcode"] = bin.Barcode,
                ["bin_type"] = bin.BinType,
                ["zone_type"] = location?.ZoneType,
                ["is_locked"] = bin.IsLocked,
                ["stock"] = await snapshots.DescribeAsync(q => q.WarehouseBinId == binId, warehouseId: null, cancellationToken).ConfigureAwait(false),
            });
        }

        return result;
    }

    private async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LotsAsync(string code, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var rows = await lots.ListAsync(l => l.LotNumber == code || l.SupplierLotNumber == code, cancellationToken).ConfigureAwait(false);
        var itemIds = rows.Select(l => l.StockItemId).Distinct().ToArray();
        var skus = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.Sku);
        var result = new List<IReadOnlyDictionary<string, object?>>();
        foreach (var lot in rows.OrderBy(l => l.LotNumber, StringComparer.Ordinal))
        {
            var lotId = lot.Id;
            result.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["type"] = "lot",
                ["lot_id"] = lot.Id,
                ["lot_number"] = lot.LotNumber,
                ["supplier_lot_number"] = lot.SupplierLotNumber,
                ["stock_item_id"] = lot.StockItemId,
                ["sku"] = skus.GetValueOrDefault(lot.StockItemId),
                ["expiration_date"] = lot.ExpirationDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["is_quarantined"] = lot.IsQuarantined,
                ["stock"] = await snapshots.DescribeAsync(q => q.LotId == lotId, warehouseId, cancellationToken).ConfigureAwait(false),
            });
        }

        return result;
    }

    private async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> SerialsAsync(string code, CancellationToken cancellationToken)
    {
        var rows = await serials.ListAsync(s => s.SerialNumber == code, cancellationToken).ConfigureAwait(false);
        var itemIds = rows.Select(s => s.StockItemId).Distinct().ToArray();
        var skus = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.Sku);
        return
        [
            .. rows.Select(s => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["type"] = "serial_number",
                ["serial_number_id"] = s.Id,
                ["serial_number"] = s.SerialNumber,
                ["stock_item_id"] = s.StockItemId,
                ["sku"] = skus.GetValueOrDefault(s.StockItemId),
                ["status"] = s.Status,
                ["warehouse_bin_id"] = s.CurrentWarehouseBinId,
                ["lot_id"] = s.LotId,
            }),
        ];
    }
}
