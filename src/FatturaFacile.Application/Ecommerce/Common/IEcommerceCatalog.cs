// <copyright file="IEcommerceCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The products and the stock of the ERP as the shops need them. The products and the stock ledger are ported by the
/// inventory slices; until then the default implementation knows no product.
/// </summary>
public interface IEcommerceCatalog
{
    /// <summary>Lists the active products (with their active variants) to publish, by SKU.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The products.</returns>
    public Task<IReadOnlyList<PushProduct>> ListPublishableAsync(CancellationToken cancellationToken);

    /// <summary>Finds a product or variant by its exact SKU.</summary>
    /// <param name="sku">The SKU.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The product, or null.</returns>
    public Task<Guid?> FindBySkuAsync(string sku, CancellationToken cancellationToken);

    /// <summary>Gets the quantity in stock of a product or variant that is tracked in the inventory.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity, or null when the product does not exist or is not tracked.</returns>
    public Task<decimal?> StockOfAsync(Guid productId, CancellationToken cancellationToken);
}
