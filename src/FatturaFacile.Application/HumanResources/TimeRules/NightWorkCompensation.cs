// <copyright file="NightWorkCompensation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>
/// Evaluates the night work compensation (ArG Art. 17b): an employee with 25 or more days of night work in a year, or flagged as
/// regular night worker in the time profile, earns 10 percent of the night minutes as compensatory rest; anybody else gets a
/// 25 percent cash supplement.
/// </summary>
/// <param name="balances">The balances.</param>
/// <param name="profiles">The time profiles.</param>
/// <param name="employees">The personnel records.</param>
/// <param name="calculator">The working time calculator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NightWorkCompensation(
    IRepository<NightCompensationBalance> balances,
    IRepository<TimeProfile> profiles,
    IRepository<HrEmployeeRecord> employees,
    TimeReportCalculator calculator,
    IUnitOfWork unitOfWork)
{
    /// <summary>The days with night work from which the work is regular.</summary>
    public const int RegularNightShiftsThreshold = 25;

    /// <summary>The compensatory rest of regular night work, in percent of the night minutes.</summary>
    public const int TimeCompensationPercent = 10;

    /// <summary>The cash supplement of occasional night work, in percent of the night minutes.</summary>
    public const int CashSupplementPercent = 25;

    /// <summary>Evaluates the year of a user up to a day from the recorded working time and stores the balance.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="upTo">The last day to evaluate, or null for the end of the year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored balance.</returns>
    public async Task<NightCompensationBalance> EvaluateYearToDateAsync(Guid userId, int year, DateOnly? upTo, CancellationToken cancellationToken)
    {
        var report = await calculator.EvaluateAsync(userId, new DateOnly(year, 1, 1), upTo ?? new DateOnly(year, 12, 31), cancellationToken).ConfigureAwait(false);
        var shifts = report.Days.Count(x => x.NightMinutes > 0);
        var nightMinutes = report.Days.Sum(x => x.NightMinutes);
        var flagged = (await profiles.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.IsRegularNightWorker ?? false;
        var employeeId = (await employees.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.Id;
        var existing = (await balances.ListAsync(x => x.UserId == userId && x.Year == year, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var regular = flagged || existing?.IsRegularNightWorker == true || shifts >= RegularNightShiftsThreshold;
        var accrued = regular ? RoundedShare(nightMinutes, TimeCompensationPercent) : 0;
        var taken = existing?.TakenRestMinutes ?? 0;
        var balance = existing ?? new NightCompensationBalance { UserId = userId, Year = year };
        balance.EmployeeId = employeeId;
        balance.YtdNightShifts = shifts;
        balance.IsRegularNightWorker = regular;
        balance.TotalNightMinutes = nightMinutes;
        balance.AccruedRestMinutes = accrued;
        balance.TakenRestMinutes = taken;
        balance.RemainingRestMinutes = accrued - taken;
        balance.CashSupplementMinutes = regular ? 0 : RoundedShare(nightMinutes, CashSupplementPercent);
        balance.CompensationMode = regular ? NightCompensationModes.Time10Percent : NightCompensationModes.Cash25Percent;
        if (existing is null)
        {
            await balances.AddAsync(balance, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            balances.Update(balance);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return balance;
    }

    /// <summary>Evaluates the compensation of the night minutes of a period.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="to">The last day of the period; its year is evaluated up to it.</param>
    /// <param name="periodNightMinutes">The night minutes of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compensation.</returns>
    public async Task<NightCompensationDto> EvaluatePeriodAsync(Guid userId, DateOnly to, int periodNightMinutes, CancellationToken cancellationToken)
    {
        var balance = await EvaluateYearToDateAsync(userId, to.Year, to, cancellationToken).ConfigureAwait(false);
        return new NightCompensationDto(
            to.Year,
            balance.YtdNightShifts,
            balance.IsRegularNightWorker,
            balance.CompensationMode,
            periodNightMinutes,
            balance.IsRegularNightWorker ? RoundedShare(periodNightMinutes, TimeCompensationPercent) : 0,
            balance.IsRegularNightWorker ? 0 : RoundedShare(periodNightMinutes, CashSupplementPercent),
            balance.AccruedRestMinutes,
            balance.TakenRestMinutes,
            balance.RemainingRestMinutes);
    }

    private static int RoundedShare(int minutes, int percent) => ((minutes * percent * 2) + 100) / 200;
}
