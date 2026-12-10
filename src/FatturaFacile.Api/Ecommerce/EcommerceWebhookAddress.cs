// <copyright file="EcommerceWebhookAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Channels;

namespace FatturaFacile.Api.Ecommerce;

/// <summary>
/// Completes a channel view with the absolute address of its webhook.
/// </summary>
public static class EcommerceWebhookAddress
{
    /// <summary>
    /// Adds the address under which the request reached the API.
    /// </summary>
    /// <param name="channel">The channel view.</param>
    /// <param name="request">The request.</param>
    /// <returns>The view with its webhook address.</returns>
    public static EcommerceChannelDto WithWebhookUrl(this EcommerceChannelDto channel, HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(request);
        return channel with { WebhookUrl = $"{request.Scheme}://{request.Host}{request.PathBase}{channel.WebhookPath}" };
    }
}
