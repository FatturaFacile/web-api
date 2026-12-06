// <copyright file="SupplierRatings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The supplier rating letters and the score bands that map to them.
/// </summary>
public static class SupplierRatings
{
    /// <summary>
    /// The best rating (a score of 90 or more).
    /// </summary>
    public const string A = "A";

    /// <summary>
    /// A good rating (a score of 75 or more; the default of a new supplier).
    /// </summary>
    public const string B = "B";

    /// <summary>
    /// A sufficient rating (a score of 60 or more).
    /// </summary>
    public const string C = "C";

    /// <summary>
    /// The lowest rating.
    /// </summary>
    public const string D = "D";

    private static readonly string[] AllRatings = [A, B, C, D];

    /// <summary>
    /// Gets the rating letters, best first.
    /// </summary>
    public static IReadOnlyList<string> All => AllRatings;

    /// <summary>
    /// Determines whether a value is a rating letter.
    /// </summary>
    /// <param name="rating">The value.</param>
    /// <returns><see langword="true"/> for A, B, C and D.</returns>
    public static bool IsValid(string? rating) => rating is not null && AllRatings.Contains(rating, StringComparer.Ordinal);

    /// <summary>
    /// Maps a score from 0 to 100 to a rating letter.
    /// </summary>
    /// <param name="score">The score.</param>
    /// <returns>A from 90, B from 75, C from 60 and D below.</returns>
    public static string FromScore(decimal score) => score switch
    {
        >= 90m => A,
        >= 75m => B,
        >= 60m => C,
        _ => D,
    };
}
