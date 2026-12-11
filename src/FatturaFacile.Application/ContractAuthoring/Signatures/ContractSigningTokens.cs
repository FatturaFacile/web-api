// <copyright file="ContractSigningTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// The personal signing tokens of the built-in provider (Laravel "InternalSignatureProvider"): a random token for each signer,
/// of which only the SHA-256 is stored, and the hash that proves a signature.
/// </summary>
public static class ContractSigningTokens
{
    /// <summary>The number of characters of a token.</summary>
    public const int TokenLength = 48;

    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Creates a random token.</summary>
    /// <returns>The token, <see cref="TokenLength"/> letters and digits.</returns>
    public static string NewToken() => RandomNumberGenerator.GetString(Alphabet, TokenLength);

    /// <summary>Hashes a token the way it is stored.</summary>
    /// <param name="token">The token.</param>
    /// <returns>The SHA-256 as 64 lowercase hexadecimal characters.</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    /// <summary>Checks a token against a stored hash without leaking where they differ.</summary>
    /// <param name="token">The token a person gave.</param>
    /// <param name="storedHash">The stored hash, or null.</param>
    /// <returns>True when the token matches.</returns>
    public static bool Matches(string token, string? storedHash) =>
        storedHash is not null && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Hash(token)), Encoding.UTF8.GetBytes(storedHash));

    /// <summary>Computes the hash that proves a signature: the signed text, the signer and the moment.</summary>
    /// <param name="documentHash">The SHA-256 of the text that is signed.</param>
    /// <param name="signerId">The signer.</param>
    /// <param name="signedAt">When the signer signed.</param>
    /// <returns>The SHA-256 as 64 lowercase hexadecimal characters.</returns>
    public static string SignatureHash(string documentHash, Guid signerId, DateTime signedAt) =>
        Hash(string.Create(CultureInfo.InvariantCulture, $"{documentHash}|{signerId:D}|{signedAt:yyyy-MM-ddTHH:mm:ss}"));
}
