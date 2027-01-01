// <copyright file="DockFilterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The date rules shared by the dock scheduling filters.</summary>
public static class DockFilterRules
{
    /// <summary>Tells whether a filter value is empty or a day in the "yyyy-MM-dd" format.</summary>
    /// <param name="value">The filter value.</param>
    /// <returns><see langword="true"/> when the value is acceptable.</returns>
    public static bool IsDay(string? value) => string.IsNullOrEmpty(value) || DockTime.ParseDay(value) is not null;

    /// <summary>Tells whether the end of a date range is not before its start; an incomplete range is in order.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns><see langword="true"/> when the range is not reversed.</returns>
    public static bool InOrder(string? from, string? to) =>
        DockTime.ParseDay(from) is not { } first || DockTime.ParseDay(to) is not { } last || last >= first;
}
