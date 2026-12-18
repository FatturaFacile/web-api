// <copyright file="GetShiftBoardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="GetShiftBoardQuery"/>.</summary>
/// <param name="shifts">The shifts.</param>
/// <param name="types">The shift types.</param>
/// <param name="employees">The personnel records.</param>
/// <param name="needs">The staffing needs.</param>
/// <param name="calendar">The holiday calendar.</param>
/// <param name="checker">The working time rules checker.</param>
public sealed class GetShiftBoardQueryHandler(
    IRepository<Shift> shifts,
    IRepository<ShiftType> types,
    IRepository<HrEmployeeRecord> employees,
    IRepository<StaffingNeed> needs,
    ShiftCalendar calendar,
    ShiftRuleChecker checker) : IRequestHandler<GetShiftBoardQuery, ShiftBoardDto>
{
    /// <inheritdoc/>
    public Task<ShiftBoardDto> Handle(GetShiftBoardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DayKind(DateOnly day, IReadOnlyDictionary<DateOnly, string> holidays) => day switch
    {
        _ when holidays.ContainsKey(day) => StaffingDayKinds.Holiday,
        { DayOfWeek: DayOfWeek.Saturday or DayOfWeek.Sunday } => StaffingDayKinds.Weekend,
        _ => StaffingDayKinds.Weekday,
    };

    private static List<ShiftCoverageDto> Coverage(IReadOnlyList<ShiftBoardDayDto> days, IReadOnlyList<Shift> planned, IReadOnlyList<StaffingNeed> staffing)
    {
        var coverage = new List<ShiftCoverageDto>();
        foreach (var day in days)
        {
            var date = day.Date;
            foreach (var need in staffing.Where(x => string.Equals(x.DayKind, day.DayKind, StringComparison.Ordinal) && x.ValidFrom <= date && (x.ValidTo == null || x.ValidTo >= date)))
            {
                var assigned = planned.Count(x => x.WorkDate == date && x.DepartmentId == need.DepartmentId && x.ShiftTypeId == need.ShiftTypeId);
                coverage.Add(new ShiftCoverageDto
                {
                    Date = date,
                    DepartmentId = need.DepartmentId,
                    ShiftTypeId = need.ShiftTypeId,
                    Required = need.RequiredCount,
                    Assigned = assigned,
                    Gap = Math.Max(0, need.RequiredCount - assigned),
                });
            }
        }

        return coverage;
    }

    private async Task<ShiftBoardDto> HandleCoreAsync(GetShiftBoardQuery request, CancellationToken cancellationToken)
    {
        var (from, to, departmentId) = (request.From!.Value, request.To!.Value, request.DepartmentId);
        var holidays = await calendar.HolidaysAsync(request.Canton, from, to, cancellationToken).ConfigureAwait(false);
        var days = new List<ShiftBoardDayDto>();
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            days.Add(new ShiftBoardDayDto { Date = day, DayKind = DayKind(day, holidays), Holiday = holidays.GetValueOrDefault(day) });
        }

        var planned = await shifts.ListAsync(x => x.WorkDate >= from && x.WorkDate <= to && (departmentId == null || x.DepartmentId == departmentId), cancellationToken).ConfigureAwait(false);
        var plannedIds = planned.Select(x => x.EmployeeId).Distinct().ToList();
        var people = await employees.ListAsync(x => plannedIds.Contains(x.Id) || (departmentId != null && x.DepartmentId == departmentId), cancellationToken).ConfigureAwait(false);
        var kinds = (await types.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var staffing = await needs.ListAsync(x => departmentId == null || x.DepartmentId == departmentId, cancellationToken).ConfigureAwait(false);
        var rows = people.OrderBy(x => x.FullName, StringComparer.Ordinal).ThenBy(x => x.Id).Select(person => new ShiftBoardRowDto
        {
            EmployeeId = person.Id,
            EmployeeName = person.FullName,
            DepartmentId = person.DepartmentId,
            Shifts = [.. planned.Where(x => x.EmployeeId == person.Id).OrderBy(x => x.WorkDate).ThenBy(x => x.StartsAt).ThenBy(x => x.Id).Select(x => ShiftViews.Cell(x, kinds.GetValueOrDefault(x.ShiftTypeId)))],
        });
        return new ShiftBoardDto
        {
            From = from,
            To = to,
            Days = days,
            Rows = [.. rows],
            Coverage = Coverage(days, planned, staffing),
            Violations = await checker.CheckAsync(from, to, departmentId, cancellationToken).ConfigureAwait(false),
        };
    }
}
