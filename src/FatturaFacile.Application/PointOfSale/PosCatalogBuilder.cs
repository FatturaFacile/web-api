// <copyright file="PosCatalogBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Builds the offline catalog of a till: products with stock of its warehouse, categories, price lists, customers, lots and serials.</summary>
/// <param name="products">The products.</param>
/// <param name="categories">The categories.</param>
/// <param name="priceLists">The price lists.</param>
/// <param name="prices">The price list items.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="items">The stock items.</param>
/// <param name="zones">The warehouse zones.</param>
/// <param name="aisles">The aisles.</param>
/// <param name="racks">The racks.</param>
/// <param name="bins">The bins.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="vatCodes">The VAT codes.</param>
/// <param name="shortfalls">The goods sold beyond the stock.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one snapshot, injected.")]
public sealed class PosCatalogBuilder(
    IRepository<CatalogProduct> products,
    IRepository<ProductCategory> categories,
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> prices,
    IRepository<Contact> contacts,
    IRepository<StockItem> items,
    IRepository<WarehouseZone> zones,
    IRepository<WarehouseAisle> aisles,
    IRepository<WarehouseRack> racks,
    IRepository<WarehouseBin> bins,
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<LedgerVatCode> vatCodes,
    IRepository<PosStockShortfall> shortfalls,
    IQueryExecutor executor,
    PosPresenter presenter,
    IDateTimeProvider clock)
{
    private const int CustomerLimit = 5000;

    /// <summary>Builds the snapshot.</summary>
    /// <param name="terminal">The till.</param>
    /// <param name="warehouse">Its warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot.</returns>
    public Task<PosCatalogSnapshotDto> BuildAsync(PosTerminal terminal, Warehouse warehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        ArgumentNullException.ThrowIfNull(warehouse);
        return BuildCoreAsync(terminal, warehouse, cancellationToken);
    }

    /// <summary>Flattens a price list with its parents, applying their adjustments.</summary>
    /// <param name="list">The list.</param>
    /// <param name="all">The active lists by identifier.</param>
    /// <param name="rows">The items by list.</param>
    /// <returns>The flattened list.</returns>
    internal static PosPriceListRow Merge(PriceList list, Dictionary<Guid, PriceList> all, ILookup<Guid, PriceListItem> rows)
    {
        var merged = new Dictionary<(Guid Product, decimal Quantity), PosPriceRow>();
        var factor = 1m;
        var seen = new HashSet<Guid>();
        var current = list;
        while (current is not null && seen.Add(current.Id))
        {
            foreach (var item in rows[current.Id])
            {
                var price = Math.Round(item.Price * factor, 4, MidpointRounding.AwayFromZero);
                _ = merged.TryAdd((item.ProductId, item.MinQuantity), new PosPriceRow(item.ProductId, price, item.MinQuantity));
            }

            factor *= (100m + (current.PriceAdjustmentPercent ?? 0m)) / 100m;
            current = current.ParentPriceListId is { } parent ? all.GetValueOrDefault(parent) : null;
        }

        return new PosPriceListRow(list.Id, list.Name, list.Currency, list.IsDefault, [.. merged.Values]);
    }

    private static PosProductRow Row(CatalogProduct product, StockItem? item, decimal available, IReadOnlyList<LedgerVatCode> codes)
    {
        string[] barcodes = [.. new[] { product.Barcode, item?.BarcodeEan13, item?.BarcodeCustom }.OfType<string>().Where(b => b.Length > 0).Distinct(StringComparer.Ordinal)];
        return new PosProductRow(
            product.Id,
            product.Sku,
            product.Name,
            barcodes.Length > 0 ? barcodes[0] : null,
            barcodes,
            product.CategoryId,
            product.SalePrice,
            product.TaxRate,
            codes.FirstOrDefault(c => (c.TaxRatePercent ?? c.Rate) == product.TaxRate)?.Id,
            product.TrackInventory,
            item?.TrackingType ?? StockItem.TrackingNone,
            available,
            product.UnitMeasure,
            product.ParentId,
            product.IsVariant);
    }

    private static bool IsHeld(string? complianceStatus) =>
        string.Equals(complianceStatus, "quarantine", StringComparison.Ordinal)
        || string.Equals(complianceStatus, "blocked", StringComparison.Ordinal)
        || string.Equals(complianceStatus, "expired", StringComparison.Ordinal);

    private async Task<PosCatalogSnapshotDto> BuildCoreAsync(PosTerminal terminal, Warehouse warehouse, CancellationToken cancellationToken)
    {
        var sellable = await products.ListAsync(p => p.IsActive, cancellationToken).ConfigureAwait(false);
        var productIds = sellable.Select(p => p.Id).ToArray();
        var stockItems = await items.ListAsync(i => i.ProductId != null && productIds.Contains(i.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var itemIds = stockItems.Select(i => i.Id).ToArray();
        var stock = await quants.ListAsync(q => itemIds.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false);
        var available = await AvailableAsync(warehouse.Id, stockItems, stock, cancellationToken).ConfigureAwait(false);
        var itemByProduct = stockItems.GroupBy(i => i.ProductId!.Value).ToDictionary(g => g.Key, g => g.First());
        var codes = (await vatCodes.ListAsync(c => c.IsActive && c.CountryIso == terminal.Jurisdiction, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.Code, StringComparer.Ordinal)
            .ToList();
        var warehouseId = warehouse.Id;
        foreach (var missing in await shortfalls.ListAsync(s => s.WarehouseId == warehouseId && s.OpenQuantity > 0m, cancellationToken).ConfigureAwait(false))
        {
            available[missing.ProductId] = available.GetValueOrDefault(missing.ProductId) - missing.OpenQuantity;
        }

        var categoryRows = await categories.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var customers = await executor.ToListAsync(
            contacts.Query()
                .Where(c => c.Type == ContactTypes.Customer || c.Type == ContactTypes.Client)
                .OrderBy(c => c.CompanyName).ThenBy(c => c.Id)
                .Take(CustomerLimit),
            cancellationToken).ConfigureAwait(false);

        return new PosCatalogSnapshotDto(
            clock.UtcNow,
            await presenter.TerminalAsync(terminal, cancellationToken).ConfigureAwait(false),
            new PosWarehouseRow(warehouse.Id, warehouse.Code, warehouse.Name),
            [.. categoryRows.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).Select(c => new PosCategoryRow(c.Id, c.Name, c.ParentId))],
            [.. sellable.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).Select(p => Row(p, itemByProduct.GetValueOrDefault(p.Id), available.GetValueOrDefault(p.Id), codes))],
            await PriceListsAsync(terminal, cancellationToken).ConfigureAwait(false),
            [.. customers.Select(PosCustomerRows.From)],
            await LotsAsync(stockItems, stock, cancellationToken).ConfigureAwait(false),
            await SerialsAsync(stockItems, warehouse.Id, cancellationToken).ConfigureAwait(false),
            [.. codes.Select(c => new PosVatRuleRow(c.Id, c.Code, c.Description, c.TaxRatePercent ?? c.Rate, c.Nature))]);
    }

    private async Task<Dictionary<Guid, decimal>> AvailableAsync(Guid warehouseId, IReadOnlyList<StockItem> stockItems, IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        var zoneIds = (await zones.ListAsync(z => z.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false)).Select(z => z.Id).ToArray();
        var aisleIds = (await aisles.ListAsync(a => zoneIds.Contains(a.WarehouseZoneId), cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToArray();
        var rackIds = (await racks.ListAsync(r => aisleIds.Contains(r.WarehouseAisleId), cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToArray();
        var binIds = (await bins.ListAsync(b => rackIds.Contains(b.WarehouseRackId), cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        var productByItem = stockItems.ToDictionary(i => i.Id, i => i.ProductId!.Value);
        return stock
            .Where(q => binIds.Contains(q.WarehouseBinId))
            .GroupBy(q => productByItem[q.StockItemId])
            .ToDictionary(g => g.Key, g => g.Sum(q => q.QuantityOnHand - q.QuantityReserved));
    }

    private async Task<IReadOnlyList<PosPriceListRow>> PriceListsAsync(PosTerminal terminal, CancellationToken cancellationToken)
    {
        var all = (await priceLists.ListAsync(l => l.IsActive, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var assigned = (await executor.ToListAsync(
            contacts.Query().Where(c => c.PriceListId != null).Select(c => c.PriceListId!.Value).Distinct(),
            cancellationToken).ConfigureAwait(false)).ToHashSet();
        var usable = all.Values.Where(l => l.IsDefault || l.Id == terminal.PriceListId || assigned.Contains(l.Id)).OrderBy(l => l.Name, StringComparer.OrdinalIgnoreCase).ToList();
        var listIds = all.Keys.ToArray();
        var rows = (await prices.ListAsync(i => listIds.Contains(i.PriceListId), cancellationToken).ConfigureAwait(false)).ToLookup(i => i.PriceListId);
        return [.. usable.Select(list => Merge(list, all, rows))];
    }

    private async Task<IReadOnlyList<PosLotRow>> LotsAsync(IReadOnlyList<StockItem> stockItems, IReadOnlyList<StockQuant> stock, CancellationToken cancellationToken)
    {
        var productByItem = stockItems.Where(i => string.Equals(i.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal)).ToDictionary(i => i.Id, i => i.ProductId!.Value);
        if (productByItem.Count == 0)
        {
            return [];
        }

        var onHand = stock.Where(q => q.LotId != null).GroupBy(q => q.LotId!.Value).ToDictionary(g => g.Key, g => g.Sum(q => q.QuantityOnHand));
        var itemIds = productByItem.Keys.ToArray();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var rows = await lots.ListAsync(l => itemIds.Contains(l.StockItemId) && !l.IsQuarantined && (l.ExpirationDate == null || l.ExpirationDate >= today), cancellationToken).ConfigureAwait(false);
        return rows
            .Where(l => !IsHeld(l.ComplianceStatus) && onHand.GetValueOrDefault(l.Id) > 0m)
            .OrderBy(l => l.ExpirationDate)
            .Select(l => new PosLotRow(l.Id, productByItem[l.StockItemId], l.LotNumber, l.ExpirationDate, onHand[l.Id]))
            .ToList();
    }

    private async Task<IReadOnlyList<PosSerialRow>> SerialsAsync(IReadOnlyList<StockItem> stockItems, Guid warehouseId, CancellationToken cancellationToken)
    {
        var productByItem = stockItems.Where(i => string.Equals(i.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal)).ToDictionary(i => i.Id, i => i.ProductId!.Value);
        if (productByItem.Count == 0)
        {
            return [];
        }

        var itemIds = productByItem.Keys.ToArray();
        var rows = await serials.ListAsync(
            s => itemIds.Contains(s.StockItemId) && s.Status == StockSerialNumber.InStock && (s.CurrentWarehouseId == null || s.CurrentWarehouseId == warehouseId),
            cancellationToken).ConfigureAwait(false);
        return rows
            .Where(s => !IsHeld(s.ComplianceStatus))
            .OrderBy(s => s.SerialNumber, StringComparer.Ordinal)
            .Select(s => new PosSerialRow(s.Id, productByItem[s.StockItemId], s.SerialNumber))
            .ToList();
    }
}
