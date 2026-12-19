// <copyright file="LmAccrualRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The accrual rules of the leave ledgers: the share of a month that accrues, the balance and the carry-over deadlines.</summary>
public static class LmAccrualRules
{
    private const int ItalianWarningDays = 180;

    private const int ItalianCriticalDays = 60;

    private const int ExpirationWarningDays = 90;

    private const int ExpirationCriticalDays = 30;

    private const int ItalianDeadlineMonth = 6;

    private const int ItalianDeadlineDay = 30;

    /// <summary>Gets the share of full time an employee works, at most one; an employee without one works full time.</summary>
    /// <param name="employee">The employee.</param>
    /// <returns>The share.</returns>
    public static decimal FteRatio(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return employee.FteRatio > 0m ? Math.Min(1m, employee.FteRatio) : 1m;
    }

    /// <summary>Gets the share of a month that accrues: the whole month, or the days employed in the month of hiring or termination.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="policy">The policy.</param>
    /// <param name="monthStart">The first day of the month.</param>
    /// <param name="monthEnd">The last day of the month.</param>
    /// <returns>The share, from zero to one.</returns>
    public static decimal ServiceFactor(Employee employee, LmEntitlementPolicy policy, DateOnly monthStart, DateOnly monthEnd)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(policy);
        var start = employee.HireDate > monthStart ? employee.HireDate : monthStart;
        var end = employee.TerminationDate is { } terminated && terminated < monthEnd ? terminated : monthEnd;
        if (end < start)
        {
            return 0m;
        }

        var active = end.DayNumber - start.DayNumber + 1;
        var total = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);
        if (active >= total)
        {
            return 1m;
        }

        var italianShare = active >= policy.MinDaysWorkedInMonthForAccrual ? 1m : 0m;
        return string.Equals(policy.Country, LmCountries.Italy, StringComparison.Ordinal) ? italianShare : LmDecimal.Div(active, total);
    }

    /// <summary>
    /// Opens the ledger of an employee for a year: the balance of the previous year of the same leave type is carried over (at most the
    /// carry-over cap of the policy) and the entitlement of the year is set for the full-time share of the employee.
    /// </summary>
    /// <param name="employee">The employee.</param>
    /// <param name="policy">The policy the ledger accrues by.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="known">The ledgers already known, which may hold the previous year.</param>
    /// <param name="today">The day the deadlines are judged on.</param>
    /// <returns>The new ledger, not yet stored.</returns>
    public static LmAccrualLedger OpenLedger(Employee employee, LmEntitlementPolicy policy, int year, IReadOnlyList<LmAccrualLedger> known, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(known);
        var carry = 0m;
        if (known.FirstOrDefault(x => x.EmployeeId == employee.Id && x.FiscalYear == year - 1 && string.Equals(x.LeaveType, policy.LeaveType, StringComparison.Ordinal)) is { } previous)
        {
            carry = Math.Max(0m, Available(previous));
            if (policy.MaxCarryOver is { } cap)
            {
                carry = Math.Min(carry, cap);
            }

            carry = LmDecimal.Round2(carry);
        }

        var fte = policy.ProrateByFte ? FteRatio(employee) : 1m;
        var ledger = new LmAccrualLedger
        {
            EmployeeId = employee.Id,
            PolicyId = policy.Id,
            FiscalYear = year,
            Country = policy.Country,
            LeaveType = policy.LeaveType,
            UnitMode = policy.UnitMode,
            PriorYearCarryOver = carry,
            AnnualEntitlementTarget = LmDecimal.Round2(LmDecimal.Mul(policy.AnnualEntitlement, fte)),
            DeadlineAlertLevel = LmDeadlineAlertLevels.None,
        };
        Refresh(ledger, policy, today);
        return ledger;
    }

    /// <summary>Gets the balance still available: carry-over and accrual, less the curtailment, the leave taken, planned and waiting.</summary>
    /// <param name="ledger">The ledger.</param>
    /// <returns>The balance.</returns>
    public static decimal Available(LmAccrualLedger ledger)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        var credits = ledger.PriorYearCarryOver + ledger.AccruedYtd - ledger.CurtailmentReductionYtd;
        var debits = ledger.TakenYtd + ledger.PlannedApprovedFuture + ledger.PendingApprovalAmount;
        return LmDecimal.Round2(credits - debits);
    }

    /// <summary>Recomputes the projected balance, the carried over balance that expires, its deadline and the alert level.</summary>
    /// <param name="ledger">The ledger.</param>
    /// <param name="policy">The policy of the ledger, or null.</param>
    /// <param name="asOf">The day the alert is judged on.</param>
    public static void Refresh(LmAccrualLedger ledger, LmEntitlementPolicy? policy, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        ledger.ProjectedYearEndBalance = Available(ledger);
        if (ledger.PriorYearCarryOver <= 0m)
        {
            ledger.ExpiringCarryOverAmount = 0m;
            ledger.DeadlineAlertLevel = LmDeadlineAlertLevels.None;
            return;
        }

        var unconsumed = Math.Max(0m, ledger.PriorYearCarryOver - ledger.TakenYtd);
        ledger.ExpiringCarryOverAmount = LmDecimal.Round2(unconsumed);
        if (policy is { Inps18MonthAlertEnabled: true } && unconsumed > 0m)
        {
            var deadline = new DateOnly(ledger.FiscalYear + 1, ItalianDeadlineMonth, ItalianDeadlineDay);
            ledger.ExpirationDeadlineDate = deadline;
            ledger.DeadlineAlertLevel = Level(deadline.DayNumber - asOf.DayNumber, ItalianCriticalDays, ItalianWarningDays);
            return;
        }

        if (policy is { ExpirationMonths: { } months } && unconsumed > 0m)
        {
            var deadline = new DateOnly(ledger.FiscalYear, 1, 1).AddMonths(months).AddDays(-1);
            ledger.ExpirationDeadlineDate = deadline;
            ledger.DeadlineAlertLevel = Level(deadline.DayNumber - asOf.DayNumber, ExpirationCriticalDays, ExpirationWarningDays);
            return;
        }

        ledger.DeadlineAlertLevel = LmDeadlineAlertLevels.None;
    }

    private static string Level(int daysLeft, int critical, int warning) => daysLeft switch
    {
        < 0 => LmDeadlineAlertLevels.Expired,
        _ when daysLeft <= critical => LmDeadlineAlertLevels.Critical,
        _ when daysLeft <= warning => LmDeadlineAlertLevels.Warning,
        _ => LmDeadlineAlertLevels.None,
    };
}
