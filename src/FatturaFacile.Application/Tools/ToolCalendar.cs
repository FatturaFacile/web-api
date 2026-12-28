// <copyright file="ToolCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TimeTracking;

namespace FatturaFacile.Application.Tools;

/// <summary>The cantonal calendar as the time calculators use it.</summary>
public static class ToolCalendar
{
    /// <summary>The canton used when none is chosen.</summary>
    public const string DefaultCanton = "TI";

    /// <summary>Gets a value indicating whether a canton code is known; an empty code stands for the default.</summary>
    /// <param name="canton">The canton code.</param>
    /// <returns><see langword="true"/> when the code can be used.</returns>
    public static bool IsKnownCanton(string? canton) =>
        string.IsNullOrEmpty(canton) || SwissHolidayCalendar.Cantons.Contains(canton, StringComparer.Ordinal);

    /// <summary>Gets the public holidays of a canton in a range of years.</summary>
    /// <param name="canton">The canton code.</param>
    /// <param name="fromYear">The first year.</param>
    /// <param name="toYear">The last year.</param>
    /// <returns>The holidays.</returns>
    public static IReadOnlySet<DateOnly> Holidays(string? canton, int fromYear, int toYear)
    {
        HashSet<DateOnly> days = [];
        for (var year = fromYear; year <= toYear; year++)
        {
            days.UnionWith(SwissHolidayCalendar.ForCanton(canton, year).Select(h => DateOnly.FromDateTime(h.Date)));
        }

        return days;
    }
}
