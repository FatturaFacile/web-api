// <copyright file="SbcCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Generates the business codes the Laravel handlers invent when the client sends none ("LEAD-3F9A1C", "DDT-...").
/// </summary>
public static class SbcCodes
{
    private const int GuidHexLength = 32;

    /// <summary>
    /// Builds a code made of a prefix and random upper-case hexadecimal characters.
    /// </summary>
    /// <param name="prefix">The prefix, such as "LEAD-".</param>
    /// <param name="length">The number of random characters (at most 32).</param>
    /// <returns>The code.</returns>
    public static string Next(string prefix, int length)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, GuidHexLength);
        return prefix + Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture)[..length].ToUpperInvariant();
    }

    /// <summary>
    /// Builds the code of a record from its identifier (stable for the same identifier).
    /// </summary>
    /// <param name="prefix">The prefix, such as "NC-PFA-".</param>
    /// <param name="id">The identifier.</param>
    /// <param name="length">The number of characters taken from the digest (at most 64).</param>
    /// <returns>The code.</returns>
    public static string From(string prefix, Guid id, int length)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(id.ToString("D", CultureInfo.InvariantCulture))));
        return prefix + digest[..length];
    }

    /// <summary>
    /// Builds a random eight-digit number used as the seed of a QR reference.
    /// </summary>
    /// <returns>The digits.</returns>
    public static string QrSeed() => RandomNumberGenerator.GetInt32(10_000_000, 100_000_000).ToString(CultureInfo.InvariantCulture);
}
