// <copyright file="IProductLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Checks that a product exists for the active tenant (Laravel "Rule::exists('products', 'id')"). Products are not
/// ported yet, so the default implementation only accepts well-formed identifiers.
/// </summary>
public interface IProductLookup
{
    /// <summary>
    /// Determines whether a product exists for the active tenant.
    /// </summary>
    /// <param name="productId">The product identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the product exists.</returns>
    public Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken);
}
