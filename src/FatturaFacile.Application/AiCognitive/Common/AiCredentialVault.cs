// <copyright file="AiCredentialVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Protects the credentials of a provider at rest (Laravel "encrypted:array" cast): the API key and the options of the provider are
/// one JSON object that the platform secret protector encrypts. The key is never returned and never written to the audit trail.
/// </summary>
/// <param name="protector">The secret protector.</param>
public sealed class AiCredentialVault(ISecretProtector protector)
{
    /// <summary>The name of the API key among the credentials.</summary>
    public const string ApiKeyField = "api_key";

    /// <summary>Gets the API key among credentials.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The key, or <see langword="null"/> when there is none.</returns>
    public static string? ApiKey(IReadOnlyDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return credentials.TryGetValue(ApiKeyField, out var key) && !string.IsNullOrEmpty(key) ? key : null;
    }

    /// <summary>Gets the options of the provider among credentials: everything but the API key.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The options.</returns>
    public static IReadOnlyDictionary<string, string> Extra(IReadOnlyDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return credentials
            .Where(pair => !string.Equals(pair.Key, ApiKeyField, StringComparison.Ordinal))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
    }

    /// <summary>Opens stored credentials.</summary>
    /// <param name="stored">The protected text, or <see langword="null"/>.</param>
    /// <returns>The credentials; empty when there are none or they cannot be read.</returns>
    public IReadOnlyDictionary<string, string> Open(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }

        try
        {
            var json = protector.Unprotect(stored);
#pragma warning disable IDE0028 // A collection expression cannot carry the comparer.
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>(StringComparer.Ordinal);
#pragma warning restore IDE0028
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException)
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }
    }

    /// <summary>Protects credentials for storage.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The protected text, or <see langword="null"/> when there are no credentials.</returns>
    public string? Seal(IReadOnlyDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return credentials.Count == 0 ? null : protector.Protect(JsonSerializer.Serialize(credentials));
    }
}
