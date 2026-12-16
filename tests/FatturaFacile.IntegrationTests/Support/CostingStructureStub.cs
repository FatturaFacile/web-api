// <copyright file="CostingStructureStub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Structure;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>An in-memory production structure: a finished good made of bought steel, with a main product and a co-product.</summary>
public sealed class CostingStructureStub : IProductionStructureSource
{
    /// <summary>Gets the finished good.</summary>
    public CostingItem Finished { get; } = new(Guid.NewGuid(), "FG-1", "Finished good", IsPurchased: false, 0m, 0m);

    /// <summary>Gets the bought component.</summary>
    public CostingItem Steel { get; } = new(Guid.NewGuid(), "RM-1", "Steel", IsPurchased: true, 10m, 0m);

    /// <summary>Gets the co-product.</summary>
    public CostingItem Offcut { get; } = new(Guid.NewGuid(), "CP-1", "Offcut", IsPurchased: false, 0m, 0m);

    /// <summary>Gets the bill of materials of the finished good.</summary>
    public Guid BomId { get; } = Guid.NewGuid();

    /// <summary>Gets the published costs.</summary>
    public IList<PublishedStandardCost> Published { get; } = [];

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingItem>> ListActiveItemsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CostingItem>>([.. All().Where(i => ids.Count == 0 || ids.Contains(i.Id))]);

    /// <inheritdoc/>
    public Task<CostingItem?> FindItemAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(All().FirstOrDefault(i => i.Id == id));

    /// <inheritdoc/>
    public Task<CostingBom?> FindEffectiveBomAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken) =>
        Task.FromResult(itemId == Finished.Id ? new CostingBom(BomId, 1m, [new CostingBomComponent(Steel.Id, 2m, 5m)], []) : null);

    /// <inheritdoc/>
    public Task<CostingRouting?> FindEffectiveRoutingAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken) =>
        Task.FromResult<CostingRouting?>(new CostingRouting(Guid.NewGuid(), [new CostingOperation(Guid.NewGuid(), "OP10", "Cut", null, IsSubcontracted: false, 0m, 0m, 30m, 0m, 60m, 0m, 0m, 0m)]));

    /// <inheritdoc/>
    public Task<bool> BomExistsAsync(Guid bomId, CancellationToken cancellationToken) => Task.FromResult(bomId == BomId);

    /// <inheritdoc/>
    public Task PublishStandardCostsAsync(IReadOnlyList<PublishedStandardCost> costs, CancellationToken cancellationToken)
    {
        foreach (var cost in costs)
        {
            Published.Add(cost);
        }

        return Task.CompletedTask;
    }

    private CostingItem[] All() => [Finished, Steel, Offcut];
}
