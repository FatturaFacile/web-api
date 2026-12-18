// <copyright file="AttendanceSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>The figures the widgets and the time bank page show next to the balances: the meal vouchers of a month and the telework quota of the year.</summary>
/// <param name="sheets">The timesheets.</param>
/// <param name="clock">The clock.</param>
public sealed class AttendanceSummary(IRepository<AttTimesheet> sheets, TimeProvider clock)
{
    private const decimal Warning = 0.8m;
    private const int Decimals = 2;

    /// <summary>Counts the meal vouchers of a month.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days that earned a voucher.</returns>
    public Task<int> MealVouchersAsync(Guid userId, int year, int month, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        return sheets.CountAsync(s => s.UserId == userId && s.WorkDate >= from && s.WorkDate <= to && s.MealVoucherEligible, cancellationToken);
    }

    /// <summary>Counts the meal vouchers of the current month.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days that earned a voucher.</returns>
    public Task<int> MealVouchersThisMonthAsync(Guid userId, CancellationToken cancellationToken)
    {
        var today = TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);
        return MealVouchersAsync(userId, today.Year, today.Month, cancellationToken);
    }

    /// <summary>Shows the telework quota of the year of an employee.</summary>
    /// <param name="rules">The rules of the employee.</param>
    /// <param name="ledger">The balances, which carry the counters.</param>
    /// <returns>The quota.</returns>
    public AttTeleworkDto Telework(AttEmployeeRules rules, AttTimeBankLedger ledger)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(ledger);
        var maximum = rules.Extras.TeleworkMaxPercentage;
        return new AttTeleworkDto
        {
            Applicable = rules.Extras.IsCrossBorderCommuter,
            TeleworkDays = ledger.TeleworkDaysYtd,
            WorkingDays = ledger.TotalWorkingDaysYtd,
            Percentage = (double)ledger.TeleworkPercentageYtd,
            MaximumPercentage = (double)maximum,
            WarningPercentage = (double)Math.Round(maximum * Warning, Decimals, MidpointRounding.AwayFromZero),
            Year = TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime).Year,
        };
    }
}
