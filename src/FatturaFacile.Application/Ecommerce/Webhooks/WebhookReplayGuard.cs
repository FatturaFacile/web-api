// <copyright file="WebhookReplayGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Common;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Ecommerce.Webhooks;

/// <summary>
/// Replay protection for signed webhooks. The platforms sign the body only, so a captured delivery could be sent
/// again as is. A delivery is therefore accepted once per channel: the hash of its signed body (and the delivery id
/// when the platform sends one) is claimed for a configurable time, and a delivery whose platform timestamp is older
/// than the tolerance is refused. A claim is released when processing fails, so the platform can retry.
/// </summary>
/// <param name="store">The store of the claims.</param>
/// <param name="options">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class WebhookReplayGuard(IWebhookClaimStore store, IOptions<EcommerceOptions> options, IDateTimeProvider clock)
{
    private const int MinimumSeconds = 60;

    /// <summary>Claims a delivery before it is processed.</summary>
    /// <param name="channelId">The channel.</param>
    /// <param name="driver">The driver of the channel.</param>
    /// <param name="call">The delivery.</param>
    /// <returns>The claim.</returns>
    public WebhookClaim Claim(Guid channelId, IEcommerceDriver driver, EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(call);
        var tolerance = Math.Max(MinimumSeconds, options.Value.WebhookToleranceSeconds);
        if (driver.WebhookTriggeredAt(call) is { } triggeredAt && Math.Abs((clock.UtcNow - triggeredAt).TotalSeconds) > tolerance)
        {
            return new WebhookClaim(WebhookClaimStatuses.Expired, []);
        }

        var prefix = "ecommerce-webhook:" + channelId.ToString("D") + ":";
        var keys = new List<string> { prefix + "body:" + Hash(call.Body.Span) };
        if (driver.WebhookDeliveryId(call) is { } deliveryId)
        {
            keys.Add(prefix + "delivery:" + Hash(Encoding.UTF8.GetBytes(deliveryId)));
        }

        var timeToLive = TimeSpan.FromSeconds(Math.Max(MinimumSeconds, options.Value.WebhookDedupeTtlSeconds));
        var claimed = new List<string>(keys.Count);
        foreach (var key in keys)
        {
            if (!store.TryClaim(key, timeToLive))
            {
                Release(claimed);
                return new WebhookClaim(WebhookClaimStatuses.Replayed, []);
            }

            claimed.Add(key);
        }

        return new WebhookClaim(WebhookClaimStatuses.Accepted, claimed);
    }

    /// <summary>Forgets a claim, after a delivery that could not be processed.</summary>
    /// <param name="keys">The claimed keys.</param>
    public void Release(IEnumerable<string> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        foreach (var key in keys)
        {
            store.Release(key);
        }
    }

    private static string Hash(ReadOnlySpan<byte> value) => Convert.ToHexStringLower(SHA256.HashData(value));
}
