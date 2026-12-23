// <copyright file="IntrastatProductProfileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Finds the INTRASTAT profiles of the products of the company.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="products">The products.</param>
public sealed class IntrastatProductProfileStore(IRepository<IntrastatProductProfile> profiles, IRepository<CatalogProduct> products)
{
    /// <summary>Gets a product of the company.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The product that has the identifier.</returns>
    public Task<CatalogProduct> RequireProductAsync(Guid productId, CancellationToken cancellationToken) => RequireProductCoreAsync(productId, cancellationToken);

    /// <summary>Finds the profile of a product.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked profile, or <see langword="null"/> when the product has none.</returns>
    public Task<IntrastatProductProfile?> FindAsync(Guid productId, CancellationToken cancellationToken) => FindCoreAsync(productId, cancellationToken);

    private async Task<CatalogProduct> RequireProductCoreAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false);
        return product is { IsDeleted: false } ? product : throw IntrastatErrors.ProductNotFound();
    }

    private async Task<IntrastatProductProfile?> FindCoreAsync(Guid productId, CancellationToken cancellationToken)
    {
        var found = await profiles.ListAsync(p => p.ProductId == productId, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await profiles.GetByIdAsync(found.OrderBy(p => p.Id).First().Id, cancellationToken).ConfigureAwait(false);
    }
}
