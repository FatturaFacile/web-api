// <copyright file="DeferredProductLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;

namespace FatturaFacile.Infrastructure.Catalog;

/// <summary>
/// Stand-in until the products are ported: every well-formed identifier is accepted.
/// </summary>
public sealed class DeferredProductLookup : IProductLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken) =>
        Task.FromResult(productId != Guid.Empty);
}
