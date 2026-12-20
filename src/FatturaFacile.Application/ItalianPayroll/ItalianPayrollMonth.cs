// <copyright file="ItalianPayrollMonth.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The calendar and the state rules of a month of Italian payroll.</summary>
public static class ItalianPayrollMonth
{
    /// <summary>Gets the first day of the month of a period.</summary>
    /// <param name="period">The period.</param>
    /// <returns>The first day.</returns>
    public static DateOnly First(ItalianPayrollPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        return new DateOnly(period.Year, period.Month, 1);
    }

    /// <summary>Gets the last day of the month of a period.</summary>
    /// <param name="period">The period.</param>
    /// <returns>The last day.</returns>
    public static DateOnly Last(ItalianPayrollPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        return new DateOnly(period.Year, period.Month, DateTime.DaysInMonth(period.Year, period.Month));
    }

    /// <summary>Checks that a period is in one of the allowed states.</summary>
    /// <param name="period">The period.</param>
    /// <param name="allowed">The accepted states.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The period is in another state.</exception>
    public static void Require(ItalianPayrollPeriod period, params string[] allowed)
    {
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!allowed.Contains(period.Status, StringComparer.Ordinal))
        {
            throw ItalianPayrollErrors.PeriodStatusInvalid(period.Status);
        }
    }
}
