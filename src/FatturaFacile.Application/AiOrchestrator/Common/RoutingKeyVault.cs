// <copyright file="RoutingKeyVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// Protects the API keys of the routing policies at rest (Laravel "encrypted" cast). The key is never returned: the console only
/// learns that a key exists and its last four characters.
/// </summary>
/// <param name="protector">The secret protector.</param>
public sealed class RoutingKeyVault(ISecretProtector protector)
{
    /// <summary>Protects a key for storage.</summary>
    /// <param name="apiKey">The key.</param>
    /// <returns>The protected value.</returns>
    public string Protect(string apiKey) => protector.Protect(apiKey);

    /// <summary>Opens a stored key.</summary>
    /// <param name="stored">The protected value, or <see langword="null"/>.</param>
    /// <returns>The key, or <see langword="null"/> when there is none or it cannot be read.</returns>
    public string? Open(string? stored)
    {
        if (string.IsNullOrEmpty(stored))
        {
            return null;
        }

        try
        {
            return protector.Unprotect(stored);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    /// <summary>Gets the last four characters of a stored key, to tell two keys apart.</summary>
    /// <param name="stored">The protected value, or <see langword="null"/>.</param>
    /// <returns>The last four characters, or <see langword="null"/> without a key.</returns>
    public string? LastFour(string? stored)
    {
        var key = Open(stored);
        return string.IsNullOrEmpty(key) ? null : key[^Math.Min(4, key.Length)..];
    }
}
