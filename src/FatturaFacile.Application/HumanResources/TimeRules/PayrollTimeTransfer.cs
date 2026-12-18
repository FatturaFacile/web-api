// <copyright file="PayrollTimeTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>
/// Works out the variable payroll inputs of a month from the working time of every employee linked to a user: the hours of
/// hourly paid employees, the overtime at 125 percent, the 25 percent night supplement of occasional night workers (regular
/// night workers get compensatory rest instead) and the 50 percent Sunday and public holiday supplement. It is idempotent:
/// running it again overwrites the inputs of the same employee, month and wage type. The month does not have to be closed.
/// </summary>
/// <param name="employees">The personnel records.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="inputs">The payroll inputs.</param>
/// <param name="calculator">The working time calculator.</param>
/// <param name="overtime">The overtime calculator.</param>
/// <param name="night">The night work compensation.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayrollTimeTransfer(
    IRepository<HrEmployeeRecord> employees,
    IRepository<EmploymentContract> contracts,
    IRepository<PayrollTimeInput> inputs,
    TimeReportCalculator calculator,
    OvertimeCalculator overtime,
    NightWorkCompensation night,
    IUnitOfWork unitOfWork)
{
    private const decimal FallbackHourlyRate = 35m;
    private const decimal FallbackWeeklyHours = 42m;
    private const int WeeksPerYear = 52;

    /// <summary>Transfers the working time of a month.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was done.</returns>
    public async Task<PayrollTransferDto> TransferAsync(int year, int month, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var staff = await employees.ListAsync(x => x.UserId != null, cancellationToken).ConfigureAwait(false);
        var activeContracts = (await contracts.ListAsync(x => x.IsActive, cancellationToken).ConfigureAwait(false))
            .Where(x => string.Equals(x.Status, "active", StringComparison.Ordinal))
            .GroupBy(x => x.EmployeeId)
            .ToDictionary(x => x.Key, x => x.OrderByDescending(c => c.StartDate).First());
        var stored = (await inputs.ListAsync(x => x.Year == year && x.Month == month, cancellationToken).ConfigureAwait(false)).ToList();
        var items = new List<PayrollTransferItemDto>();
        var upserted = 0;
        var nightCredits = 0;
        foreach (var employee in staff)
        {
            var userId = employee.UserId!.Value;
            var contract = activeContracts.GetValueOrDefault(employee.Id);
            var report = await calculator.EvaluateAsync(userId, from, to, cancellationToken).ConfigureAwait(false);
            var worked = report.WorkedMinutes;
            var nightMinutes = report.Days.Sum(x => x.NightMinutes);
            var evaluation = await night.EvaluatePeriodAsync(userId, to, nightMinutes, cancellationToken).ConfigureAwait(false);
            if (evaluation.IsRegularNightWorker && evaluation.TimeCompensationMinutes > 0)
            {
                nightCredits++;
            }

            var rate = HourlyRate(employee, contract);
            var target = new Target(employee.Id, year, month);
            var written = new List<PayrollTimeInput>();
            if (IsHourlyPaid(employee, contract) && worked > 0)
            {
                written.Add(await UpsertAsync(stored, target, new Amounts(PayrollWageTypes.Hourly, worked, rate, "HOURLY: Worked hours transferred from time tracking"), cancellationToken).ConfigureAwait(false));
            }

            var overtimeMinutes = OvertimeMinutes(await overtime.CalculateAsync(userId, from, to, cancellationToken).ConfigureAwait(false), report);
            if (overtimeMinutes > 0)
            {
                written.Add(await UpsertAsync(stored, target, new Amounts(PayrollWageTypes.Overtime125, overtimeMinutes, Round(rate * 1.25m, 4), "OVERTIME_125: Overtime hours (125%) transferred from time tracking"), cancellationToken).ConfigureAwait(false));
            }

            if (nightMinutes > 0 && !evaluation.IsRegularNightWorker)
            {
                written.Add(await UpsertAsync(stored, target, new Amounts(PayrollWageTypes.Night125, nightMinutes, Round(rate * 0.25m, 4), "NIGHT_125: ArG Art. 17b al. 1 occasional night work 25% cash supplement"), cancellationToken).ConfigureAwait(false));
            }
            else if (evaluation.IsRegularNightWorker && stored.Find(x => x.EmployeeId == employee.Id && string.Equals(x.WageTypeCode, PayrollWageTypes.Night125, StringComparison.Ordinal)) is { } obsolete)
            {
                inputs.Remove(obsolete);
                _ = stored.Remove(obsolete);
            }

            var holidayMinutes = report.Days.Where(x => x.WorkedMinutes > 0 && (x.SundayWork || x.Absence is not null)).Sum(x => x.WorkedMinutes);
            if (holidayMinutes > 0)
            {
                written.Add(await UpsertAsync(stored, target, new Amounts(PayrollWageTypes.Sunday150, holidayMinutes, Round(rate * 0.5m, 4), "SUNDAY_150: Sunday / Public holiday 50% supplement"), cancellationToken).ConfigureAwait(false));
            }

            upserted += written.Count;
            if (worked > 0 || nightMinutes > 0 || overtimeMinutes > 0 || holidayMinutes > 0)
            {
                items.Add(new PayrollTransferItemDto(
                    employee.Id,
                    userId,
                    worked,
                    overtimeMinutes,
                    nightMinutes,
                    holidayMinutes,
                    evaluation,
                    [.. written.Select(x => new PayrollTimeInputDto(x.Id, x.WageTypeCode, x.Quantity, x.Rate, x.Amount, x.Note))]));
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PayrollTransferDto(year, month, items.Count, upserted, nightCredits, items);
    }

    private static decimal Round(decimal value, int decimals) => decimal.Round(value, decimals, MidpointRounding.AwayFromZero);

    private static bool IsHourlyPaid(HrEmployeeRecord employee, EmploymentContract? contract) =>
        string.Equals(employee.EmploymentType, "hourly", StringComparison.OrdinalIgnoreCase)
        || string.Equals(contract?.ContractType, "hourly", StringComparison.OrdinalIgnoreCase)
        || (contract?.HourlyRate > 0 && employee.BaseAnnualSalary <= 0);

    private static decimal HourlyRate(HrEmployeeRecord employee, EmploymentContract? contract)
    {
        if (contract?.HourlyRate > 0)
        {
            return Round(contract.HourlyRate, 4);
        }

        if (employee.HourlyCostRate > 0)
        {
            return Round(employee.HourlyCostRate, 4);
        }

        var annual = employee.BaseAnnualSalary > 0 ? employee.BaseAnnualSalary : contract?.BaseAnnualSalary ?? 0m;
        var weekly = contract?.WeeklyHours > 0 ? contract.WeeklyHours : FallbackWeeklyHours;
        return annual > 0 ? Round(annual / (weekly * WeeksPerYear), 4) : FallbackHourlyRate;
    }

    private static int OvertimeMinutes(OvertimeDto overtime, WorkingTimeReport report)
    {
        var dailyExcess = report.Days.Where(x => x.TargetMinutes > 0 && x.WorkedMinutes > x.TargetMinutes).Sum(x => x.WorkedMinutes - x.TargetMinutes);
        var statutory = report.StatutoryOvertimeMinutes > 0 ? report.StatutoryOvertimeMinutes : dailyExcess;
        return overtime.Totals.Count > 0 ? overtime.Totals.Sum(x => x.Minutes) : statutory;
    }

    private static void Fill(PayrollTimeInput input, decimal hours, Amounts amounts, decimal amount)
    {
        input.Quantity = hours;
        input.Rate = amounts.Rate;
        input.Amount = amount;
        input.Note = amounts.Note;
    }

    private async Task<PayrollTimeInput> UpsertAsync(List<PayrollTimeInput> stored, Target target, Amounts amounts, CancellationToken cancellationToken)
    {
        var hours = Round(amounts.Minutes / 60m, 4);
        var amount = Round(hours * amounts.Rate, 2);
        var input = stored.Find(x => x.EmployeeId == target.EmployeeId && string.Equals(x.WageTypeCode, amounts.WageType, StringComparison.Ordinal));
        if (input is null)
        {
            input = new PayrollTimeInput { EmployeeId = target.EmployeeId, Year = target.Year, Month = target.Month, WageTypeCode = amounts.WageType };
            Fill(input, hours, amounts, amount);
            await inputs.AddAsync(input, cancellationToken).ConfigureAwait(false);
            stored.Add(input);
            return input;
        }

        Fill(input, hours, amounts, amount);
        inputs.Update(input);
        return input;
    }

    private sealed record Target(Guid EmployeeId, int Year, int Month);

    private sealed record Amounts(string WageType, int Minutes, decimal Rate, string Note);
}
