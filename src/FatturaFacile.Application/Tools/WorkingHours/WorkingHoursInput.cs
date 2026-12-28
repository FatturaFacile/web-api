// <copyright file="WorkingHoursInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>The content of a timesheet.</summary>
public sealed class WorkingHoursInput
{
    /// <summary>Gets the period, see <see cref="WorkingHoursPeriods"/>.</summary>
    public string? Period { get; init; }

    /// <summary>Gets a day inside the period.</summary>
    public DateOnly? Anchor { get; init; }

    /// <summary>Gets the canton of the holidays.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets a value indicating whether holidays on weekdays reduce the target.</summary>
    public bool ExcludeHolidays { get; init; } = true;

    /// <summary>Gets the entries; days outside the period are ignored.</summary>
    public IReadOnlyList<WorkingHoursDayInput>? Days { get; init; }

    /// <summary>Gets the contractual hours of a five-day week.</summary>
    public decimal? ContractWeeklyHours { get; init; }

    /// <summary>Gets the gross hourly rate in CHF.</summary>
    public decimal? HourlyRate { get; init; }

    /// <summary>Gets the holiday weeks of a year (4, 5 or 6).</summary>
    public int? VacationWeeks { get; init; }

    /// <summary>Gets the supplement for public holidays in percent.</summary>
    public decimal? HolidayPercent { get; init; }

    /// <summary>Gets a value indicating whether a 13th salary share is paid.</summary>
    public bool Thirteenth { get; init; }

    /// <summary>Gets the name of the worker, printed only.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the name of the employer, printed only.</summary>
    public string? Employer { get; init; }
}
