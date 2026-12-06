// <copyright file="ProductCatalogItemResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Resolves an inventory product (the fallback of <see cref="SupplierCatalogItemResolver"/>): the item must be a known
/// product; the description and the price come from the request line.
/// </summary>
/// <param name="products">The product lookup.</param>
public sealed class ProductCatalogItemResolver(IProductLookup products) : ICatalogItemResolver
{
    /// <inheritdoc/>
    public async Task<ResolvedCatalogItem?> ResolveAsync(Guid catalogItemId, CancellationToken cancellationToken) =>
        await products.ExistsAsync(catalogItemId, cancellationToken).ConfigureAwait(false)
            ? new ResolvedCatalogItem(SupplierCatalogId: null, SuggestedSupplierId: null, Description: null, UnitOfMeasure: "PCS", EstimatedUnitPrice: 0m)
            : null;
}
