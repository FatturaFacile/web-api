// <copyright file="RosterPeriodTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>The length of a roster period.</summary>
public static class RosterPeriodTypes
{
    /// <summary>Seven days.</summary>
    public const string Weekly = "weekly";

    /// <summary>A calendar month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Weekly, Monthly];
}
