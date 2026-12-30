// <copyright file="ApiKeyTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Integrations;

/// <summary>Generates and hashes API key tokens. The token is high-entropy, so a plain SHA-256 hash is enough to look it up.</summary>
public static class ApiKeyTokens
{
    /// <summary>The prefix of every token.</summary>
    public const string Prefix = "ffk_";

    /// <summary>The number of characters kept to recognize a key.</summary>
    public const int DisplayLength = 12;

    private const int RandomLength = 48;
    private const int MaxLength = 100;
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Generates a new token.</summary>
    /// <returns>The token.</returns>
    public static string Generate() => Prefix + RandomNumberGenerator.GetString(Alphabet, RandomLength);

    /// <summary>Hashes a token.</summary>
    /// <param name="token">The token.</param>
    /// <returns>The lower-case hexadecimal SHA-256 hash.</returns>
    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    /// <summary>Determines whether a value can be a token, before touching the database.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it has the shape of a token.</returns>
    public static bool IsCandidate(string? value) =>
        value is { Length: <= MaxLength } && value.StartsWith(Prefix, StringComparison.Ordinal);
}
