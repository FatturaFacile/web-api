// <copyright file="VlmSecretVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// Issues the callback secrets of the lifts and protects them, and the gateway tokens, for storage: neither is kept in clear. The
/// callback secret is shown once, when it is created or rotated.
/// </summary>
/// <param name="protector">The secret protector.</param>
public sealed class VlmSecretVault(ISecretProtector protector)
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int SecretLength = 48;

    /// <summary>Issues a new callback secret.</summary>
    /// <returns>A random secret of 48 letters and digits.</returns>
    public static string NewSecret() => RandomNumberGenerator.GetString(Alphabet, SecretLength);

    /// <summary>Protects a secret or token for storage.</summary>
    /// <param name="plainText">The secret.</param>
    /// <returns>The protected value.</returns>
    public string Seal(string plainText) => protector.Protect(plainText);

    /// <summary>Reads a stored secret or token.</summary>
    /// <param name="stored">The protected value, if any.</param>
    /// <returns>The secret, or null when none is stored.</returns>
    public string? Open(string? stored) => string.IsNullOrEmpty(stored) ? null : protector.Unprotect(stored);
}
