// <copyright file="DockTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Booking references, booking link tokens and gate codes.</summary>
public static class DockTokens
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <summary>Creates a random booking reference.</summary>
    /// <returns>The result.</returns>
    public static string NewReference() => $"DK-{RandomNumberGenerator.GetString(Alphabet, 4)}-{RandomNumberGenerator.GetString(Alphabet, 4)}";

    /// <summary>Creates a random booking link token.</summary>
    /// <returns>The result.</returns>
    public static string NewToken() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(24));

    /// <summary>Returns the lower case SHA-256 digest of a text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static string Hash(string value) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    /// <summary>Creates the random gate code of a booking.</summary>
    /// <param name="reference">The reference.</param>
    /// <returns>The result.</returns>
    public static string NewGateCode(string reference) => $"{reference}.{Convert.ToHexString(RandomNumberGenerator.GetBytes(8))}";

    /// <summary>Keeps the upper case letters and digits of a plate, for comparison.</summary>
    /// <param name="plate">The plate.</param>
    /// <returns>The result.</returns>
    public static string NormalizePlate(string? plate) => new([.. (plate ?? string.Empty).Where(char.IsAsciiLetterOrDigit).Select(char.ToUpperInvariant)]);
}
