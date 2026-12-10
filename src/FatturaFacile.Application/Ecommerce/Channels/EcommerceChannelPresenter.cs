// <copyright file="EcommerceChannelPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Turns a channel into its API view.
/// </summary>
/// <param name="secrets">The secrets of the channels.</param>
public sealed class EcommerceChannelPresenter(EcommerceChannelSecrets secrets)
{
    /// <summary>Presents a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="revealWebhookSecret">Whether to include the webhook secret (only when the channel is created).</param>
    /// <returns>The view.</returns>
    public EcommerceChannelDto Present(EcommerceChannel channel, bool revealWebhookSecret = false)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return new EcommerceChannelDto(
            channel.Id,
            channel.Name,
            channel.Driver,
            channel.ApiUrl,
            channel.IsActive,
            channel.SyncStockEnabled,
            channel.SyncOrdersEnabled,
            channel.LastSyncAt,
            EcommerceChannelSecrets.ReadSettings(channel),
            [.. secrets.RevealCredentials(channel).Keys],
            channel.CreatedAt)
        {
            WebhookSecret = revealWebhookSecret ? secrets.RevealSecret(channel) : null,
        };
    }
}
