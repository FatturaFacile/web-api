// <copyright file="OpaqueToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// Opaque single-use tokens (password reset, e-mail verification, invitations, trusted devices): 256 random bits,
/// handed to the user once and stored only as a SHA-256 hash.
/// </summary>
public static class OpaqueToken
{
    /// <summary>
    /// The length of a token: 32 random bytes in hexadecimal.
    /// </summary>
    public const int Length = 64;

    /// <summary>
    /// Generates a new token.
    /// </summary>
    /// <returns>The token (64 lower-case hexadecimal characters).</returns>
    public static string Generate() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(Length / 2));

    /// <summary>
    /// Hashes a token for storage and lookup.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns>The SHA-256 hash (hexadecimal).</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
