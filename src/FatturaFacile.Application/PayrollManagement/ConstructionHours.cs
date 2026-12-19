// <copyright file="ConstructionHours.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Works out the hours balance of the employees of a construction agreement over an accounting year.</summary>
/// <param name="parameters">The construction parameters.</param>
/// <param name="calendar">The planned months.</param>
/// <param name="records">The daily time records.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="employees">The employees.</param>
public sealed class ConstructionHours(
    IRepository<PayrollConstructionParameter> parameters,
    IRepository<PayrollWorkCalendarMonth> calendar,
    IRepository<DailyTimeRecord> records,
    IRepository<PayrollEmployeeProfile> profiles,
    PayrollEmployees employees)
{
    private const decimal MonthsPerYear = 12m;
    private const decimal MinutesPerHour = 60m;

    /// <summary>Gives the constant monthly wage of an hourly wage.</summary>
    /// <param name="hourlyWage">The hourly wage.</param>
    /// <param name="annualHours">The annual hours.</param>
    /// <returns>The monthly wage.</returns>
    public static decimal MonthlyWage(decimal hourlyWage, decimal annualHours) => hourlyWage * annualHours / MonthsPerYear;

    /// <summary>Works out the balance of one employee, or the planned hours alone when there is no employee.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="agreementCode">The agreement.</param>
    /// <param name="accountingYear">The accounting year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public async Task<ConstructionHoursDto> BalanceAsync(Guid? employeeId, string agreementCode, int accountingYear, CancellationToken cancellationToken)
    {
        var (annualHours, startMonth) = await ParametersAsync(agreementCode, accountingYear, cancellationToken).ConfigureAwait(false);
        var start = new DateOnly(accountingYear, startMonth, 1);
        var end = start.AddYears(1).AddDays(-1);
        var months = await calendar.ListAsync(m => m.AgreementCode == agreementCode, cancellationToken).ConfigureAwait(false);
        var planned = months.Where(m => Index(m.Year, m.Month) >= Index(start.Year, start.Month) && Index(m.Year, m.Month) <= Index(end.Year, end.Month)).Sum(m => m.PlannedHours);
        var worked = 0m;
        var wage = 0m;
        string? name = null;
        if (employeeId is { } id)
        {
            var employee = await employees.RequireAsync(id, cancellationToken).ConfigureAwait(false);
            name = employee.FullName;
            if (employee.UserId is { } userId)
            {
                var days = await records.ListAsync(r => r.UserId == userId && r.WorkDate >= start && r.WorkDate <= end, cancellationToken).ConfigureAwait(false);
                worked = days.Sum(r => r.WorkedMinutes) / MinutesPerHour;
            }

            wage = (await profiles.ListAsync(p => p.EmployeeId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.HourlyWage ?? 0m;
        }

        return new ConstructionHoursDto
        {
            AgreementCode = agreementCode,
            AccountingYear = accountingYear,
            PeriodStart = start,
            PeriodEnd = end,
            AnnualHours = FrontierDecimals.Money(annualHours),
            AccountingYearStartMonth = startMonth,
            EmployeeId = employeeId,
            EmployeeName = name,
            PlannedHours = FrontierDecimals.Money(planned),
            WorkedHours = FrontierDecimals.Money(worked),
            BalanceHours = FrontierDecimals.Money(worked - planned),
            HourlyWage = FrontierDecimals.Money(wage),
            ConstantMonthlyWage = FrontierDecimals.Money(MonthlyWage(wage, annualHours)),
        };
    }

    /// <summary>Lists the balance of every employee that has an hourly wage.</summary>
    /// <param name="agreementCode">The agreement.</param>
    /// <param name="accountingYear">The accounting year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances, by employee name.</returns>
    public async Task<IReadOnlyList<ConstructionHoursDto>> ForPaidByTheHourAsync(string agreementCode, int accountingYear, CancellationToken cancellationToken)
    {
        var ids = (await profiles.ListAsync(p => p.HourlyWage != null && p.HourlyWage > 0m, cancellationToken).ConfigureAwait(false)).Select(p => p.EmployeeId).Distinct().ToList();
        var known = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var rows = new List<ConstructionHoursDto>();
        foreach (var id in known.Keys)
        {
            rows.Add(await BalanceAsync(id, agreementCode, accountingYear, cancellationToken).ConfigureAwait(false));
        }

        return [.. rows.OrderBy(r => r.EmployeeName, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>Finds the annual hours and the first month of the accounting year valid at the end of the calendar year.</summary>
    /// <param name="agreementCode">The agreement.</param>
    /// <param name="accountingYear">The accounting year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The annual hours and the first month.</returns>
    public async Task<(decimal AnnualHours, int StartMonth)> ParametersAsync(string agreementCode, int accountingYear, CancellationToken cancellationToken)
    {
        var limit = new DateOnly(accountingYear, 12, 31);
        var rows = await parameters.ListAsync(p => p.AgreementCode == agreementCode && p.ValidFrom <= limit, cancellationToken).ConfigureAwait(false);
        var latest = rows.OrderByDescending(p => p.ValidFrom).ThenBy(p => p.TenantId is null).FirstOrDefault();
        return latest is null
            ? (PayrollConstructionParameter.DefaultAnnualHours, PayrollConstructionParameter.DefaultStartMonth)
            : (latest.AnnualHours, latest.AccountingYearStartMonth);
    }

    private static int Index(int year, int month) => (year * 12) + month;
}
