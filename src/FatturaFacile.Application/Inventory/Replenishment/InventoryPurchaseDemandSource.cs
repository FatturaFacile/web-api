// <copyright file="InventoryPurchaseDemandSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// The demand the stock of the tenant has for the procurement module (the reorder rule half of the legacy "PurchaseSuggestionService::generate"):
/// a rule whose position, the stock the warehouse can still give plus what is on order, is at or below the reorder point asks for the
/// larger of the economic order quantity and what brings the position up to the maximum. The planned orders of the MRP are not part of it.
/// </summary>
/// <param name="rules">The reorder rules.</param>
/// <param name="items">The stock items.</param>
/// <param name="calculator">The replenishment calculator.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="catalogs">The supplier catalogues.</param>
public sealed class InventoryPurchaseDemandSource(
    IRepository<StockReorderRule> rules,
    IRepository<StockItem> items,
    ReplenishmentCalculator calculator,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<SupplierCatalog> catalogs)
    : IPurchaseDemandSource
{
    private static readonly string[] OpenStatuses =
    [
        PurchaseOrderStatus.Draft,
        PurchaseOrderStatus.PendingApproval,
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.PartiallyReceived,
    ];

    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseDemand>> ListAsync(DateOnly today, CancellationToken cancellationToken) =>
        ListCoreAsync(today, cancellationToken);

    private async Task<IReadOnlyList<PurchaseDemand>> ListCoreAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var found = (await rules.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).ToList();
        var itemIds = found.Select(r => r.StockItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var onOrder = await OnOrderBySkuAsync(cancellationToken).ConfigureAwait(false);
        var demand = new List<PurchaseDemand>();
        foreach (var rule in found)
        {
            if (!stock.TryGetValue(rule.StockItemId, out var item))
            {
                continue;
            }

            var available = await calculator.AvailableInWarehouseAsync(item.Id, rule.WarehouseId, cancellationToken).ConfigureAwait(false);
            var position = available + onOrder.GetValueOrDefault(item.Sku);
            if (position > rule.ReorderPoint)
            {
                continue;
            }

            var quantity = InventoryMath.Quantity(Math.Max(rule.EconomicOrderQuantity, rule.MaxStockLevel - position));
            if (quantity > 0m)
            {
                demand.Add(new PurchaseDemand(PurchaseSuggestionSources.ReorderRule, rule.Id.ToString(), item.Id, rule.WarehouseId, item.Sku, item.Name, quantity, item.Uom, today.AddDays(rule.LeadTimeDays), rule.PreferredSupplierId));
            }
        }

        return demand;
    }

    private async Task<Dictionary<string, decimal>> OnOrderBySkuAsync(CancellationToken cancellationToken)
    {
        var onOrder = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var open = (await orders.ListAsync(o => OpenStatuses.Contains(o.Status), cancellationToken).ConfigureAwait(false)).Select(o => o.Id).ToArray();
        var lines = await orderLines.ListAsync(l => open.Contains(l.PurchaseOrderId) && l.SupplierCatalogId != null, cancellationToken).ConfigureAwait(false);
        var catalogIds = lines.Select(l => l.SupplierCatalogId!.Value).Distinct().ToArray();
        var skus = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .Where(c => c.InternalSku is not null)
            .ToDictionary(c => c.Id, c => c.InternalSku!);
        foreach (var line in lines)
        {
            if (skus.TryGetValue(line.SupplierCatalogId!.Value, out var sku))
            {
                onOrder[sku] = onOrder.GetValueOrDefault(sku) + Math.Max(0m, line.QuantityOrdered - line.QuantityCancelled - line.QuantityReceived);
            }
        }

        return onOrder;
    }
}
