// <copyright file="WarehouseNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The warehouse names.</summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class WarehouseNames(IRepository<Warehouse> warehouses)
{
    /// <summary>Runs the load async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> LoadAsync(CancellationToken cancellationToken) =>
        (await warehouses.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
}
