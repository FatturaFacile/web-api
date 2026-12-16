// <copyright file="VlmSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The signature of the callbacks a lift gateway sends back: "X-VLM-Signature: sha256=&lt;hex HMAC-SHA256 of the raw body&gt;" with
/// the callback secret of the device as the key (Laravel "VlmSignature").
/// </summary>
public static class VlmSignature
{
    /// <summary>The name of the header that carries the signature.</summary>
    public const string Header = "X-VLM-Signature";

    /// <summary>Signs a body.</summary>
    /// <param name="body">The raw body.</param>
    /// <param name="secret">The callback secret.</param>
    /// <returns>The header value.</returns>
    public static string Sign(string body, string secret)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(secret);
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body));
        return "sha256=" + Convert.ToHexStringLower(hash);
    }

    /// <summary>Checks the signature of a body, in constant time.</summary>
    /// <param name="body">The raw body.</param>
    /// <param name="signature">The header value, if any.</param>
    /// <param name="secret">The callback secret, if the device has one.</param>
    /// <returns>True when the signature is the one of the body.</returns>
    public static bool Verify(string body, string? signature, string? secret)
    {
        return !string.IsNullOrEmpty(secret)
            && !string.IsNullOrEmpty(signature)
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Sign(body, secret)), Encoding.UTF8.GetBytes(signature));
    }
}
