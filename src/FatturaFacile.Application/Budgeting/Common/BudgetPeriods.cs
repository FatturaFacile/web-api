// <copyright file="BudgetPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>The twelve fiscal periods of a version: period 1 is the month of the start of its fiscal year.</summary>
public static class BudgetPeriods
{
    /// <summary>The number of periods.</summary>
    public const int Count = 12;

    /// <summary>Gets the first month of a version.</summary>
    /// <param name="version">The version.</param>
    /// <returns>The first day of the month.</returns>
    public static DateOnly FirstMonth(BudgetVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        return new DateOnly(version.YearStart.Year, version.YearStart.Month, 1);
    }

    /// <summary>Gets the whole months from one month to another.</summary>
    /// <param name="from">The first month.</param>
    /// <param name="to">The other month.</param>
    /// <returns>The number of months, negative when <paramref name="to"/> is earlier.</returns>
    public static int MonthsBetween(DateOnly from, DateOnly to) => ((to.Year - from.Year) * Count) + to.Month - from.Month;

    /// <summary>Gets the label of a period: its calendar month.</summary>
    /// <param name="version">The version.</param>
    /// <param name="period">The period.</param>
    /// <returns>The month as yyyy-MM.</returns>
    public static string Label(BudgetVersion version, int period) =>
        FirstMonth(version).AddMonths(period - 1).ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>The last day of a period.</summary>
    /// <param name="version">The version.</param>
    /// <param name="period">The period, 1 to 12.</param>
    /// <returns>The day.</returns>
    public static DateOnly PeriodEnd(BudgetVersion version, int period) => FirstMonth(version).AddMonths(period).AddDays(-1);

    /// <summary>The fiscal period of a month.</summary>
    /// <param name="version">The version.</param>
    /// <param name="month">Any day of the month.</param>
    /// <returns>The period, or null when the month is outside the fiscal year.</returns>
    public static int? PeriodOfMonth(BudgetVersion version, DateOnly month)
    {
        var index = MonthsBetween(FirstMonth(version), month) + 1;
        return index is >= 1 and <= Count ? index : null;
    }

    /// <summary>The last period started on a day: 0 before the fiscal year, 12 after it.</summary>
    /// <param name="version">The version.</param>
    /// <param name="today">The day.</param>
    /// <returns>The period.</returns>
    public static int CurrentPeriod(BudgetVersion version, DateOnly today) => Math.Clamp(MonthsBetween(FirstMonth(version), today) + 1, 0, Count);
}
