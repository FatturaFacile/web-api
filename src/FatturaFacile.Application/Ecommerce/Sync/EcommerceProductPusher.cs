// <copyright file="EcommerceProductPusher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Publishes the catalogue on a channel: simple products and variable products with their variants. The products that
/// are already mapped on the channel are skipped. The ids of the shop are stored in "ecommerce_mappings".
/// </summary>
/// <param name="drivers">The drivers.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="catalog">The products of the ERP.</param>
/// <param name="mappings">The mappings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EcommerceProductPusher(
    IEcommerceDriverFactory drivers,
    EcommerceChannelSecrets secrets,
    IEcommerceCatalog catalog,
    IRepository<EcommerceMapping> mappings,
    IUnitOfWork unitOfWork)
{
    /// <summary>Publishes the products that are not yet on the channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was published.</returns>
    /// <exception cref="EcommerceException">The shop refuses a product.</exception>
    public Task<ProductPushSummary> PushAsync(EcommerceChannel channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return PushCoreAsync(channel, cancellationToken);
    }

    private static string Json(IReadOnlyDictionary<string, string?> values) => JsonSerializer.Serialize(values);

    private async Task<ProductPushSummary> PushCoreAsync(EcommerceChannel channel, CancellationToken cancellationToken)
    {
        var mapped = (await mappings.ListAsync(m => m.ChannelId == channel.Id && m.EntityType == EcommerceEntityTypes.Product, cancellationToken).ConfigureAwait(false))
            .Select(m => m.LocalId)
            .ToHashSet();
        var roots = await catalog.ListPublishableAsync(cancellationToken).ConfigureAwait(false);
        var pending = roots.Where(p => !mapped.Contains(p.LocalId)).ToList();
        var skipped = roots.Count - pending.Count;
        if (pending.Count == 0)
        {
            return new ProductPushSummary(0, 0, skipped);
        }

        var results = await drivers.Create(secrets.ContextOf(channel)).PushProductsAsync(pending, cancellationToken).ConfigureAwait(false);
        var byId = pending.ToDictionary(p => p.LocalId);
        var created = 0;
        var variants = 0;
        foreach (var result in results.Where(r => byId.ContainsKey(r.LocalId)))
        {
            var product = byId[result.LocalId];
            await MapAsync(channel, EcommerceEntityTypes.Product, product.LocalId, product.Sku, result.RemoteId, Json(result.Extra), cancellationToken).ConfigureAwait(false);
            created++;
            foreach (var variantResult in result.Variants)
            {
                var variant = product.Variants.FirstOrDefault(v => v.LocalId == variantResult.LocalId);
                if (variant is null)
                {
                    continue;
                }

                var extra = new Dictionary<string, object?>(variantResult.Extra.ToDictionary(e => e.Key, e => (object?)e.Value, StringComparer.Ordinal), StringComparer.Ordinal)
                {
                    ["attributes"] = variant.Attributes,
                };
                await MapAsync(channel, EcommerceEntityTypes.ProductVariant, variant.LocalId, variant.Sku, variantResult.RemoteId, JsonSerializer.Serialize(extra), cancellationToken).ConfigureAwait(false);
                variants++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ProductPushSummary(created, variants, skipped);
    }

    private async Task MapAsync(EcommerceChannel channel, string entityType, Guid localId, string sku, string remoteId, string extraJson, CancellationToken cancellationToken)
    {
        var mapping = (await mappings.ListAsync(
            m => m.ChannelId == channel.Id && m.EntityType == entityType && m.RemoteId == remoteId,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (mapping is null)
        {
            mapping = new EcommerceMapping(channel.Id, entityType, localId, remoteId) { RemoteSku = sku, ExtraDataJson = extraJson };
            await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
            return;
        }

        mapping.LocalId = localId;
        mapping.RemoteSku = sku;
        mapping.ExtraDataJson = extraJson;
        mappings.Update(mapping);
    }
}
