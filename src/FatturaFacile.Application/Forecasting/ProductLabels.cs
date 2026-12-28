// <copyright file="ProductLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Reads the codes and names of products and warehouses.</summary>
/// <param name="products">The products.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class ProductLabels(IRepository<CatalogProduct> products, IRepository<Warehouse> warehouses)
{
    /// <summary>Reads products.</summary>
    /// <param name="ids">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Code and name by product.</returns>
    public async Task<IReadOnlyDictionary<Guid, (string Sku, string Name)>> ProductsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToArray();
        var rows = await products.ListAsync(p => wanted.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(p => p.Id, p => (p.Sku, p.Name));
    }

    /// <summary>Reads the warehouse names.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by warehouse.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> WarehousesAsync(CancellationToken cancellationToken)
    {
        var rows = await warehouses.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(w => w.Id, w => w.Name);
    }
}
