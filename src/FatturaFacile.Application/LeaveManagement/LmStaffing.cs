// <copyright file="LmStaffing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Checks the minimum staffing of a department (presidio minimo) over the days of a candidate request.</summary>
/// <param name="departments">The departments.</param>
/// <param name="thresholds">The staffing thresholds.</param>
/// <param name="employees">The employees.</param>
/// <param name="requests">The leave requests.</param>
public sealed class LmStaffing(
    IRepository<Department> departments,
    IRepository<LmStaffingThreshold> thresholds,
    IRepository<Employee> employees,
    IRepository<LmLeaveRequest> requests)
{
    /// <summary>
    /// Checks a candidate request: on every weekday of the period the people absent (the pending and approved requests of the department
    /// plus the candidate) must leave at least the people who have to be present, the greater of the count and the share.
    /// </summary>
    /// <param name="departmentId">The department of the employee, or null.</param>
    /// <param name="start">The first day of the candidate.</param>
    /// <param name="end">The last day of the candidate.</param>
    /// <param name="excludeRequestId">A request that does not count, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public async Task<LmStaffingCheckDto> CheckAsync(Guid? departmentId, DateOnly start, DateOnly end, Guid? excludeRequestId, CancellationToken cancellationToken)
    {
        if (departmentId is not { } scoped)
        {
            return new LmStaffingCheckDto();
        }

        var department = await departments.GetByIdAsync(scoped, cancellationToken).ConfigureAwait(false);
        var threshold = (await thresholds.ListAsync(x => x.DepartmentId == scoped && x.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        string[] departed = [.. EmploymentStatuses.Departed];
        var active = await employees.CountAsync(x => x.DepartmentId == scoped && !departed.Contains(x.EmploymentStatus), cancellationToken).ConfigureAwait(false);
        var result = new LmStaffingCheckDto
        {
            DepartmentId = scoped,
            DepartmentName = department?.Name,
            TotalActiveEmployees = active,
            MinPresentCount = threshold?.MinPresentCount ?? 0,
            MinPresentPercent = threshold?.MinPresentPercent ?? 0m,
            EnforceHardBlock = threshold is { EnforceHardBlock: true },
        };
        if (threshold is null || active == 0)
        {
            return result;
        }

        var percentMin = (int)Math.Ceiling(active * (double)threshold.MinPresentPercent / 100.0);
        var effectiveMin = Math.Max(threshold.MinPresentCount, percentMin);
        string[] occupying = [.. LmRequestStatuses.Active];
        var existing = (await requests.ListAsync(
            x => x.DepartmentId == scoped && occupying.Contains(x.Status) && x.StartDate <= end && x.EndDate >= start,
            cancellationToken).ConfigureAwait(false)).Where(x => x.Id != excludeRequestId).ToList();
        List<LmCriticalDayDto> critical = [];
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (!LmRequestRules.IsWeekday(day))
            {
                continue;
            }

            var absent = existing.Where(x => x.StartDate <= day && x.EndDate >= day).Select(x => x.EmployeeId).Distinct().Count() + 1;
            var present = Math.Max(0, active - absent);
            if (present < effectiveMin)
            {
                critical.Add(new LmCriticalDayDto { Date = LmDates.Text(day), PresentCount = present, AbsentCount = absent, RequiredMin = effectiveMin });
            }
        }

        return result with { Breached = critical.Count > 0, EffectiveMinRequired = effectiveMin, CriticalDays = critical };
    }
}
