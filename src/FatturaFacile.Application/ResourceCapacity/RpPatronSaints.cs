// <copyright file="RpPatronSaints.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The patron saint day of the larger Italian municipalities. Others come from the recorded local holidays.</summary>
public static class RpPatronSaints
{
    private static readonly Dictionary<string, (int Month, int Day, string Name)> Saints = new(StringComparer.OrdinalIgnoreCase)
    {
        ["milano"] = (12, 7, "Sant'Ambrogio"),
        ["roma"] = (6, 29, "Santi Pietro e Paolo"),
        ["torino"] = (6, 24, "San Giovanni Battista"),
        ["firenze"] = (6, 24, "San Giovanni Battista"),
        ["genova"] = (6, 24, "San Giovanni Battista"),
        ["monza"] = (6, 24, "San Giovanni Battista"),
        ["napoli"] = (9, 19, "San Gennaro"),
        ["bologna"] = (10, 4, "San Petronio"),
        ["palermo"] = (7, 15, "Santa Rosalia"),
        ["bari"] = (12, 6, "San Nicola"),
        ["trieste"] = (11, 3, "San Giusto"),
        ["verona"] = (5, 21, "San Zeno"),
        ["venezia"] = (4, 25, "San Marco"),
        ["padova"] = (6, 13, "Sant'Antonio"),
        ["varese"] = (5, 8, "San Vittore"),
        ["como"] = (8, 28, "Sant'Abbondio"),
        ["bergamo"] = (8, 26, "Sant'Alessandro"),
        ["brescia"] = (2, 15, "Santi Faustino e Giovita"),
        ["cremona"] = (11, 13, "Sant'Omobono"),
        ["pavia"] = (12, 9, "San Siro"),
        ["parma"] = (1, 13, "Sant'Ilario"),
        ["modena"] = (1, 31, "San Geminiano"),
        ["catania"] = (2, 5, "Sant'Agata"),
        ["cagliari"] = (10, 30, "San Saturnino"),
    };

    /// <summary>The patron saint of a municipality in a year.</summary>
    /// <param name="municipality">The municipality.</param>
    /// <param name="year">The year.</param>
    /// <returns>The holiday, or null when the municipality is not listed.</returns>
    public static RpHolidayDto? Find(string? municipality, int year) =>
        Saints.TryGetValue(municipality?.Trim() ?? string.Empty, out var saint)
            ? new RpHolidayDto(new DateOnly(year, saint.Month, saint.Day), saint.Name, 1m)
            : null;
}
