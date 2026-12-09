// <copyright file="AdventureParksDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Operating defaults of the adventure parks (the Laravel "config/adventure_parks.php").
/// </summary>
public static class AdventureParksDefaults
{
    /// <summary>Months between two annual EN 365 inspections.</summary>
    public const int AnnualInspectionMonths = 12;

    /// <summary>Days before a deadline the alerts start to warn.</summary>
    public const int AlertDays = 30;

    /// <summary>Longest signature image (characters of the data URI).</summary>
    public const int SignatureMaxLength = 700_000;

    /// <summary>Gets the keys of the daily opening check of the courses (UNI EN 15567-2).</summary>
    public static IReadOnlyList<string> DailyCheckItems { get; } =
    [
        "cables_tension", "anchor_points", "platforms_decking", "safety_nets", "belay_lines", "signage", "first_aid_kit",
        "rescue_equipment", "weather_conditions", "communication_radios",
    ];
}
