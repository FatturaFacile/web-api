// <copyright file="ShelfLifeTrafficLight.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The traffic-light class of a lot by its remaining days: green above 90 days, yellow from 30 to 90, red under 30 and black when expired
/// (the legacy "ShelfLifeTrafficLight" enum).
/// </summary>
public static class ShelfLifeTrafficLight
{
    /// <summary>
    /// More than <see cref="GreenAboveDays"/> days left.
    /// </summary>
    public const string Green = "green";

    /// <summary>
    /// From <see cref="YellowFromDays"/> to <see cref="GreenAboveDays"/> days left.
    /// </summary>
    public const string Yellow = "yellow";

    /// <summary>
    /// Less than <see cref="YellowFromDays"/> days left.
    /// </summary>
    public const string Red = "red";

    /// <summary>
    /// Expired.
    /// </summary>
    public const string Black = "black";

    /// <summary>
    /// The days above which a lot is green.
    /// </summary>
    public const int GreenAboveDays = 90;

    /// <summary>
    /// The days from which a lot is yellow.
    /// </summary>
    public const int YellowFromDays = 30;

    /// <summary>
    /// The classes, in the order the dashboard lists them.
    /// </summary>
    public static readonly IReadOnlyList<string> All = [Green, Yellow, Red, Black];

    /// <summary>
    /// Classifies a lot by the days it has left.
    /// </summary>
    /// <param name="remainingDays">The days left (negative when expired).</param>
    /// <returns>The class.</returns>
    public static string FromRemainingDays(int remainingDays) => remainingDays switch
    {
        < 0 => Black,
        < YellowFromDays => Red,
        <= GreenAboveDays => Yellow,
        _ => Green,
    };
}
