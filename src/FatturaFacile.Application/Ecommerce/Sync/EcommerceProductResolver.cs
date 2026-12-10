// <copyright file="EcommerceProductResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Finds the product (or variant) of the ERP behind an order line of a channel. Order of precedence: the mapping of
/// the remote variant (or of the remote product for simple items), an exact SKU match, the mapping of the remote
/// parent product.
/// </summary>
/// <param name="mappings">The mappings.</param>
/// <param name="catalog">The products of the ERP.</param>
public sealed class EcommerceProductResolver(IRepository<EcommerceMapping> mappings, IEcommerceCatalog catalog)
{
    /// <summary>Resolves the product of an order line.</summary>
    /// <param name="channelId">The channel.</param>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The product, or null when the line matches none.</returns>
    public Task<Guid?> ResolveAsync(Guid channelId, RemoteOrderLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return ResolveCoreAsync(channelId, line, cancellationToken);
    }

    private async Task<Guid?> ResolveCoreAsync(Guid channelId, RemoteOrderLine line, CancellationToken cancellationToken)
    {
        var variantId = line.RemoteVariantId;
        var productId = line.RemoteProductId;
        Guid? product = null;
        if (variantId is not null)
        {
            product = await MappedAsync(channelId, EcommerceEntityTypes.ProductVariant, variantId, cancellationToken).ConfigureAwait(false);
        }
        else if (productId is not null)
        {
            product = await MappedAsync(channelId, EcommerceEntityTypes.Product, productId, cancellationToken).ConfigureAwait(false);
        }

        if (product is null && line.Sku is not null)
        {
            product = await catalog.FindBySkuAsync(line.Sku, cancellationToken).ConfigureAwait(false);
        }

        if (product is null && variantId is not null && productId is not null)
        {
            product = await MappedAsync(channelId, EcommerceEntityTypes.Product, productId, cancellationToken).ConfigureAwait(false);
        }

        return product;
    }

    private async Task<Guid?> MappedAsync(Guid channelId, string entityType, string remoteId, CancellationToken cancellationToken) =>
        (await mappings.ListAsync(
            m => m.ChannelId == channelId && m.EntityType == entityType && m.RemoteId == remoteId,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.LocalId;
}
