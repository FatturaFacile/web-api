// <copyright file="RfqTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The personal portal tokens of the invitations: 32 random bytes in hexadecimal, stored only as a SHA-256 (Laravel
/// "bin2hex(random_bytes(32))" and "hash('sha256', ...)").
/// </summary>
public static class RfqTokens
{
    private const int TokenBytes = 32;

    /// <summary>
    /// Creates a new token.
    /// </summary>
    /// <returns>The plaintext token (64 hexadecimal characters).</returns>
    public static string NewToken() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(TokenBytes));

    /// <summary>
    /// Hashes a token the way it is stored.
    /// </summary>
    /// <param name="token">The plaintext token (surrounding blanks are ignored).</param>
    /// <returns>The SHA-256 in lowercase hexadecimal.</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token.Trim())));
    }
}
