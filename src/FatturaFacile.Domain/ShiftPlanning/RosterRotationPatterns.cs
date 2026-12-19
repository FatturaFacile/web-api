// <copyright file="RosterRotationPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>The rotation patterns a roster can be generated from: how many days in a row an employee works and rests.</summary>
public static class RosterRotationPatterns
{
    /// <summary>Five working days (Monday to Friday) and the weekend off; the shift type changes every week.</summary>
    public const string FiveByTwo = "5x2";

    /// <summary>Six working days, six days off (a 12-day cycle); the shift type changes every cycle.</summary>
    public const string SixBySix = "6x6";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [FiveByTwo, SixBySix];

    /// <summary>Gets the length of the cycle of a pattern in days.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>The days of the cycle.</returns>
    public static int CycleDays(string pattern) =>
        string.Equals(pattern, SixBySix, StringComparison.Ordinal) ? 12 : 7;

    /// <summary>Gets the working days of a cycle of a pattern.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>The working days.</returns>
    public static int WorkDays(string pattern) =>
        string.Equals(pattern, SixBySix, StringComparison.Ordinal) ? 6 : 5;
}
