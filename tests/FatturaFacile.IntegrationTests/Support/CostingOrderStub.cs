// <copyright file="CostingOrderStub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.ManufacturingCosting.Orders;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>In-memory production orders: postings and settlements change them as the manufacturing module would.</summary>
public sealed class CostingOrderStub : IProductionOrderSource
{
    private readonly ConcurrentDictionary<Guid, CostingOrder> _orders = new();

    /// <summary>Gets the only work center.</summary>
    public CostingWorkCenter Center { get; } = new(Guid.NewGuid(), "WC1", "Cutting", "DEP1", 0m, 0m);

    /// <summary>Adds or replaces an order.</summary>
    /// <param name="order">The order.</param>
    public void Put(CostingOrder order) => _orders[order.Id] = order;

    /// <summary>Changes the status of an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="status">The status.</param>
    public void SetStatus(Guid id, string status) => _orders[id] = _orders[id] with { Status = status };

    /// <inheritdoc/>
    public Task<CostingOrder?> FindOrderAsync(Guid orderId, CancellationToken cancellationToken) => Task.FromResult(_orders.GetValueOrDefault(orderId));

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingOrder>> ListOrdersAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CostingOrder>>([.. _orders.Values.Where(o => orderIds.Contains(o.Id))]);

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingWorkCenter>> ListWorkCentersAsync(IReadOnlyCollection<Guid> workCenterIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CostingWorkCenter>>(workCenterIds.Contains(Center.Id) ? [Center] : []);

    /// <inheritdoc/>
    public Task<Guid?> PostWipAsync(ProductionWipPosting posting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(posting);
        var order = _orders[posting.OrderId];
        _orders[order.Id] = posting.EntryType switch
        {
            "labor_time" => order with { ActualLaborCost = order.ActualLaborCost + posting.Amount },
            "by_product_recovery" => order with { ReceivedValue = order.ReceivedValue + posting.Amount },
            _ => order with { ActualOverheadCost = order.ActualOverheadCost + posting.Amount },
        };
        return Task.FromResult<Guid?>(Guid.NewGuid());
    }

    /// <inheritdoc/>
    public Task<ProductionSettlementResult> SettleAsync(ProductionSettlement settlement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        SetStatus(settlement.OrderId, "closed");
        var actual = string.Equals(settlement.ValuationMethod, "actual_cost", StringComparison.Ordinal);
        var capitalized = actual ? settlement.ResidualWip * 0.6m : 0m;
        return Task.FromResult(new ProductionSettlementResult(
            settlement.CoProducts.ToDictionary(c => c.ItemId, _ => (Guid?)Guid.NewGuid()),
            Guid.NewGuid(),
            capitalized,
            actual ? Guid.NewGuid() : null,
            actual ? settlement.ResidualWip - capitalized : 0m));
    }
}
