// <copyright file="PkceChallenge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The S256 transformation of RFC 7636 and the hashing of the authorization codes.
/// </summary>
public static class PkceChallenge
{
    /// <summary>Computes the code challenge of a verifier: the unpadded base64url of its SHA-256.</summary>
    /// <param name="verifier">The code verifier.</param>
    /// <returns>The code challenge.</returns>
    public static string For(string verifier)
    {
        ArgumentNullException.ThrowIfNull(verifier);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(verifier));
        return Convert.ToBase64String(hash).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    /// <summary>Compares a stored challenge with the challenge of a verifier without leaking where they differ.</summary>
    /// <param name="challenge">The stored challenge.</param>
    /// <param name="verifier">The verifier the client presented.</param>
    /// <returns><see langword="true"/> when the verifier belongs to the challenge.</returns>
    public static bool Matches(string challenge, string verifier)
    {
        ArgumentNullException.ThrowIfNull(challenge);
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(challenge), Encoding.ASCII.GetBytes(For(verifier)));
    }

    /// <summary>Hashes an authorization code, so that the store never holds the code itself.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The hex SHA-256 of the code.</returns>
    public static string HashCode(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
    }
}
