// <copyright file="OmniWebhookSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>
/// Checks the proof each provider sends: Meta signs the body (X-Hub-Signature-256), Telegram repeats the secret token, Twilio signs address and
/// parameters, the other SMS gateways sign the body (X-Signature, optionally over "timestamp.body") or send the secret as X-Webhook-Token.
/// </summary>
public static class OmniWebhookSignature
{
    private static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(5);

    /// <summary>Verifies a callback.</summary>
    /// <param name="channelType">The channel type of the account.</param>
    /// <param name="secret">The webhook secret; for Twilio the authentication token.</param>
    /// <param name="call">The callback.</param>
    /// <param name="now">The current time.</param>
    /// <returns>Whether the proof is valid. Without a secret nothing is.</returns>
    public static bool IsValid(string channelType, string? secret, OmniWebhookCall call, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(channelType);
        ArgumentNullException.ThrowIfNull(call);
        return !string.IsNullOrEmpty(secret) && channelType switch
        {
            OmniChannelTypes.WhatsApp => Same(Header(call, "X-Hub-Signature-256"), "sha256=" + Hmac(secret, call.Body.Span)),
            OmniChannelTypes.Telegram => Same(Header(call, "X-Telegram-Bot-Api-Secret-Token"), secret),
            OmniChannelTypes.SmsTwilio => Same(Header(call, "X-Twilio-Signature"), Twilio(secret, call)),
            _ => Generic(secret, call, now),
        };
    }

    /// <summary>Compares two secrets in constant time.</summary>
    /// <param name="presented">The received value.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>True when both are present and equal.</returns>
    public static bool Same(string? presented, string? expected) =>
        !string.IsNullOrEmpty(presented) && !string.IsNullOrEmpty(expected)
        && CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(presented)), SHA256.HashData(Encoding.UTF8.GetBytes(expected)));

    private static string? Header(OmniWebhookCall call, string name) => call.Headers.TryGetValue(name, out var value) ? value : null;

    private static string Hmac(string secret, ReadOnlySpan<byte> data) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), data));

    [SuppressMessage("Security", "CA5350:Do Not Use Weak Cryptographic Algorithms", Justification = "Twilio signs its callbacks with HMAC-SHA1.")]
    [SuppressMessage("Security Hotspot", "S4790:Using weak hashing algorithms is security-sensitive", Justification = "Twilio signs its callbacks with HMAC-SHA1.")]
    private static string Twilio(string token, OmniWebhookCall call)
    {
        var data = new StringBuilder(call.RequestUrl);
        foreach (var (name, value) in OmniForm.Parse(Encoding.UTF8.GetString(call.Body.Span)).OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            _ = data.Append(name).Append(value);
        }

        return Convert.ToBase64String(HMACSHA1.HashData(Encoding.UTF8.GetBytes(token), Encoding.UTF8.GetBytes(data.ToString())));
    }

    private static byte[] Stamped(string timestamp, ReadOnlySpan<byte> body) => [.. Encoding.UTF8.GetBytes(timestamp + "."), .. body];

    private static bool Generic(string secret, OmniWebhookCall call, DateTime now)
    {
        if (Same(Header(call, "X-Webhook-Token"), secret))
        {
            return true;
        }

        var signature = Header(call, "X-Signature");
        var timestamp = Header(call, "X-Timestamp");
        if (string.IsNullOrEmpty(signature) || (!string.IsNullOrEmpty(timestamp) && !IsRecent(timestamp, now)))
        {
            return false;
        }

        var signed = string.IsNullOrEmpty(timestamp) ? call.Body.ToArray() : Stamped(timestamp, call.Body.Span);
        return Same(signature.ToUpperInvariant(), Hmac(secret, signed).ToUpperInvariant());
    }

    private static bool IsRecent(string timestamp, DateTime now) =>
        long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
        && Math.Abs(new DateTimeOffset(DateTime.SpecifyKind(now, DateTimeKind.Utc)).ToUnixTimeSeconds() - seconds) <= (long)Tolerance.TotalSeconds;
}
