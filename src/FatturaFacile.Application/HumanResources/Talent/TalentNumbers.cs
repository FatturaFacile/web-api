// <copyright file="TalentNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Makes the numbers of the reviews, enrollments and certificates: a prefix, the day and five random characters.</summary>
public static class TalentNumbers
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int SuffixLength = 5;

    /// <summary>Makes the number of a performance review.</summary>
    /// <param name="today">The day.</param>
    /// <returns>The number ("PRV-20271231-AB3DE").</returns>
    public static string Review(DateOnly today) => Next("PRV", today);

    /// <summary>Makes the number of a training enrollment.</summary>
    /// <param name="today">The day.</param>
    /// <returns>The number ("TRN-20271231-AB3DE").</returns>
    public static string Enrollment(DateOnly today) => Next("TRN", today);

    /// <summary>Makes the number of a certificate.</summary>
    /// <param name="today">The day.</param>
    /// <returns>The number ("CRT-20271231-AB3DE").</returns>
    public static string Certificate(DateOnly today) => Next("CRT", today);

    private static string Next(string prefix, DateOnly today) =>
        string.Create(CultureInfo.InvariantCulture, $"{prefix}-{today:yyyyMMdd}-{RandomNumberGenerator.GetString(Alphabet, SuffixLength)}");
}
