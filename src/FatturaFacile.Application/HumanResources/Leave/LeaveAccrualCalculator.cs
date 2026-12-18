// <copyright file="LeaveAccrualCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>The arithmetic of the leave accrual.</summary>
public static class LeaveAccrualCalculator
{
    /// <summary>Picks the policy of an employee on a day: one of the employment type before a generic one, then the latest.</summary>
    /// <param name="policies">The policies of the leave type.</param>
    /// <param name="employmentType">The employment type.</param>
    /// <param name="day">The first day of the month accrued.</param>
    /// <returns>The policy, or null.</returns>
    public static LeaveAccrualPolicy? PolicyFor(IEnumerable<LeaveAccrualPolicy> policies, string employmentType, DateOnly day) =>
        policies
            .Where(x => IsValid(x, day) && (x.EmploymentType is null || string.Equals(x.EmploymentType, employmentType, StringComparison.Ordinal)))
            .OrderBy(x => x.EmploymentType is null)
            .ThenByDescending(x => x.ValidFrom)
            .FirstOrDefault();

    /// <summary>The journal period of an accrual.</summary>
    /// <param name="policy">The policy, or null.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>"yyyy-YR" for a yearly grant, otherwise "yyyy-MM".</returns>
    public static string Period(LeaveAccrualPolicy? policy, int year, int month) =>
        IsYearly(policy)
            ? string.Create(CultureInfo.InvariantCulture, $"{year:D4}-YR")
            : string.Create(CultureInfo.InvariantCulture, $"{year:D4}-{month:D2}");

    /// <summary>
    /// Accrues one period on a balance. The accrued hours never exceed the yearly entitlement, so the entitlement
    /// granted when the balance was opened is not granted a second time, and the available hours never exceed the cap
    /// of the policy.
    /// </summary>
    /// <param name="balance">The balance.</param>
    /// <param name="type">The leave type.</param>
    /// <param name="policy">The policy, or null.</param>
    /// <param name="fteRatio">The full-time equivalent ratio of the employee.</param>
    /// <returns>The hours added, or null when this type does not accrue.</returns>
    public static decimal? Accrue(LeaveBalance balance, LeaveType type, LeaveAccrualPolicy? policy, decimal fteRatio)
    {
        ArgumentNullException.ThrowIfNull(balance);
        ArgumentNullException.ThrowIfNull(type);
        if (policy is null && !string.Equals(type.AccrualFrequency, LeaveAccrualFrequencies.Monthly, StringComparison.Ordinal))
        {
            return null;
        }

        var ratio = policy is { ProrateByFte: true } ? fteRatio : 1m;
        var yearly = (policy?.AnnualEntitlementHours ?? type.AnnualEntitlementHours) * ratio;
        var increment = HrPay.Round(IsYearly(policy) ? yearly : yearly / 12m);
        increment = Math.Min(increment, Math.Max(0m, HrPay.Round(yearly) - balance.AccruedHours));
        var available = balance.AccruedHours + increment + balance.CarryoverHours - balance.UsedHours - balance.PendingHours;
        if (policy?.MaxBalanceHours is { } cap && available > cap)
        {
            increment = Math.Max(0m, increment - (available - cap));
            available = cap;
        }

        balance.AccruedHours += increment;
        balance.AvailableHours = available;
        return increment;
    }

    private static bool IsValid(LeaveAccrualPolicy policy, DateOnly day) =>
        policy.IsActive && policy.ValidFrom <= day && (policy.ValidTo is null || policy.ValidTo >= day);

    private static bool IsYearly(LeaveAccrualPolicy? policy) =>
        string.Equals(policy?.AccrualFrequency, LeaveAccrualFrequencies.Yearly, StringComparison.Ordinal);
}
