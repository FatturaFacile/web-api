// <copyright file="SubmitTimesheetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>
/// Handles <see cref="SubmitTimesheetCommand"/>: the labour cost uses the hourly cost of the employee (or the loaded cost
/// of the contract in force). Overtime is costed at the plain rate: the premium rules of the company are not modelled yet.
/// </summary>
/// <param name="timesheets">The timesheets.</param>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The employment contracts.</param>
/// <param name="views">The views.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitTimesheetCommandHandler(
    IRepository<Timesheet> timesheets,
    IRepository<Employee> employees,
    IRepository<EmploymentContract> contracts,
    TimesheetViews views,
    HrAudit audit,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitTimesheetCommand, TimesheetDto>
{
    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private const int NumberSuffixLength = 5;

    private const int NumberAttempts = 8;

    /// <inheritdoc/>
    public Task<TimesheetDto> Handle(SubmitTimesheetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal ContractCost(EmploymentContract contract) => contract.LoadedHourlyCost > 0m ? contract.LoadedHourlyCost : contract.HourlyRate;

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<TimesheetDto> HandleCoreAsync(SubmitTimesheetCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        var day = request.WorkDate.Value!.Value;
        var hourlyCost = await HourlyCostAsync(employee, day, cancellationToken).ConfigureAwait(false);
        var regular = request.RegularHours.Value!.Value;
        var overtime = request.OvertimeHours.Or(fallback: null) ?? 0m;
        var total = regular + overtime;
        var billable = request.BillableHours.Or(fallback: null) ?? 0m;
        var timesheet = new Timesheet
        {
            EmployeeId = employee.Id,
            ProjectId = request.ProjectId.Or(fallback: null),
            TaskId = request.TaskId.Or(fallback: null),
            CostCenterId = request.CostCenterId.Or(fallback: null) ?? employee.CostCenterId,
            TimesheetNumber = await NextNumberAsync(cancellationToken).ConfigureAwait(false),
            WorkDate = day,
            RegularHours = Money(regular),
            OvertimeHours = Money(overtime),
            TotalHours = Money(total),
            BillableHours = billable > 0m ? Money(billable) : Money(total),
            HourlyCostRate = Money(hourlyCost),
            TotalLaborCost = Money((regular * hourlyCost) + (overtime * hourlyCost)),
            Status = TimesheetStatuses.Submitted,
            Description = request.Description.Or(fallback: null),
        };
        await timesheets.AddAsync(timesheet, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            "HR_TIMESHEET_SUBMITTED",
            "hr_timesheet",
            timesheet.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["timesheet_number"] = timesheet.TimesheetNumber,
                ["work_date"] = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["total_hours"] = timesheet.TotalHours,
                ["total_labor_cost"] = timesheet.TotalLaborCost,
                ["status"] = timesheet.Status,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(timesheet, cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> HourlyCostAsync(Employee employee, DateOnly day, CancellationToken cancellationToken)
    {
        if (employee.HourlyCostRate > 0m)
        {
            return employee.HourlyCostRate;
        }

        var active = await contracts.ListAsync(x => x.EmployeeId == employee.Id && x.Status == "active", cancellationToken).ConfigureAwait(false);
        var contract = active.Where(x => x.StartDate <= day && (x.EndDate == null || x.EndDate >= day)).OrderByDescending(x => x.StartDate).FirstOrDefault();
        return contract is null ? 0m : ContractCost(contract);
    }

    private async Task<string> NextNumberAsync(CancellationToken cancellationToken)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"TS-{clock.GetUtcNow().UtcDateTime:yyyyMMdd}-");
        var number = prefix + RandomNumberGenerator.GetString(NumberAlphabet, NumberSuffixLength);
        for (var attempt = 1; attempt < NumberAttempts && await timesheets.AnyAsync(x => x.TimesheetNumber == number, cancellationToken).ConfigureAwait(false); attempt++)
        {
            number = prefix + RandomNumberGenerator.GetString(NumberAlphabet, NumberSuffixLength);
        }

        return number;
    }
}
