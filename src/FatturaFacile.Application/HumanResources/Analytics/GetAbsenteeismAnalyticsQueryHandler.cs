// <copyright file="GetAbsenteeismAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Handles <see cref="GetAbsenteeismAnalyticsQuery"/>.</summary>
/// <param name="roster">The people and the departments.</param>
/// <param name="requests">The leave requests.</param>
/// <param name="leaveTypes">The leave types.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAbsenteeismAnalyticsQueryHandler(HrAnalyticsRoster roster, IRepository<LeaveRequest> requests, IRepository<LeaveType> leaveTypes, TimeProvider clock)
    : IRequestHandler<GetAbsenteeismAnalyticsQuery, AbsenteeismAnalyticsDto>
{
    private const string Other = "other";
    private static readonly string[] PlannedCategories = ["vacation", "rol", "study"];

    /// <inheritdoc/>
    public Task<AbsenteeismAnalyticsDto> Handle(GetAbsenteeismAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private async Task<AbsenteeismAnalyticsDto> HandleCoreAsync(HrAnalyticsFilter filter, CancellationToken cancellationToken)
    {
        var (from, to) = HrAnalyticsCalendar.RangeOf(filter, HrAnalyticsCalendar.Today(clock));
        var employees = await roster.EmployeesAsync(cancellationToken).ConfigureAwait(false);
        var names = await roster.DepartmentNamesAsync(cancellationToken).ConfigureAwait(false);
        var categories = (await leaveTypes.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Category);
        var departmentOf = employees.ToDictionary(x => x.Id, x => x.DepartmentId ?? Guid.Empty);
        var scheduled = new Dictionary<Guid, int>();
        foreach (var employee in employees)
        {
            var start = employee.HireDate > from ? employee.HireDate : from;
            var end = employee.TerminationDate is { } left && left < to ? left : to;
            var days = end < start ? 0 : HrAnalyticsCalendar.Weekdays(start, end);
            var key = employee.DepartmentId ?? Guid.Empty;
            scheduled[key] = scheduled.GetValueOrDefault(key) + days;
        }

        var approved = await requests.ListAsync(x => x.Status == LeaveRequestStatuses.Approved && x.StartDate <= to && x.EndDate >= from, cancellationToken).ConfigureAwait(false);
        var byCategory = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var absenceByDepartment = new Dictionary<Guid, decimal>();
        foreach (var request in approved)
        {
            var length = Math.Max(1, request.EndDate.DayNumber - request.StartDate.DayNumber + 1);
            var overlapStart = request.StartDate > from ? request.StartDate : from;
            var overlapEnd = request.EndDate < to ? request.EndDate : to;
            var overlap = Math.Abs(overlapEnd.DayNumber - overlapStart.DayNumber) + 1;
            var days = request.TotalDays * Math.Min(1m, (decimal)overlap / length);
            var category = categories.GetValueOrDefault(request.LeaveTypeId) ?? Other;
            byCategory[category] = byCategory.GetValueOrDefault(category) + days;
            if (!PlannedCategories.Contains(category, StringComparer.Ordinal))
            {
                var department = departmentOf.GetValueOrDefault(request.EmployeeId);
                absenceByDepartment[department] = absenceByDepartment.GetValueOrDefault(department) + days;
            }
        }

        var scheduledDays = scheduled.Values.Sum();
        var absence = byCategory.Where(x => !PlannedCategories.Contains(x.Key, StringComparer.Ordinal)).Sum(x => x.Value);
        var planned = byCategory.Where(x => PlannedCategories.Contains(x.Key, StringComparer.Ordinal)).Sum(x => x.Value);
        return new AbsenteeismAnalyticsDto
        {
            From = from,
            To = to,
            ScheduledDays = scheduledDays,
            AbsenceDays = HrAnalyticsCalendar.Round(absence),
            PlannedLeaveDays = HrAnalyticsCalendar.Round(planned),
            AbsenteeismRate = HrAnalyticsCalendar.Rate(absence, scheduledDays),
            TotalLeaveRate = HrAnalyticsCalendar.Rate(byCategory.Values.Sum(), scheduledDays),
            ByCategory =
            [
                .. byCategory
                    .Select(x => new AbsenteeismCategoryDto { Category = x.Key, Planned = PlannedCategories.Contains(x.Key, StringComparer.Ordinal), Days = HrAnalyticsCalendar.Round(x.Value) })
                    .OrderByDescending(x => x.Days).ThenBy(x => x.Category, StringComparer.Ordinal),
            ],
            ByDepartment =
            [
                .. scheduled.OrderBy(x => x.Key)
                    .Select(x => new AbsenteeismDepartmentDto
                    {
                        DepartmentId = x.Key == Guid.Empty ? null : x.Key,
                        DepartmentName = names.GetValueOrDefault(x.Key),
                        AbsenceDays = HrAnalyticsCalendar.Round(absenceByDepartment.GetValueOrDefault(x.Key)),
                        ScheduledDays = x.Value,
                        AbsenteeismRate = HrAnalyticsCalendar.Rate(absenceByDepartment.GetValueOrDefault(x.Key), x.Value),
                    }),
            ],
        };
    }
}
