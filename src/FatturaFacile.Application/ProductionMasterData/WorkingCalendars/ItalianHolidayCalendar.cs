// <copyright file="ItalianHolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TimeTracking;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>The national holidays of Italy plus the patron saint day of the main provincial capitals.</summary>
public static class ItalianHolidayCalendar
{
    private static readonly Dictionary<string, (int Month, int Day, string Name)> Patrons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["RM"] = (6, 29, "Santi Pietro e Paolo"),
        ["MI"] = (12, 7, "Sant'Ambrogio"),
        ["TO"] = (6, 24, "San Giovanni Battista"),
        ["FI"] = (6, 24, "San Giovanni Battista"),
        ["GE"] = (6, 24, "San Giovanni Battista"),
        ["NA"] = (9, 19, "San Gennaro"),
        ["BO"] = (10, 4, "San Petronio"),
        ["PA"] = (7, 15, "Santa Rosalia"),
        ["BA"] = (12, 6, "San Nicola"),
        ["TS"] = (11, 3, "San Giusto"),
        ["VR"] = (5, 21, "San Zeno"),
        ["CA"] = (10, 30, "San Saturnino"),
        ["CT"] = (2, 5, "Sant'Agata"),
        ["VE"] = (4, 25, "San Marco"),
    };

    /// <summary>Lists the holidays of a year.</summary>
    /// <param name="province">The province plate, or null.</param>
    /// <param name="year">The year.</param>
    /// <returns>The names by date.</returns>
    public static IReadOnlyDictionary<DateOnly, string> ForProvince(string? province, int year)
    {
        var easter = DateOnly.FromDateTime(SwissHolidayCalendar.EasterSunday(year));
        var days = new Dictionary<DateOnly, string>
        {
            [new(year, 1, 1)] = "Capodanno",
            [new(year, 1, 6)] = "Epifania",
            [easter] = "Pasqua",
            [easter.AddDays(1)] = "Lunedì dell'Angelo",
            [new(year, 4, 25)] = "Festa della Liberazione",
            [new(year, 5, 1)] = "Festa del lavoro",
            [new(year, 6, 2)] = "Festa della Repubblica",
            [new(year, 8, 15)] = "Ferragosto",
            [new(year, 11, 1)] = "Ognissanti",
            [new(year, 12, 8)] = "Immacolata Concezione",
            [new(year, 12, 25)] = "Natale",
            [new(year, 12, 26)] = "Santo Stefano",
        };
        if (Patrons.TryGetValue(province?.Trim() ?? string.Empty, out var saint))
        {
            _ = days.TryAdd(new DateOnly(year, saint.Month, saint.Day), saint.Name);
        }

        return days;
    }
}
