// <copyright file="SdiWebhookVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Webhooks;

/// <summary>
/// Tells whether a webhook call really comes from the provider of a tenant. Openapi sends the tenant secret in the query,
/// A-Cube as a bearer token, Invoicetronic signs "timestamp.body" with it. Aruba keeps its own secret in a module that is
/// not ported, so its calls are refused.
/// </summary>
public static class SdiWebhookVerifier
{
    /// <summary>The seconds an Invoicetronic signature stays valid.</summary>
    public const int ToleranceSeconds = 300;

    /// <summary>
    /// Verifies a call.
    /// </summary>
    /// <param name="channel">The channel of the tenant.</param>
    /// <param name="secret">The tenant webhook secret, empty when none is stored.</param>
    /// <param name="call">The call.</param>
    /// <param name="utcNow">The current time.</param>
    /// <returns><see langword="true"/> when the call is genuine.</returns>
    public static bool IsGenuine(string channel, string secret, SdiWebhookCall call, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(call);
        return secret.Length > 0 && channel switch
        {
            SdiChannels.Openapi => Same(secret, call.Token),
            SdiChannels.Acube => Same(secret, call.BearerToken),
            SdiChannels.Invoicetronic => Signed(secret, call, utcNow),
            _ => false,
        };
    }

    private static bool Same(string expected, string? given) =>
        given is not null && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(given));

    private static bool Signed(string secret, SdiWebhookCall call, DateTime utcNow)
    {
        var parts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in (call.Signature ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var separator = pair.IndexOf('=', StringComparison.Ordinal);
            if (separator > 0)
            {
                parts[pair[..separator]] = pair[(separator + 1)..];
            }
        }

        if (!parts.TryGetValue("v1", out var given)
            || !parts.TryGetValue("t", out var timestamp)
            || !long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
        {
            return false;
        }

        var now = new DateTimeOffset(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc)).ToUnixTimeSeconds();
        if (Math.Abs(now - seconds) > ToleranceSeconds)
        {
            return false;
        }

        byte[] signed = [.. Encoding.UTF8.GetBytes(timestamp + "."), .. call.Body.Span];
        var hash = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed));
        return Same(hash, given);
    }
}
