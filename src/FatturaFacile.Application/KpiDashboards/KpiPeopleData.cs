// <copyright file="KpiPeopleData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Employees, approved time and absences, read once per request.</summary>
/// <param name="employees">The employees.</param>
/// <param name="timesheets">The timesheets.</param>
/// <param name="leaves">The leave requests.</param>
/// <param name="leaveTypes">The leave types.</param>
public sealed class KpiPeopleData(
    IRepository<Employee> employees,
    IRepository<Timesheet> timesheets,
    IRepository<LeaveRequest> leaves,
    IRepository<LeaveType> leaveTypes)
{
    private static readonly string[] AbsenceCategories = ["sick", "accident"];

    private Task<IReadOnlyList<KpiPerson>>? _people;
    private Task<IReadOnlyList<KpiTime>>? _time;
    private Task<IReadOnlyList<KpiAbsence>>? _absences;

    /// <summary>The employees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every employee of the company.</returns>
    public Task<IReadOnlyList<KpiPerson>> PeopleAsync(CancellationToken cancellationToken) => _people ??= ReadPeopleAsync(cancellationToken);

    /// <summary>The approved timesheets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The timesheets.</returns>
    public Task<IReadOnlyList<KpiTime>> TimeAsync(CancellationToken cancellationToken) => _time ??= ReadTimeAsync(cancellationToken);

    /// <summary>The approved sick and accident leaves.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The absences.</returns>
    public Task<IReadOnlyList<KpiAbsence>> AbsencesAsync(CancellationToken cancellationToken) => _absences ??= ReadAbsencesAsync(cancellationToken);

    private async Task<IReadOnlyList<KpiPerson>> ReadPeopleAsync(CancellationToken cancellationToken)
    {
        var rows = await employees.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(e => new KpiPerson(
                e.Id, e.EmployeeNumber, e.FullName, e.LegalEntityId, e.CostCenterId, e.DepartmentId, e.TeamId, e.FteRatio, e.HireDate, e.TerminationDate, e.EmploymentStatus)),
        ];
    }

    private async Task<IReadOnlyList<KpiTime>> ReadTimeAsync(CancellationToken cancellationToken)
    {
        var people = (await PeopleAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var rows = await timesheets.ListAsync(t => t.Status == TimesheetStatuses.Approved, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(t =>
            {
                var person = people.GetValueOrDefault(t.EmployeeId);
                return new KpiTime(
                    t.Id,
                    t.TimesheetNumber,
                    t.EmployeeId,
                    person?.CompanyId,
                    t.CostCenterId,
                    person?.TeamId,
                    t.WorkDate,
                    t.RegularHours,
                    t.OvertimeHours,
                    t.BillableHours,
                    t.TotalHours,
                    t.HourlyCostRate,
                    t.TotalLaborCost);
            }),
        ];
    }

    private async Task<IReadOnlyList<KpiAbsence>> ReadAbsencesAsync(CancellationToken cancellationToken)
    {
        var people = (await PeopleAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var types = (await leaveTypes.ListAsync(t => AbsenceCategories.Contains(t.Category), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Category);
        var rows = await leaves.ListAsync(l => l.Status == LeaveRequestStatuses.Approved, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(l => types.ContainsKey(l.LeaveTypeId)).Select(l =>
            {
                var person = people.GetValueOrDefault(l.EmployeeId);
                return new KpiAbsence(l.Id, l.RequestNumber, l.EmployeeId, person?.CompanyId, person?.DepartmentId, types[l.LeaveTypeId], l.StartDate, l.EndDate, l.TotalHours);
            }),
        ];
    }
}
