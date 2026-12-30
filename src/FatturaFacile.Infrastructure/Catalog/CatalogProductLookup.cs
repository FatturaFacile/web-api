// <copyright file="CatalogProductLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Infrastructure.Catalog;

/// <summary>
/// Looks a product up in the catalogue: the products of the active tenant and those of the global catalogue exist, the
/// deleted ones and those of other tenants do not.
/// </summary>
/// <param name="products">The product repository.</param>
public sealed class CatalogProductLookup(IRepository<CatalogProduct> products) : IProductLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken) =>
        products.AnyAsync(p => p.Id == productId, cancellationToken);
}
