// <copyright file="SwissAnhangFteBands.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The bands of full-time equivalents a Swiss company reports in its notes (Anhang, art. 959c CO): the average number of
/// full-time positions of the year.
/// </summary>
public static class SwissAnhangFteBands
{
    /// <summary>
    /// Up to 10 full-time positions (the default).
    /// </summary>
    public const string UpTo10 = "up_to_10";

    /// <summary>
    /// Up to 50 full-time positions.
    /// </summary>
    public const string UpTo50 = "up_to_50";

    /// <summary>
    /// Up to 250 full-time positions.
    /// </summary>
    public const string UpTo250 = "up_to_250";

    /// <summary>
    /// More than 250 full-time positions.
    /// </summary>
    public const string Over250 = "over_250";

    /// <summary>
    /// The maximum length of a band.
    /// </summary>
    public const int MaxLength = 20;

    /// <summary>
    /// Gets every accepted band.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [UpTo10, UpTo50, UpTo250, Over250];

    /// <summary>
    /// Determines whether a value is a band.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is a band.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
