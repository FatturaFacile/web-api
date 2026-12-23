// <copyright file="SalaryComponentInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Payroll.Employees;

/// <summary>
/// Turns the salary components of an employment contract into the variable inputs of a payroll month.
/// </summary>
public static class SalaryComponentInputs
{
    private const string Annual = "annual";

    /// <summary>
    /// Builds the inputs of a month. A monthly component is paid in full, an annual one in twelfths; a month only
    /// partly covered by the validity of the component and the employment is prorated by calendar days. A wage type
    /// already entered as an input of the month is not added again.
    /// </summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="existing">The inputs of the employee already entered for the month.</param>
    /// <returns>The additional inputs.</returns>
    public static IReadOnlyList<PayrollInput> ForMonth(PayrollEmployee employee, int year, int month, IReadOnlyCollection<PayrollInput> existing)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(existing);

        var first = new DateOnly(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var hired = DateOnly.FromDateTime(employee.HireDate);
        var left = employee.TerminationDate is { } exit ? DateOnly.FromDateTime(exit) : DateOnly.MaxValue;
        var entered = existing.Select(static i => i.WageTypeCode).ToHashSet(StringComparer.Ordinal);
        List<PayrollInput> inputs = [];

        foreach (var component in employee.SalaryComponents.Where(c => !entered.Contains(c.WageTypeCode)).OrderBy(static c => c.WageTypeCode, StringComparer.Ordinal))
        {
            var from = Max(Max(component.ValidFrom, hired), first);
            var to = Min(Min(component.ValidTo ?? DateOnly.MaxValue, left), last);

            if (from > to)
            {
                continue;
            }

            var share = (to.DayNumber - from.DayNumber + 1m) / last.Day;
            var amount = Math.Round(MonthlyAmount(component) * share, 2, MidpointRounding.AwayFromZero);

            if (amount == 0m)
            {
                continue;
            }

            inputs.Add(new PayrollInput
            {
                TenantId = employee.TenantId,
                EmployeeId = employee.Id,
                Year = year,
                Month = month,
                WageTypeCode = component.WageTypeCode,
                Amount = amount,
                Note = component.Description,
            });
        }

        return inputs;
    }

    /// <summary>
    /// Gets the yearly value of the salary components valid on a day, for annual estimates.
    /// </summary>
    /// <param name="employee">The employee.</param>
    /// <param name="day">The day.</param>
    /// <returns>The yearly amount.</returns>
    public static decimal AnnualAmount(PayrollEmployee employee, DateTime day)
    {
        ArgumentNullException.ThrowIfNull(employee);

        var on = DateOnly.FromDateTime(day);
        return employee.SalaryComponents
            .Where(c => c.ValidFrom <= on && (c.ValidTo is not { } until || until >= on))
            .Sum(static c => string.Equals(c.Frequency, Annual, StringComparison.OrdinalIgnoreCase) ? c.Amount : c.Amount * 12m);
    }

    private static decimal MonthlyAmount(ContractSalaryComponent component) =>
        string.Equals(component.Frequency, Annual, StringComparison.OrdinalIgnoreCase) ? component.Amount / 12m : component.Amount;

    private static DateOnly Max(DateOnly left, DateOnly right) => left > right ? left : right;

    private static DateOnly Min(DateOnly left, DateOnly right) => left < right ? left : right;
}
