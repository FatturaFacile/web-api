// <copyright file="SignatureCredentialVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Protects the credentials of a signature provider at rest (Laravel "encrypted:array" cast): the credentials are one JSON object that
/// the platform secret protector encrypts. A secret is never returned and never written to the audit trail or to the logs.
/// </summary>
/// <param name="protector">The secret protector.</param>
public sealed class SignatureCredentialVault(ISecretProtector protector)
{
    /// <summary>The name, among the credentials, of the password of the PKCS#12 certificate.</summary>
    public const string CertificatePasswordField = "certificate_password";

    /// <summary>Lists the credentials that have a value, by name; the password of the certificate is not a credential of the provider.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The names, in alphabetical order.</returns>
    public static IReadOnlyList<string> ConfiguredNames(IReadOnlyDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        var names = credentials.Where(pair => !string.IsNullOrEmpty(pair.Value) && !string.Equals(pair.Key, CertificatePasswordField, StringComparison.Ordinal)).Select(pair => pair.Key);
        return [.. names.Order(StringComparer.Ordinal)];
    }

    /// <summary>Opens stored credentials.</summary>
    /// <param name="stored">The protected text, or <see langword="null"/>.</param>
    /// <returns>The credentials; empty when there are none or they cannot be read.</returns>
    public IReadOnlyDictionary<string, string> Open(string? stored)
    {
        Dictionary<string, string> opened = [with(StringComparer.Ordinal)];
        if (string.IsNullOrWhiteSpace(stored))
        {
            return opened;
        }

        try
        {
            var values = JsonSerializer.Deserialize<Dictionary<string, string>>(protector.Unprotect(stored));
            if (values is not null)
            {
                foreach (var (name, value) in values)
                {
                    opened[name] = value;
                }
            }
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException)
        {
            opened.Clear();
        }

        return opened;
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
