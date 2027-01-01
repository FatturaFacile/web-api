// <copyright file="OptimizationData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Inventory.Abc;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization data.</summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The items.</param>
/// <param name="products">The products.</param>
/// <param name="movements">The movements.</param>
/// <param name="quants">The quants.</param>
/// <param name="orders">The orders.</param>
/// <param name="orderLines">The order lines.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="receiptItems">The receipt items.</param>
/// <param name="catalogs">The catalogs.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="locator">The locator.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class OptimizationData(
    IRepository<Warehouse> warehouses,
    IRepository<StockItem> items,
    IRepository<CatalogProduct> products,
    IRepository<StockMovement> movements,
    IRepository<StockQuant> quants,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<GoodsReceipt> receipts,
    IRepository<GoodsReceiptItem> receiptItems,
    IRepository<SupplierCatalog> catalogs,
    IRepository<Supplier> suppliers,
    BinLocator locator)
{
    /// <summary>Runs the warehouses async operation.</summary>
    /// <param name="only">The only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<Warehouse>> WarehousesAsync(Guid? only, CancellationToken cancellationToken)
    {
        var rows = await warehouses.ListAsync(w => w.IsActive && !w.IsVirtual, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(w => only is null || w.Id == only).OrderBy(w => w.Code, StringComparer.Ordinal)];
    }

    /// <summary>Runs the items async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<Guid, ItemFacts>> ItemsAsync(CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false);
        var productIds = rows.Where(i => i.ProductId != null).Select(i => i.ProductId!.Value).Distinct().ToArray();
        var linked = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return rows.ToDictionary(i => i.Id, i =>
        {
            var product = i.ProductId is { } id ? linked.GetValueOrDefault(id) : null;
            var standard = i.StandardCost > 0 ? i.StandardCost : product?.CostPrice ?? 0m;
            var cost = i.CurrentMovingAverageCost > 0 ? i.CurrentMovingAverageCost : standard;
            var sale = product?.SalePrice > 0 ? product.SalePrice : cost;
            return new ItemFacts(i.Id, i.Sku, i.Name, i.CategoryId, i.ProductId, (double)cost, (double)sale, i.UnitsPerCarton ?? 0);
        });
    }

    /// <summary>Runs the outbound async operation.</summary>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<(Guid Item, Guid Warehouse), Dictionary<DateOnly, DemandCell>>> OutboundAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rows = await movements
            .ListAsync(m => m.StockItemId != null && m.DestinationLocationId == null && m.ExecutedAt >= start && m.ExecutedAt < end, cancellationToken)
            .ConfigureAwait(false);
        var consumption = rows.Where(m => m.SourceLocationId != null && IsConsumption(m)).ToList();
        var bins = await locator.LocateAsync([.. consumption.Select(m => m.SourceLocationId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var demand = new Dictionary<(Guid Item, Guid Warehouse), Dictionary<DateOnly, DemandCell>>();
        foreach (var movement in consumption)
        {
            if (!bins.TryGetValue(movement.SourceLocationId!.Value, out var bin))
            {
                continue;
            }

            var key = (movement.StockItemId!.Value, bin.WarehouseId);
            if (!demand.TryGetValue(key, out var days))
            {
                demand[key] = days = [];
            }

            var day = DateOnly.FromDateTime(movement.ExecutedAt!.Value);
            var cell = days.GetValueOrDefault(day) ?? new DemandCell(0, 0, 0);
            days[day] = new DemandCell(cell.Quantity + (double)Math.Abs(movement.Quantity), cell.Value + (double)Math.Abs(movement.TotalValuation), cell.Picks + 1);
        }

        return demand;
    }

    /// <summary>Runs the stock async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<(Guid Item, Guid Warehouse), StockLevel>> StockAsync(CancellationToken cancellationToken)
    {
        var rows = await quants.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var bins = await locator.LocateAsync([.. rows.Select(q => q.WarehouseBinId).Distinct()], cancellationToken).ConfigureAwait(false);
        return rows.Where(q => bins.ContainsKey(q.WarehouseBinId))
            .GroupBy(q => (q.StockItemId, bins[q.WarehouseBinId].WarehouseId))
            .ToDictionary(g => g.Key, g => new StockLevel((double)g.Sum(q => q.QuantityOnHand), (double)g.Sum(q => q.QuantityReserved), g.Min(q => q.CreatedAt)));
    }

    /// <summary>Runs the available in warehouse async operation.</summary>
    /// <param name="itemId">The item id.</param>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<decimal> AvailableInWarehouseAsync(Guid itemId, Guid warehouseId, CancellationToken cancellationToken)
    {
        var binIds = (await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false)).ToArray();
        var rows = await quants.ListAsync(q => q.StockItemId == itemId && binIds.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false);
        return Math.Max(0m, rows.Sum(q => q.QuantityOnHand) - rows.Sum(q => q.QuantityReserved));
    }

    /// <summary>Runs the lead times async operation.</summary>
    /// <param name="since">The since.</param>
    /// <param name="facts">The facts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ILookup<Guid, LeadTimeSampleDto>> LeadTimesAsync(DateOnly since, IReadOnlyDictionary<Guid, ItemFacts> facts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return ReadLeadTimesAsync(since, facts, cancellationToken);
    }

    /// <summary>Runs the catalogue terms async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<string, (double? LeadTimeDays, double MinimumQuantity)>> CatalogueTermsAsync(CancellationToken cancellationToken)
    {
        var rows = await catalogs.ListAsync(c => c.IsActive && c.InternalSku != null, cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(c => c.InternalSku!, StringComparer.Ordinal).ToDictionary(
            g => g.Key,
            g =>
            {
                var days = g.Average(c => c.LeadTimeDays);
                return (days > 0 ? days : (double?)null, (double)g.Max(c => c.MinimumOrderQuantity));
            },
            StringComparer.Ordinal);
    }

    private static bool IsConsumption(StockMovement movement) =>
        movement.MovementType is null || !AbcClassificationService.NonConsumptionTypes.Contains(movement.MovementType, StringComparer.Ordinal);

    private async Task<HashSet<(Guid Item, Guid Order)>> ViaCatalogueAsync(Guid[] orderIds, IReadOnlyDictionary<Guid, ItemFacts> facts, CancellationToken cancellationToken)
    {
        var lines = await orderLines.ListAsync(l => orderIds.Contains(l.PurchaseOrderId) && l.SupplierCatalogId != null, cancellationToken).ConfigureAwait(false);
        var catalogIds = lines.Select(l => l.SupplierCatalogId!.Value).Distinct().ToArray();
        var skus = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id) && c.InternalSku != null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.InternalSku!);
        var bySku = facts.Values.ToLookup(f => f.Sku, f => f.Id, StringComparer.Ordinal);
        return [.. lines.Where(l => skus.ContainsKey(l.SupplierCatalogId!.Value)).SelectMany(l => bySku[skus[l.SupplierCatalogId!.Value]].Select(item => (item, l.PurchaseOrderId)))];
    }

    private async Task<HashSet<(Guid Item, Guid Order)>> ViaReceiptsAsync(IReadOnlyList<GoodsReceipt> goods, IReadOnlyDictionary<Guid, ItemFacts> facts, CancellationToken cancellationToken)
    {
        var orderOf = goods.ToDictionary(r => r.Id, r => r.PurchaseOrderId!.Value);
        var receiptIds = orderOf.Keys.ToArray();
        var lines = await receiptItems.ListAsync(i => receiptIds.Contains(i.GoodsReceiptId) && i.ProductId != null, cancellationToken).ConfigureAwait(false);
        var byProduct = facts.Values.Where(f => f.ProductId is not null).ToLookup(f => f.ProductId!.Value, f => f.Id);
        return [.. lines.SelectMany(l => byProduct[l.ProductId!.Value].Select(item => (item, orderOf[l.GoodsReceiptId])))];
    }

    private async Task<ILookup<Guid, LeadTimeSampleDto>> ReadLeadTimesAsync(DateOnly since, IReadOnlyDictionary<Guid, ItemFacts> facts, CancellationToken cancellationToken)
    {
        var recent = (await orders.ListAsync(o => o.Date >= since, cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var orderIds = recent.Keys.ToArray();
        var goods = await receipts.ListAsync(r => r.PurchaseOrderId != null && orderIds.Contains(r.PurchaseOrderId.Value), cancellationToken).ConfigureAwait(false);
        var received = goods.GroupBy(r => r.PurchaseOrderId!.Value).ToDictionary(g => g.Key, g => g.Min(r => r.Date));
        var supplierIds = recent.Values.Select(o => o.SupplierId).Distinct().ToArray();
        var names = (await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
        var pairs = await ViaCatalogueAsync(orderIds, facts, cancellationToken).ConfigureAwait(false);
        pairs.UnionWith(await ViaReceiptsAsync(goods, facts, cancellationToken).ConfigureAwait(false));
        return pairs.Where(p => received.ContainsKey(p.Order)).ToLookup(p => p.Item, p =>
        {
            var order = recent[p.Order];
            var days = Math.Max(0, received[p.Order].DayNumber - order.Date.DayNumber);
            return new LeadTimeSampleDto(order.Id, order.OrderNumber, names.GetValueOrDefault(order.SupplierId), order.Date, received[p.Order], days);
        });
    }
}
