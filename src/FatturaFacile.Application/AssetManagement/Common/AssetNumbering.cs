// <copyright file="AssetNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>Builds the numbers of the transfers, valuations and disposals (prefix, date and six random characters, as Laravel does).</summary>
public static class AssetNumbering
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int SuffixLength = 6;

    /// <summary>A prefix and six random characters, such as "MPLAN-A1B2C3".</summary>
    /// <param name="prefix">The prefix.</param>
    /// <returns>The number.</returns>
    public static string Random(string prefix)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);
        return prefix + "-" + RandomNumberGenerator.GetString(Alphabet, SuffixLength);
    }

    /// <summary>A prefix, the date and six random characters, such as "MWO-20270304-A1B2C3".</summary>
    /// <param name="prefix">The prefix.</param>
    /// <param name="date">The date.</param>
    /// <returns>The number.</returns>
    public static string Dated(string prefix, DateTime date)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);
        return prefix + "-" + date.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-" + RandomNumberGenerator.GetString(Alphabet, SuffixLength);
    }
}
