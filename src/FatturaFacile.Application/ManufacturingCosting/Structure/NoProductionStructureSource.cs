// <copyright file="NoProductionStructureSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>The default <see cref="IProductionStructureSource"/>: there is no manufacturing module yet, so there is no structure.</summary>
public sealed class NoProductionStructureSource : IProductionStructureSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingItem>> ListActiveItemsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CostingItem>>([]);

    /// <inheritdoc/>
    public Task<CostingItem?> FindItemAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<CostingItem?>(null);

    /// <inheritdoc/>
    public Task<CostingBom?> FindEffectiveBomAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken) => Task.FromResult<CostingBom?>(null);

    /// <inheritdoc/>
    public Task<CostingRouting?> FindEffectiveRoutingAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken) => Task.FromResult<CostingRouting?>(null);

    /// <inheritdoc/>
    public Task<bool> BomExistsAsync(Guid bomId, CancellationToken cancellationToken) => Task.FromResult(false);

    /// <inheritdoc/>
    public Task PublishStandardCostsAsync(IReadOnlyList<PublishedStandardCost> costs, CancellationToken cancellationToken) => Task.CompletedTask;
}
