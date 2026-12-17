// <copyright file="IPlmOpenProductionOrders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>The port to the open production orders, empty until the manufacturing orders implement it.</summary>
public interface IPlmOpenProductionOrders
{
    /// <summary>Lists the planned, released and started orders that make or consume the items.</summary>
    /// <param name="itemIds">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders.</returns>
    public Task<IReadOnlyList<OpenProductionOrderDto>> ListAsync(IReadOnlyCollection<Guid> itemIds, CancellationToken cancellationToken);
}
