// <copyright file="GetDepartmentCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="GetDepartmentCalendarQuery"/>. The absences are the pending and approved leave requests of human resources
/// (table hr_leave_requests); the holidays come from <see cref="LmHolidayMap"/>.
/// </summary>
/// <param name="employees">The employees.</param>
/// <param name="departments">The departments.</param>
/// <param name="requests">The leave requests.</param>
/// <param name="types">The leave types.</param>
/// <param name="thresholds">The staffing thresholds.</param>
/// <param name="holidays">The holiday map.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDepartmentCalendarQueryHandler(
    IRepository<Employee> employees,
    IRepository<Department> departments,
    IRepository<LeaveRequest> requests,
    IRepository<LeaveType> types,
    IRepository<LmStaffingThreshold> thresholds,
    LmHolidayMap holidays,
    TimeProvider clock)
    : IRequestHandler<GetDepartmentCalendarQuery, LmGanttDto>
{
    /// <inheritdoc/>
    public Task<LmGanttDto> Handle(GetDepartmentCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmGanttDto> HandleCoreAsync(GetDepartmentCalendarQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var from = LmDates.TryParse(request.From, out var sentFrom) ? sentFrom : new DateOnly(today.Year, today.Month, 1);
        var to = LmDates.TryParse(request.To, out var sentTo) ? sentTo : new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
        if (to < from || to.DayNumber - from.DayNumber > GetDepartmentCalendarQueryValidator.MaxPeriodDays)
        {
            throw LmErrors.PeriodInvalid();
        }

        var country = string.IsNullOrEmpty(request.Country) ? LmCountries.Switzerland : request.Country.ToUpperInvariant();
        var canton = string.IsNullOrEmpty(request.CantonOrProvinceCode) ? null : request.CantonOrProvinceCode;
        var departmentId = request.DepartmentId;
        var people = (await employees.ListAsync(
            x => x.EmploymentStatus != EmploymentStatuses.Terminated && (departmentId == null || x.DepartmentId == departmentId),
            cancellationToken).ConfigureAwait(false)).OrderBy(x => x.FullName, StringComparer.Ordinal).ThenBy(x => x.Id).ToList();
        Guid[] ids = [.. people.Select(x => x.Id)];
        string[] occupying = [LeaveRequestStatuses.Pending, LeaveRequestStatuses.Approved];
        var found = (await requests.ListAsync(
            x => ids.Contains(x.EmployeeId) && occupying.Contains(x.Status) && x.StartDate <= to && x.EndDate >= from,
            cancellationToken).ConfigureAwait(false)).OrderBy(x => x.StartDate).ThenBy(x => x.RequestNumber, StringComparer.Ordinal).ToList();
        Guid[] typeIds = [.. found.Select(x => x.LeaveTypeId).Distinct()];
        var typeById = (await types.ListAsync(x => typeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        Guid[] departmentIds = [.. people.Where(x => x.DepartmentId is not null).Select(x => x.DepartmentId!.Value).Distinct()];
        var departmentById = (await departments.ListAsync(x => departmentIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var threshold = departmentId is { } scoped
            ? (await thresholds.ListAsync(x => x.DepartmentId == scoped && x.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            : null;
        var holidayByDay = await holidays.ForPeriodAsync(from, to, country, canton, cancellationToken).ConfigureAwait(false);

        var headcount = people.Count;
        var effectiveMin = threshold is not null && headcount > 0
            ? Math.Max(threshold.MinPresentCount, (int)Math.Ceiling(headcount * (double)threshold.MinPresentPercent / 100.0))
            : 0;
        List<LmGanttDayDto> days = [];
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            var key = LmDates.Text(day);
            var absent = found.Count(x => x.StartDate <= day && x.EndDate >= day);
            var present = Math.Max(0, headcount - absent);
            var weekend = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var holiday = holidayByDay.GetValueOrDefault(key);
            days.Add(new LmGanttDayDto
            {
                Date = key,
                Weekday = day.DayOfWeek.ToString()[..3],
                IsWeekend = weekend,
                Holiday = holiday,
                AbsentCount = absent,
                PresentCount = present,
                RequiredMin = effectiveMin,
                ThresholdBreached = !weekend && holiday is null && effectiveMin > 0 && present < effectiveMin,
            });
        }

        var byEmployee = found.ToLookup(x => x.EmployeeId);
        return new LmGanttDto
        {
            From = LmDates.Text(from),
            To = LmDates.Text(to),
            DepartmentId = departmentId,
            Country = country,
            CantonOrProvinceCode = canton,
            TotalEmployees = headcount,
            Threshold = threshold is null
                ? null
                : new LmGanttThresholdDto
                {
                    MinPresentCount = threshold.MinPresentCount,
                    MinPresentPercent = threshold.MinPresentPercent,
                    EffectiveMinRequired = effectiveMin,
                    EnforceHardBlock = threshold.EnforceHardBlock,
                },
            Days = days,
            Employees =
            [
                .. people.Select(person => new LmGanttEmployeeDto
                {
                    EmployeeId = person.Id,
                    EmployeeNumber = person.EmployeeNumber,
                    EmployeeName = person.FullName,
                    DepartmentId = person.DepartmentId,
                    DepartmentName = person.DepartmentId is { } own ? departmentById.GetValueOrDefault(own)?.Name : null,
                    FteRatio = person.FteRatio,
                    Absences =
                    [
                        .. byEmployee[person.Id].Select(x => new LmGanttAbsenceDto
                        {
                            Id = x.Id,
                            RequestNumber = x.RequestNumber,
                            LeaveType = typeById.GetValueOrDefault(x.LeaveTypeId)?.Code,
                            StartDate = LmDates.Text(x.StartDate),
                            EndDate = LmDates.Text(x.EndDate),
                            HalfDayOrHourlyDuration = null,
                            RequestedDays = x.TotalDays,
                            RequestedHours = x.TotalHours,
                            Status = x.Status,
                        }),
                    ],
                }),
            ],
        };
    }
}
