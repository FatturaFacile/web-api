// <copyright file="TerminalCodeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Scanning;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Turns the codes a handheld terminal scanned into bins, items and lots (the legacy "WarehouseTerminalService::resolveBin",
/// "resolveItem" and "existingLot"), reading the codes with the barcode scanner of the inventory module.
/// </summary>
/// <param name="scanner">The barcode scanner.</param>
/// <param name="bins">The bins.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The stock lots.</param>
public sealed class TerminalCodeResolver(BarcodeScanner scanner, IRepository<WarehouseBin> bins, IRepository<StockItem> items, IRepository<StockLot> lots)
{
    /// <summary>
    /// Finds the bin a code stands for.
    /// </summary>
    /// <param name="field">The field that carried the code, for the error.</param>
    /// <param name="code">The scanned code (the barcode of the bin).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">No bin has the code.</exception>
    public Task<WarehouseBin> BinAsync(string field, string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(code);
        return BinCoreAsync(field, code.Trim(), cancellationToken);
    }

    /// <summary>
    /// Finds the item a code stands for: an item, a lot or a serial number code, or a GS1 composite code.
    /// </summary>
    /// <param name="code">The scanned code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item with the lot and expiry the code carried.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">No item answers the code.</exception>
    public Task<ScannedItem> ItemAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return ItemCoreAsync(code, cancellationToken);
    }

    /// <summary>
    /// Finds a lot of an item by its number.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The item has no such lot.</exception>
    public Task<StockLot> LotAsync(StockItem item, string lotNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(lotNumber);
        return LotCoreAsync(item, lotNumber, cancellationToken);
    }

    private static DateOnly? ExpiryOf(string? yymmdd)
    {
        if (yymmdd is not { Length: 6 })
        {
            return null;
        }

        var endOfMonth = string.Equals(yymmdd[4..], "00", StringComparison.Ordinal);
        var text = endOfMonth ? yymmdd[..4] + "01" : yymmdd;
        DateOnly? expiry = null;
        if (DateOnly.TryParseExact(text, "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            expiry = endOfMonth ? date.AddMonths(1).AddDays(-1) : date;
        }

        return expiry;
    }

    private static Guid? IdOf(IReadOnlyDictionary<string, object?>? map, string key) => map is not null && map.TryGetValue(key, out var value) && value is Guid id ? id : null;

    private static string? TextOf(IReadOnlyDictionary<string, object?>? map, string key) => map is not null && map.TryGetValue(key, out var value) ? value as string : null;

    private static IReadOnlyDictionary<string, object?>? MapOf(IReadOnlyDictionary<string, object?> scan, string key) =>
        scan.TryGetValue(key, out var value) ? value as IReadOnlyDictionary<string, object?> : null;

    private async Task<WarehouseBin> BinCoreAsync(string field, string code, CancellationToken cancellationToken) =>
        (await bins.ListAsync(b => b.Barcode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw InventoryTerminalErrors.Location(field, code);

    private async Task<StockLot> LotCoreAsync(StockItem item, string lotNumber, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        return (await lots.ListAsync(l => l.StockItemId == itemId && l.LotNumber == lotNumber, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw InventoryTerminalErrors.Lot(lotNumber, item.Sku);
    }

    private async Task<ScannedItem> ItemCoreAsync(string code, CancellationToken cancellationToken)
    {
        var scan = await scanner.ScanAsync(code, cancellationToken).ConfigureAwait(false);
        var type = TextOf(scan, "type");
        var entity = MapOf(scan, "entity");
        var resolved = type switch
        {
            "item" => await ByIdAsync(IdOf(entity, "id"), lotNumber: null, cancellationToken).ConfigureAwait(false),
            "lot" => await ByIdAsync(IdOf(entity, "stock_item_id"), TextOf(entity, "lot_number"), cancellationToken).ConfigureAwait(false),
            "serial_number" => await ByIdAsync(IdOf(entity, "stock_item_id"), await LotNumberOfAsync(IdOf(entity, "lot_id"), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false),
            "gs1_composite" => await FromGs1Async(MapOf(scan, "data"), cancellationToken).ConfigureAwait(false),
            _ => null,
        };
        return resolved ?? throw InventoryTerminalErrors.Item(code);
    }

    private async Task<ScannedItem?> ByIdAsync(Guid? itemId, string? lotNumber, CancellationToken cancellationToken)
    {
        var item = itemId is { } id ? await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return item is null ? null : new ScannedItem(item, lotNumber, Expiry: null);
    }

    private async Task<string?> LotNumberOfAsync(Guid? lotId, CancellationToken cancellationToken)
    {
        var lot = lotId is { } id ? await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return lot?.LotNumber;
    }

    private async Task<ScannedItem?> FromGs1Async(IReadOnlyDictionary<string, object?>? data, CancellationToken cancellationToken)
    {
        var gtin = TextOf(data, "gtin") ?? string.Empty;
        if (gtin.Length == 0)
        {
            return null;
        }

        var trimmed = gtin.TrimStart('0');
        var shortened = gtin[1..];
        var item = (await items.ListAsync(i => i.BarcodeEan13 == gtin || i.BarcodeEan13 == trimmed || i.BarcodeEan13 == shortened, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return item is null ? null : new ScannedItem(item, TextOf(data, "lot"), ExpiryOf(TextOf(data, "expiry_yymmdd")));
    }
}
