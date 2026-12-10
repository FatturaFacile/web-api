// <copyright file="AbcHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// The history of the ABC classification: the stored runs with their items and the manual class decisions. The caller saves the
/// changes.
/// </summary>
/// <param name="runs">The stored runs.</param>
/// <param name="runItems">The stored run items.</param>
/// <param name="overrides">The manual class decisions.</param>
public sealed class AbcHistory(IRepository<InventoryAbcRun> runs, IRepository<InventoryAbcRunItem> runItems, IRepository<InventoryAbcOverride> overrides)
{
    /// <summary>
    /// Stores a run with its ranked items.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="items">The ranked items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run is stored.</returns>
    public Task AddRunAsync(InventoryAbcRun run, IReadOnlyList<InventoryAbcRunItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(items);
        return AddRunCoreAsync(run, items, cancellationToken);
    }

    /// <summary>
    /// Stores a manual class decision.
    /// </summary>
    /// <param name="decision">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the decision is stored.</returns>
    public Task AddOverrideAsync(InventoryAbcOverride decision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(decision);
        return overrides.AddAsync(decision, cancellationToken);
    }

    private async Task AddRunCoreAsync(InventoryAbcRun run, IReadOnlyList<InventoryAbcRunItem> items, CancellationToken cancellationToken)
    {
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        foreach (var item in items)
        {
            await runItems.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }
    }
}
