// <copyright file="InspectionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Kinds of inspection of an item.
/// </summary>
public static class InspectionTypes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>The daily visual check.</summary>
    public const string DailyVisual = "DAILY_VISUAL";

    /// <summary>The annual inspection by a competent person.</summary>
    public const string AnnualEn365 = "ANNUAL_EN365";

    /// <summary>The check after an incident.</summary>
    public const string Incident = "INCIDENT";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [DailyVisual, AnnualEn365, Incident];
}
