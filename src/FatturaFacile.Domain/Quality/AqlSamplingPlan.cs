// <copyright file="AqlSamplingPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>
/// ISO 2859-1 single sampling, normal inspection, general levels I to III. The acceptance number depends on the diagonal
/// (code letter index plus AQL index) of Table 2-A. Reference values: verify them against the licensed standard.
/// </summary>
public static class AqlSamplingPlan
{
    private const string Letters = "ABCDEFGHJKLMNPQR";

    private static readonly int[] LetterSizes = [2, 3, 5, 8, 13, 20, 32, 50, 80, 125, 200, 315, 500, 800, 1250, 2000];

    private static readonly int[] AcceptanceNumbers = [0, 1, 2, 3, 5, 7, 10, 14, 21];

    /// <summary>Upper lot size, then the code letter index for levels I, II and III.</summary>
    private static readonly (int Lot, int I, int II, int III)[] LetterByLot =
    [
        (8, 0, 0, 1), (15, 0, 1, 2), (25, 1, 2, 3), (50, 2, 3, 4), (90, 2, 4, 5), (150, 3, 5, 6), (280, 4, 6, 7), (500, 5, 7, 8),
        (1200, 6, 8, 9), (3200, 7, 9, 10), (10000, 8, 10, 11), (35000, 9, 11, 12), (150000, 10, 12, 13), (500000, 11, 13, 14),
        (int.MaxValue, 12, 14, 15),
    ];

    /// <summary>Gets the AQL values, in percent non-conforming.</summary>
    public static IReadOnlyList<decimal> Series { get; } = [0.065m, 0.10m, 0.15m, 0.25m, 0.40m, 0.65m, 1.0m, 1.5m, 2.5m, 4.0m, 6.5m];

    /// <summary>Selects the plan of a lot.</summary>
    /// <param name="lotSize">The lot size, at least 1.</param>
    /// <param name="aql">An AQL of <see cref="Series"/>.</param>
    /// <param name="level">The inspection level: I, II or III.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The lot size, AQL or level is not supported.</exception>
    public static AqlSample Plan(int lotSize, decimal aql, string level)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(lotSize, 1);
        var aqlIndex = -1;
        for (var index = 0; index < Series.Count; index++)
        {
            if (Series[index] == aql)
            {
                aqlIndex = index;
                break;
            }
        }

        if (aqlIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aql), aql, "The AQL is not in the standard series.");
        }

        var (_, levelI, levelII, levelIII) = Array.Find(LetterByLot, r => lotSize <= r.Lot);
        var letterIndex = level switch
        {
            "I" => levelI,
            "II" => levelII,
            "III" => levelIII,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unsupported inspection level."),
        };

        // First plan on diagonal 10, last on 20; in the gap, 11 points to the first plan and 12 to the second.
        var diagonal = (letterIndex + aqlIndex) switch
        {
            <= 11 => 10,
            12 => 13,
            >= 20 => 20,
            var value => value,
        };
        var planLetter = Math.Clamp(diagonal - aqlIndex, 0, LetterSizes.Length - 1);
        var accept = AcceptanceNumbers[diagonal <= 10 ? 0 : diagonal - 12];
        var size = LetterSizes[planLetter];
        var letter = Letters[planLetter].ToString();

        return size >= lotSize
            ? new AqlSample(letter, lotSize, 0, 1, FullInspection: true)
            : new AqlSample(letter, size, accept, accept + 1, FullInspection: false);
    }
}
