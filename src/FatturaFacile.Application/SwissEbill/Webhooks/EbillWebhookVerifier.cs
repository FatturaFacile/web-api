// <copyright file="EbillWebhookVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// Authenticates a webhook with the mode the issuer configured (Laravel "WebhookSignatureVerifier"): HMAC-SHA256, a
/// compact HS256 JWS or the pinned client certificate. Comparisons are constant time and a missing secret rejects.
/// </summary>
public static class EbillWebhookVerifier
{
    private const string SignaturePrefix = "sha256=";
    private const int JwsParts = 3;

    /// <summary>
    /// Determines whether a call is genuine.
    /// </summary>
    /// <param name="setting">The issuer owning the address.</param>
    /// <param name="secret">The readable webhook secret.</param>
    /// <param name="call">The call.</param>
    /// <param name="now">The current UTC instant.</param>
    /// <param name="options">The options.</param>
    /// <returns><see langword="true"/> when the call is authenticated.</returns>
    public static bool IsGenuine(EbillSetting setting, string secret, EbillWebhookCall call, DateTime now, SwissEbillOptions options)
    {
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(call);
        ArgumentNullException.ThrowIfNull(options);
        return setting.WebhookAuthMode switch
        {
            EbillWebhookAuthModes.JwsHs256 => Jws(secret, call),
            EbillWebhookAuthModes.MutualTls => MutualTls(setting.WebhookMtlsFingerprint, call, options),
            _ => Hmac(secret, call, now, options),
        };
    }

    /// <summary>
    /// Determines whether a call carries the HMAC-SHA256 signature of the body (and of the timestamp, when it carries one) made with the secret.
    /// </summary>
    /// <param name="secret">The readable webhook secret; an empty secret rejects.</param>
    /// <param name="call">The call.</param>
    /// <param name="now">The current UTC instant.</param>
    /// <param name="options">The options.</param>
    /// <returns><see langword="true"/> when the signature is the right one.</returns>
    public static bool IsHmacGenuine(string secret, EbillWebhookCall call, DateTime now, SwissEbillOptions options)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(call);
        ArgumentNullException.ThrowIfNull(options);
        return Hmac(secret, call, now, options);
    }

    private static bool Hmac(string secret, EbillWebhookCall call, DateTime now, SwissEbillOptions options)
    {
        var header = call.Signature?.Trim() ?? string.Empty;
        if (secret.Length == 0 || header.Length == 0)
        {
            return false;
        }

        if (header.StartsWith(SignaturePrefix, StringComparison.Ordinal))
        {
            header = header[SignaturePrefix.Length..];
        }

        var timestamp = call.Timestamp?.Trim() ?? string.Empty;
        var signed = call.Body.ToArray();
        if (timestamp.Length > 0)
        {
            var current = new DateTimeOffset(DateTime.SpecifyKind(now, DateTimeKind.Utc)).ToUnixTimeSeconds();
            if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
                || Math.Abs(current - seconds) > options.WebhookToleranceSeconds)
            {
                return false;
            }

            signed = [.. Encoding.UTF8.GetBytes(timestamp + "."), .. signed];
        }

        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed));
        return Same(expected, string.Concat(header.Select(char.ToLowerInvariant)));
    }

    private static bool Jws(string secret, EbillWebhookCall call)
    {
        var parts = (call.Jws?.Trim() ?? string.Empty).Split('.');
        if (secret.Length == 0 || parts.Length != JwsParts || !IsHs256(parts[0]))
        {
            return false;
        }

        // "none" and asymmetric algorithms were refused above; an attached payload must be the body itself.
        var body = Base64Url.EncodeToString(call.Body.Span);
        if (parts[1].Length > 0 && !Same(parts[1], body))
        {
            return false;
        }

        var expected = Base64Url.EncodeToString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(parts[0] + "." + body)));
        return Same(expected, parts[2]);
    }

    private static bool IsHs256(string header)
    {
        try
        {
            using var document = JsonDocument.Parse(Base64Url.DecodeFromChars(header));
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("alg", out var algorithm)
                && algorithm.ValueKind == JsonValueKind.String
                && algorithm.ValueEquals("HS256");
        }
        catch (Exception exception) when (exception is FormatException or JsonException)
        {
            return false;
        }
    }

    private static bool MutualTls(string? pinnedFingerprint, EbillWebhookCall call, SwissEbillOptions options)
    {
        var pinned = Fingerprint(pinnedFingerprint);
        var given = Fingerprint(call.ClientFingerprint);
        return options.TrustMtlsProxyHeaders
            && pinned.Length > 0
            && string.Equals(call.ClientVerify, "SUCCESS", StringComparison.OrdinalIgnoreCase)
            && Same(pinned, given);
    }

    private static string Fingerprint(string? value) =>
        string.Concat((value ?? string.Empty).Where(char.IsAsciiHexDigit).Select(char.ToLowerInvariant));

    private static bool Same(string expected, string given) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(given));
}
