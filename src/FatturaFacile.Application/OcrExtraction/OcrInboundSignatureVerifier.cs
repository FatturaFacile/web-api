// <copyright file="OcrInboundSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Checks that a call to the inbound e-mail webhook comes from the mail gateway: the HMAC-SHA256 of the body, with the timestamp when the gateway sends one.</summary>
/// <param name="options">The settings of the extraction.</param>
/// <param name="clock">The clock.</param>
public sealed class OcrInboundSignatureVerifier(IOptions<OcrExtractionOptions> options, IDateTimeProvider clock)
{
    private const string Prefix = "sha256=";

    /// <summary>Determines whether a call is genuine. A blank secret refuses every call; the comparison takes the same time whatever the signature.</summary>
    /// <param name="body">The raw body.</param>
    /// <param name="signature">The signature header, in hexadecimal and optionally prefixed with "sha256=".</param>
    /// <param name="timestamp">The timestamp header in Unix seconds, when the gateway sends one; it is part of the signed text.</param>
    /// <returns>True when the call is authenticated.</returns>
    public bool IsGenuine(ReadOnlySpan<byte> body, string? signature, string? timestamp)
    {
        var secret = options.Value.InboundWebhookSecret;
        var given = signature?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(secret) || given.Length == 0)
        {
            return false;
        }

        if (given.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            given = given[Prefix.Length..];
        }

        byte[] signed;
        if (string.IsNullOrWhiteSpace(timestamp))
        {
            signed = body.ToArray();
        }
        else
        {
            var current = new DateTimeOffset(DateTime.SpecifyKind(clock.UtcNow, DateTimeKind.Utc)).ToUnixTimeSeconds();
            if (!long.TryParse(timestamp.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
                || Math.Abs(current - seconds) > options.Value.InboundToleranceSeconds)
            {
                return false;
            }

            signed = [.. Encoding.UTF8.GetBytes(timestamp.Trim() + "."), .. body];
        }

        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed));
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(given.ToLowerInvariant()));
    }
}
