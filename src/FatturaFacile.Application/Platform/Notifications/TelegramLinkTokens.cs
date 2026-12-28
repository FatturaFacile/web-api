// <copyright file="TelegramLinkTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The one-time tokens that link a Telegram chat; only their hash is stored.</summary>
public static class TelegramLinkTokens
{
    /// <summary>The length of a token.</summary>
    public const int Length = 40;

    /// <summary>How long a token is accepted.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Creates a random token.</summary>
    /// <returns>The token.</returns>
    public static string Create() => RandomNumberGenerator.GetString(Alphabet, Length);

    /// <summary>Hashes a token.</summary>
    /// <param name="token">The token.</param>
    /// <returns>The hexadecimal SHA-256.</returns>
    public static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
