// <copyright file="DangerousProducts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Resolves products and the view of their profiles.</summary>
/// <param name="products">The products.</param>
/// <param name="catalog">The UN catalogue.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DangerousProducts(IRepository<CatalogProduct> products, IRepository<AdrUnCatalogEntry> catalog, IMapper mapper)
{
    /// <summary>Finds a product.</summary>
    /// <param name="id">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalogue product.</returns>
    /// <exception cref="EntityNotFoundException">The product does not exist.</exception>
    public async Task<CatalogProduct> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await products.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_product_not_found");

    /// <summary>Views a profile with its catalogue entry.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ProductDangerousProfileDto> ViewAsync(ProductDangerousProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return ViewCoreAsync(profile, cancellationToken);
    }

    private async Task<ProductDangerousProfileDto> ViewCoreAsync(ProductDangerousProfile profile, CancellationToken cancellationToken)
    {
        var entry = profile.AdrUnCatalogId is { } id ? await catalog.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return mapper.Map<ProductDangerousProfileDto>(profile) with { CatalogEntry = entry is null ? null : mapper.Map<AdrUnCatalogEntryDto>(entry) };
    }
}
