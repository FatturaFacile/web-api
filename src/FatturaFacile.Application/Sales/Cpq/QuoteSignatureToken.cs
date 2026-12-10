// <copyright file="QuoteSignatureToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The token of a signature link: 256 random bits of which only the SHA-256 is stored.
/// </summary>
public static class QuoteSignatureToken
{
    private const int TokenBytes = 32;

    /// <summary>
    /// Creates a new token.
    /// </summary>
    /// <returns>The token in lowercase hexadecimal.</returns>
    public static string Create() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(TokenBytes));

    /// <summary>
    /// Hashes a token.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns>The SHA-256 in lowercase hexadecimal.</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
