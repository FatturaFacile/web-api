// <copyright file="AttendanceAbsences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the days an employee is away on approved leave.</summary>
/// <param name="employees">The employees.</param>
/// <param name="leaves">The leave requests.</param>
public sealed class AttendanceAbsences(IRepository<Employee> employees, IRepository<LeaveRequest> leaves)
{
    /// <summary>Lists the days of approved leave inside a period.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="from">The first day, inclusive.</param>
    /// <param name="to">The last day, inclusive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days of absence.</returns>
    public async Task<IReadOnlySet<DateOnly>> AbsentDaysAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var employee = (await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var days = new HashSet<DateOnly>();
        if (employee is null)
        {
            return days;
        }

        var employeeId = employee.Id;
        var rows = await leaves.ListAsync(
            r => r.EmployeeId == employeeId && r.Status == LeaveRequestStatuses.Approved && r.StartDate <= to && r.EndDate >= from,
            cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            for (var day = row.StartDate < from ? from : row.StartDate; day <= row.EndDate && day <= to; day = day.AddDays(1))
            {
                _ = days.Add(day);
            }
        }

        return days;
    }
}
