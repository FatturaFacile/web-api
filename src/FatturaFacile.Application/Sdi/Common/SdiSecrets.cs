// <copyright file="SdiSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// Reads the secrets of the SDI settings.
/// </summary>
public static class SdiSecrets
{
    /// <summary>
    /// Decrypts a stored secret. A secret encrypted with a key that no longer exists is treated as not usable.
    /// </summary>
    /// <param name="protector">The protector.</param>
    /// <param name="protectedValue">The stored value.</param>
    /// <returns>The secret, empty when none is stored or it cannot be decrypted.</returns>
    public static string Reveal(ISecretProtector protector, string? protectedValue)
    {
        ArgumentNullException.ThrowIfNull(protector);
        if (string.IsNullOrEmpty(protectedValue))
        {
            return string.Empty;
        }

        try
        {
            return protector.Unprotect(protectedValue);
        }
        catch (CryptographicException)
        {
            return string.Empty;
        }
    }
}
