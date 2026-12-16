// <copyright file="FlowContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>What a flow source needs to know: the currency of the forecast, the window of the horizon and the settings (Laravel "SourceContext").</summary>
/// <param name="Currency">The currency of the forecast.</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
/// <param name="Settings">The settings in force.</param>
public sealed partial record FlowContext(string Currency, DateOnly Start, DateOnly End, LiquiditySettings Settings)
{
    [GeneratedRegex(@"\d{1,3}", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DigitsPattern { get; }

    /// <summary>Reads the days of a free-text payment term ("30 gg", "60 days", "net 45"); thirty when none is written.</summary>
    /// <param name="terms">The term.</param>
    /// <returns>The days.</returns>
    public static int TermDays(string? terms)
    {
        var match = terms is null ? Match.Empty : DigitsPattern.Match(terms);
        return match.Success ? int.Parse(match.Value, System.Globalization.CultureInfo.InvariantCulture) : 30;
    }

    /// <summary>Gets the day as a day on or after the start of the horizon: overdue items fall on the first day.</summary>
    /// <param name="date">The day, if any.</param>
    /// <returns>The day.</returns>
    public DateOnly OnOrAfterStart(DateOnly? date) => date is { } day && day > Start ? day : Start;
}
