// <copyright file="GetAbsencePlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="GetAbsencePlanQuery"/>.</summary>
/// <param name="employees">The personnel records.</param>
/// <param name="leave">The leave requests.</param>
/// <param name="leaveTypes">The leave types.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="shiftTypes">The shift types.</param>
public sealed class GetAbsencePlanQueryHandler(
    IRepository<HrEmployeeRecord> employees,
    IRepository<LeaveRequest> leave,
    IRepository<LeaveType> leaveTypes,
    IRepository<Shift> shifts,
    IRepository<ShiftType> shiftTypes) : IRequestHandler<GetAbsencePlanQuery, IReadOnlyList<AbsencePlanEntryDto>>
{
    private const string LeaveSource = "leave";

    private const string ShiftSource = "shift";

    /// <inheritdoc/>
    public Task<IReadOnlyList<AbsencePlanEntryDto>> Handle(GetAbsencePlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AbsencePlanEntryDto>> HandleCoreAsync(GetAbsencePlanQuery request, CancellationToken cancellationToken)
    {
        var (from, to, departmentId) = (request.From!.Value, request.To!.Value, request.DepartmentId);
        var names = (await employees.ListAsync(x => departmentId == null || x.DepartmentId == departmentId, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);
        var ids = names.Keys.ToList();
        var entries = new List<AbsencePlanEntryDto>();
        var approved = await leave.ListAsync(x => ids.Contains(x.EmployeeId) && x.Status == LeaveRequestStatuses.Approved && x.EndDate >= from && x.StartDate <= to, cancellationToken).ConfigureAwait(false);
        var kinds = (await leaveTypes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        foreach (var absence in approved)
        {
            var type = kinds.GetValueOrDefault(absence.LeaveTypeId);
            var last = absence.EndDate < to ? absence.EndDate : to;
            for (var day = absence.StartDate > from ? absence.StartDate : from; day <= last; day = day.AddDays(1))
            {
                entries.Add(new AbsencePlanEntryDto
                {
                    EmployeeId = absence.EmployeeId,
                    EmployeeName = names[absence.EmployeeId],
                    Date = day,
                    Type = type?.Category ?? string.Empty,
                    IsPaid = type?.IsPaid ?? false,
                    Source = LeaveSource,
                });
            }
        }

        var absences = (await shiftTypes.ListAsync(x => x.Category == ShiftCategories.Absence, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var published = await shifts.ListAsync(x => x.Status == ShiftStatuses.Published && x.WorkDate >= from && x.WorkDate <= to && ids.Contains(x.EmployeeId), cancellationToken).ConfigureAwait(false);
        entries.AddRange(published.Where(x => absences.ContainsKey(x.ShiftTypeId)).Select(shift => new AbsencePlanEntryDto
        {
            EmployeeId = shift.EmployeeId,
            EmployeeName = names[shift.EmployeeId],
            Date = shift.WorkDate,
            Type = absences[shift.ShiftTypeId].Code,
            IsPaid = absences[shift.ShiftTypeId].IsPaidAbsence,
            Source = ShiftSource,
        }));
        return [.. entries.OrderBy(x => x.Date).ThenBy(x => x.EmployeeName, StringComparer.Ordinal).ThenBy(x => x.Source, StringComparer.Ordinal)];
    }
}
