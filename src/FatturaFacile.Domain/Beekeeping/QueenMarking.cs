// <copyright file="QueenMarking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// International five-year queen marking colour: 1/6 white, 2/7 yellow, 3/8 red, 4/9 green, 5/0 blue.
/// </summary>
public static class QueenMarking
{
    private static readonly string[] Colors = ["blue", "white", "yellow", "red", "green"];

    /// <summary>Gets the colour by the last digit of the year of birth.</summary>
    public static IReadOnlyDictionary<int, string> ByLastDigit { get; } =
        Enumerable.Range(0, 10).ToDictionary(digit => digit, digit => Colors[digit % 5]);

    /// <summary>The marking colour of a queen born in a year.</summary>
    /// <param name="year">The year of birth.</param>
    /// <returns>The colour code.</returns>
    public static string ColorForYear(int year) => Colors[Math.Abs(year % 5)];
}
