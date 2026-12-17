// <copyright file="NoProductionOrderSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The default source until the manufacturing module exists: there are no orders, so nothing can be posted or settled.</summary>
public sealed class NoProductionOrderSource : IProductionOrderSource
{
    /// <inheritdoc/>
    public Task<CostingOrder?> FindOrderAsync(Guid orderId, CancellationToken cancellationToken) => Task.FromResult<CostingOrder?>(null);

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingOrder>> ListOrdersAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CostingOrder>>([]);

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingWorkCenter>> ListWorkCentersAsync(IReadOnlyCollection<Guid> workCenterIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CostingWorkCenter>>([]);

    /// <inheritdoc/>
    public Task<Guid?> PostWipAsync(ProductionWipPosting posting, CancellationToken cancellationToken) =>
        throw new NotSupportedException("No production orders are available.");

    /// <inheritdoc/>
    public Task<ProductionSettlementResult> SettleAsync(ProductionSettlement settlement, CancellationToken cancellationToken) =>
        throw new NotSupportedException("No production orders are available.");
}
