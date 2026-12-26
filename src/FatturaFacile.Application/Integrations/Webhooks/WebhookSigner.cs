// <copyright file="WebhookSigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// Signs payloads with HMAC-SHA256: "t=timestamp,v1=hex" over "timestamp.body", and the plain "sha256=hex" over the body.
/// While a rotated secret overlaps there is one signature per valid secret.
/// </summary>
public static class WebhookSigner
{
    /// <summary>The header of the timestamped signature.</summary>
    public const string SignatureHeader = "X-FF-Webhook-Signature";

    /// <summary>The header of the plain body signature.</summary>
    public const string PlainSignatureHeader = "X-Webhook-Signature";

    /// <summary>Builds the timestamped signature header.</summary>
    /// <param name="timestamp">The unix time of the attempt.</param>
    /// <param name="body">The exact body.</param>
    /// <param name="secrets">The valid secrets.</param>
    /// <returns>The header value.</returns>
    public static string Header(long timestamp, string body, IEnumerable<string> secrets)
    {
        var signed = string.Create(CultureInfo.InvariantCulture, $"{timestamp}.{body}");
        return string.Create(CultureInfo.InvariantCulture, $"t={timestamp},") + string.Join(',', secrets.Select(s => "v1=" + Hmac(signed, s)));
    }

    /// <summary>Builds the plain signature header.</summary>
    /// <param name="body">The exact body.</param>
    /// <param name="secrets">The valid secrets.</param>
    /// <returns>The header value.</returns>
    public static string PlainHeader(string body, IEnumerable<string> secrets) =>
        string.Join(',', secrets.Select(s => "sha256=" + Hmac(body, s)));

    private static string Hmac(string text, string secret) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(text)));
}
