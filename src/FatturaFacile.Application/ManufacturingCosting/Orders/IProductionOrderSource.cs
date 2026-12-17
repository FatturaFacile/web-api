// <copyright file="IProductionOrderSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Port to the production orders of the manufacturing module.</summary>
public interface IProductionOrderSource
{
    /// <summary>Finds an order with its lines and operations.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order, or null.</returns>
    public Task<CostingOrder?> FindOrderAsync(Guid orderId, CancellationToken cancellationToken);

    /// <summary>Lists the given orders.</summary>
    /// <param name="orderIds">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The existing ones.</returns>
    public Task<IReadOnlyList<CostingOrder>> ListOrdersAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken cancellationToken);

    /// <summary>Lists the given work centers.</summary>
    /// <param name="workCenterIds">The work centers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The existing ones.</returns>
    public Task<IReadOnlyList<CostingWorkCenter>> ListWorkCentersAsync(IReadOnlyCollection<Guid> workCenterIds, CancellationToken cancellationToken);

    /// <summary>Applies a manual posting to the order, the general ledger and the stock.</summary>
    /// <param name="posting">The posting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, when one was posted.</returns>
    public Task<Guid?> PostWipAsync(ProductionWipPosting posting, CancellationToken cancellationToken);

    /// <summary>Settles and closes a completed order.</summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was posted.</returns>
    public Task<ProductionSettlementResult> SettleAsync(ProductionSettlement settlement, CancellationToken cancellationToken);
}
