// <copyright file="PagoPaWebhookSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The signature of the calls of PagoPA to the public webhook: the HMAC-SHA256 of the raw body, in hexadecimal, made with the secret of the configuration.</summary>
public static class PagoPaWebhookSignature
{
    private const string Prefix = "sha256=";

    /// <summary>Computes the signature of a body.</summary>
    /// <param name="secret">The secret.</param>
    /// <param name="body">The raw body.</param>
    /// <returns>The signature, in lower case hexadecimal.</returns>
    public static string Sign(string secret, string body)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(body);
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body)));
    }

    /// <summary>Determines whether a call carries the signature of its body. A missing secret or signature rejects, and the comparison takes the same time whatever the signature.</summary>
    /// <param name="secret">The readable secret of the configuration.</param>
    /// <param name="body">The raw body.</param>
    /// <param name="given">The signature the call carries, with or without the "sha256=" prefix.</param>
    /// <returns><see langword="true"/> when the signature is the right one.</returns>
    public static bool IsGenuine(string secret, string body, string? given)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(body);
        var header = given?.Trim() ?? string.Empty;
        if (secret.Length == 0 || header.Length == 0)
        {
            return false;
        }

        if (header.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            header = header[Prefix.Length..];
        }

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Sign(secret, body)),
            Encoding.UTF8.GetBytes(header.ToLowerInvariant()));
    }
}
