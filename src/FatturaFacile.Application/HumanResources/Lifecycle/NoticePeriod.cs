// <copyright file="NoticePeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>The notice period a contract states and when it ends.</summary>
public static class NoticePeriod
{
    /// <summary>The end of the notice of a contract, for the party that terminates.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="byEmployee">Whether the employee terminates.</param>
    /// <param name="notifiedOn">The day the notice was given.</param>
    /// <returns>The last day of the notice, or null when the contract states no period.</returns>
    public static DateOnly? EndOf(EmploymentContract contract, bool byEmployee, DateOnly notifiedOn)
    {
        ArgumentNullException.ThrowIfNull(contract);
        var value = byEmployee ? contract.NoticePeriodEmployeeValue : contract.NoticePeriodEmployerValue;
        var unit = byEmployee ? contract.NoticePeriodEmployeeUnit : contract.NoticePeriodEmployerUnit;
        if (value is null || unit is null)
        {
            (value, unit) = (contract.NoticePeriodValue, contract.NoticePeriodUnit);
        }

        if (value is not { } length || unit is null)
        {
            return null;
        }

        if (string.Equals(unit, "weeks", StringComparison.Ordinal))
        {
            return notifiedOn.AddDays(length * 7);
        }

        if (!string.Equals(unit, "months", StringComparison.Ordinal))
        {
            return notifiedOn.AddDays(length);
        }

        var end = notifiedOn.AddMonths(length);
        return string.Equals(contract.NoticePeriodBasis, "co_335c", StringComparison.Ordinal)
            ? new DateOnly(end.Year, end.Month, DateTime.DaysInMonth(end.Year, end.Month))
            : end;
    }
}
