// <copyright file="IProductionStructureSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>
/// The port to the items, bills of materials and routings of the manufacturing module, which the cost rollup reads and whose
/// standard costs a frozen version updates. Every method only sees the data of the current tenant.
/// </summary>
public interface IProductionStructureSource
{
    /// <summary>Lists the active items, all of them or the given ones.</summary>
    /// <param name="ids">The items, every active item when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    public Task<IReadOnlyList<CostingItem>> ListActiveItemsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    /// <summary>Finds an item, active or not.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item, or null.</returns>
    public Task<CostingItem?> FindItemAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Finds the bill of materials of an item effective on a date.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bill of materials, or null.</returns>
    public Task<CostingBom?> FindEffectiveBomAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken);

    /// <summary>Finds the routing of an item effective on a date.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The routing, or null.</returns>
    public Task<CostingRouting?> FindEffectiveRoutingAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken);

    /// <summary>Tells whether a bill of materials exists.</summary>
    /// <param name="bomId">The bill of materials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when it exists.</returns>
    public Task<bool> BomExistsAsync(Guid bomId, CancellationToken cancellationToken);

    /// <summary>Writes the standard costs of a frozen version on the items.</summary>
    /// <param name="costs">The costs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PublishStandardCostsAsync(IReadOnlyList<PublishedStandardCost> costs, CancellationToken cancellationToken);
}
