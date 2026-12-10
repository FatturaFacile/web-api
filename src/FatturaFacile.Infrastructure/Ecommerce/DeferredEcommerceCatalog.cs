// <copyright file="DeferredEcommerceCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Placeholder catalog used until the products and inventory module is migrated: no product is publishable and no
/// SKU resolves, so imported order lines are described by name only.
/// </summary>
public sealed class DeferredEcommerceCatalog : IEcommerceCatalog
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PushProduct>> ListPublishableAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PushProduct>>([]);

    /// <inheritdoc/>
    public Task<Guid?> FindBySkuAsync(string sku, CancellationToken cancellationToken) => Task.FromResult<Guid?>(null);

    /// <inheritdoc/>
    public Task<decimal?> StockOfAsync(Guid productId, CancellationToken cancellationToken) => Task.FromResult<decimal?>(null);
}
