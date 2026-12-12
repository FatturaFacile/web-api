// <copyright file="PickingWaveStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Dashboard;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The stock of a warehouse a simulated wave draws from: what is free per stock item, shared by the orders of the wave in turn.
/// </summary>
public sealed class PickingWaveStock
{
    private readonly IReadOnlyDictionary<Guid, StockItem> _byProduct;
    private readonly Dictionary<Guid, decimal> _free;

    /// <summary>
    /// Initializes a new instance of the <see cref="PickingWaveStock"/> class.
    /// </summary>
    /// <param name="byProduct">The stock item of each product.</param>
    /// <param name="free">The free quantity of each stock item.</param>
    public PickingWaveStock(IReadOnlyDictionary<Guid, StockItem> byProduct, IReadOnlyDictionary<Guid, decimal> free)
    {
        ArgumentNullException.ThrowIfNull(byProduct);
        ArgumentNullException.ThrowIfNull(free);
        _byProduct = byProduct;
        _free = free.ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    /// <summary>Gets the quantity of an order line that is still to ship.</summary>
    /// <param name="item">The line.</param>
    /// <returns>The open quantity, never negative.</returns>
    public static decimal OpenQuantity(SalesOrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Math.Max(0m, item.Quantity - item.QuantityDelivered);
    }

    /// <summary>Gets the weight of one unit of a product: the gross weight, else the net weight, else zero.</summary>
    /// <param name="productId">The product.</param>
    /// <returns>The weight in kilograms.</returns>
    public decimal UnitWeight(Guid productId) =>
        _byProduct.TryGetValue(productId, out var item) ? Weight(item) : 0m;

    /// <summary>
    /// Takes from the free stock what the open lines of an order need. A line keeps what the order already reserved and draws the rest
    /// from the free stock of its item.
    /// </summary>
    /// <param name="open">The open lines.</param>
    /// <returns>What could be supplied and what is short.</returns>
    public PickingWaveSupply Supply(IReadOnlyList<SalesOrderItem> open)
    {
        ArgumentNullException.ThrowIfNull(open);
        var shortages = new List<PickingWaveShortageDto>();
        var units = 0m;
        var lines = 0;
        foreach (var item in open)
        {
            var wanted = OpenQuantity(item);
            var supplied = Take(item, wanted);
            units += supplied;
            if (supplied > 0m)
            {
                lines++;
            }

            if (wanted > supplied)
            {
                var sku = _byProduct.GetValueOrDefault(item.ProductId!.Value)?.Sku;
                shortages.Add(new PickingWaveShortageDto(item.Id, item.ProductId, sku, DashboardFormat.Quantity(wanted - supplied)));
            }
        }

        return new PickingWaveSupply(units, lines, shortages);
    }

    private static decimal Weight(StockItem item) => item.WeightKg is > 0m ? item.WeightKg.Value : item.NetWeightKg ?? 0m;

    private decimal Take(SalesOrderItem item, decimal wanted)
    {
        var own = Math.Min(item.QuantityReserved, wanted);
        if (!_byProduct.TryGetValue(item.ProductId!.Value, out var stockItem))
        {
            return own;
        }

        var free = Math.Max(0m, _free.GetValueOrDefault(stockItem.Id));
        var drawn = Math.Min(wanted - own, free);
        _free[stockItem.Id] = _free.GetValueOrDefault(stockItem.Id) - drawn;
        return own + drawn;
    }
}
