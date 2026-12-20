// <copyright file="ArubaCredentialVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Protects and reveals the secrets of the Aruba configuration: the credentials, the tokens and the webhook secret.</summary>
/// <param name="secrets">The protector of secrets.</param>
public sealed class ArubaCredentialVault(ISecretProtector secrets)
{
    private const int GeneratedSecretLength = 40;
    private const string SecretAlphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Computes the fingerprint that finds the configuration of a call of the webhook without revealing any secret.</summary>
    /// <param name="secret">The secret.</param>
    /// <returns>The lower case hexadecimal SHA-256 of the secret.</returns>
    public static string Hash(string secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
    }

    /// <summary>Protects a value to store it.</summary>
    /// <param name="plain">The value, or <see langword="null"/>.</param>
    /// <returns>The protected value, or <see langword="null"/> when there is nothing to protect.</returns>
    public string? Protect(string? plain) => string.IsNullOrEmpty(plain) ? null : secrets.Protect(plain);

    /// <summary>Reveals a stored value.</summary>
    /// <param name="stored">The protected value, or <see langword="null"/>.</param>
    /// <returns>The value, or <see langword="null"/> when nothing is stored.</returns>
    public string? Reveal(string? stored) => string.IsNullOrEmpty(stored) ? null : secrets.Unprotect(stored);

    /// <summary>Builds the credentials to present to Aruba.</summary>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The credentials, in clear text.</returns>
    public ArubaAccount AccountOf(ArubaConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new ArubaAccount(configuration.Environment, Reveal(configuration.Username), Reveal(configuration.Password), configuration.SenderCountryCode, configuration.SenderVatCode);
    }

    /// <summary>Generates a webhook secret and stores it, protected, with its fingerprint; the caller saves.</summary>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The new secret, in clear text.</returns>
    public string RotateWebhookSecret(ArubaConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var secret = RandomNumberGenerator.GetString(SecretAlphabet, GeneratedSecretLength);
        configuration.WebhookSecret = secrets.Protect(secret);
        configuration.WebhookSecretHash = Hash(secret);
        return secret;
    }
}
