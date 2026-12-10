// <copyright file="EcommerceStockPusher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Aligns the available stock of every mapped product of a channel with the shop. It always sends the current
/// absolute quantity, so repeating it is harmless, and a shop that refuses an update is logged without failing the
/// others.
/// </summary>
/// <param name="drivers">The drivers.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="catalog">The products of the ERP.</param>
/// <param name="mappings">The mappings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed class EcommerceStockPusher(
    IEcommerceDriverFactory drivers,
    EcommerceChannelSecrets secrets,
    IEcommerceCatalog catalog,
    IRepository<EcommerceMapping> mappings,
    IUnitOfWork unitOfWork,
    ILogger<EcommerceStockPusher> logger)
{
    /// <summary>Pushes the stock of the mapped products to the shop.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of records the shop accepted.</returns>
    public Task<int> PushAsync(EcommerceChannel channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return PushCoreAsync(channel, cancellationToken);
    }

    private static Dictionary<string, string?> ExtraOf(EcommerceMapping mapping)
    {
        Dictionary<string, string?> extra = [with(StringComparer.Ordinal)];
        if (mapping.ExtraDataJson is { } json && JsonNode.Parse(json) is JsonObject node)
        {
            foreach (var (key, value) in node)
            {
                extra[key] = value is JsonValue scalar ? scalar.ToString() : null;
            }
        }

        return extra;
    }

    private async Task<int> PushCoreAsync(EcommerceChannel channel, CancellationToken cancellationToken)
    {
        var driver = drivers.Create(secrets.ContextOf(channel));
        var targets = await mappings.ListAsync(
            m => m.ChannelId == channel.Id && (m.EntityType == EcommerceEntityTypes.Product || m.EntityType == EcommerceEntityTypes.ProductVariant),
            cancellationToken).ConfigureAwait(false);
        var accepted = 0;
        foreach (var mapping in targets)
        {
            if (await catalog.StockOfAsync(mapping.LocalId, cancellationToken).ConfigureAwait(false) is not { } quantity)
            {
                continue;
            }

            try
            {
                var extra = ExtraOf(mapping);
                var outcome = await driver.PushStockAsync(new StockTarget(mapping.EntityType, mapping.RemoteId, extra), quantity, cancellationToken).ConfigureAwait(false);
                if (!outcome.Accepted)
                {
                    continue;
                }

                accepted++;
                if (outcome.LearnedExtra.Count > 0)
                {
                    var document = (mapping.ExtraDataJson is { } json ? JsonNode.Parse(json) as JsonObject : null) ?? [];
                    foreach (var (key, value) in outcome.LearnedExtra)
                    {
                        document[key] = value;
                    }

                    mapping.ExtraDataJson = document.ToJsonString();
                    mappings.Update(mapping);
                }
            }
            catch (EcommerceException exception)
            {
                logger.LogWarning(exception, "E-commerce stock push of product {Product} to channel {Channel} failed.", mapping.LocalId, channel.Id);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return accepted;
    }
}
