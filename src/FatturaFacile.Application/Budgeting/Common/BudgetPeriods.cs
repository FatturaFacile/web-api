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
}
