// <copyright file="IProductReferenceChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Tells whether a product is still referenced by other rows (stock movements, document lines, bills of materials, ...), in which
/// case it cannot be deleted for good.
/// </summary>
public interface IProductReferenceChecker
{
    /// <summary>
    /// Whether any row of the database points at the product, whatever the tenant or the deletion state of that row.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the product is referenced.</returns>
    public Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken);
}
