// <copyright file="ICatalogItemResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Resolves the catalog item of a requisition line into its description, unit and estimated price (Laravel
/// "CatalogItemResolverInterface": supplier catalog entry first, then the product).
/// </summary>
public interface ICatalogItemResolver
{
    /// <summary>
    /// Resolves a catalog item.
    /// </summary>
    /// <param name="catalogItemId">The item identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item, or <see langword="null"/> when it does not exist.</returns>
    public Task<ResolvedCatalogItem?> ResolveAsync(Guid catalogItemId, CancellationToken cancellationToken);
}
