// <copyright file="TeleworkInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The content of a telework calculation.</summary>
public sealed class TeleworkInput
{
    /// <summary>Gets the calendar year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the weekly working hours; 40 when omitted.</summary>
    public decimal? WeeklyHours { get; init; }

    /// <summary>Gets the contractual weekdays, 1 (Monday) to 7 (Sunday); Monday to Friday when omitted.</summary>
    public IReadOnlyList<int>? Workdays { get; init; }

    /// <summary>Gets the canton of the holidays.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets a value indicating whether holidays are not working days.</summary>
    public bool ExcludeHolidays { get; init; } = true;

    /// <summary>Gets the days that differ from the default; days of other years are ignored.</summary>
    public IReadOnlyList<TeleworkDayInput>? Days { get; init; }

    /// <summary>Gets the name of the worker, printed only.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the name of the employer, printed only.</summary>
    public string? Employer { get; init; }
}
