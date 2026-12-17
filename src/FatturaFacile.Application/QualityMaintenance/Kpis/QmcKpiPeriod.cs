// <copyright file="QmcKpiPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The days a KPI covers, by default the last 90.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record QmcKpiPeriod(DateOnly From, DateOnly To)
{
    private const int DefaultDays = 90;

    /// <summary>Gets the first instant.</summary>
    public DateTime Start => From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    /// <summary>Gets the instant after the last one.</summary>
    public DateTime End => To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    /// <summary>Gets the hours covered, at least one day.</summary>
    public decimal Hours => Math.Max(1, To.DayNumber - From.DayNumber + 1) * 24m;

    /// <summary>Gets the period as answered to clients.</summary>
    public QmcKpiPeriodDto Dto => new() { From = From, To = To };

    /// <summary>Builds a period from validated client values.</summary>
    /// <param name="from">The first day, if any.</param>
    /// <param name="to">The last day, if any.</param>
    /// <param name="today">The current day of the tenant.</param>
    /// <returns>The period.</returns>
    public static QmcKpiPeriod Of(string? from, string? to, DateOnly today)
    {
        var end = Parse(to) ?? today;
        return new QmcKpiPeriod(Parse(from) ?? end.AddDays(1 - DefaultDays), end);
    }

    /// <summary>Reads a client day.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or nothing when it is not one.</returns>
    public static DateOnly? Parse(string? value) =>
        DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
