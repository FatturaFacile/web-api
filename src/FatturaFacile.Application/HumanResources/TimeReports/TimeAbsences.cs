// <copyright file="TimeAbsences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Constants;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Reads the absences and the public holidays of a period in the form the working time engine evaluates.</summary>
/// <param name="leave">The leave requests.</param>
/// <param name="leaveTypes">The leave types.</param>
/// <param name="calendar">The holiday calendar.</param>
public sealed class TimeAbsences(IRepository<LeaveRequest> leave, IRepository<LeaveType> leaveTypes, TimeHolidayCalendar calendar)
{
    /// <summary>Reads the approved leave of employees: each request covers its days entirely.</summary>
    /// <param name="employeeIds">The employee records of the user.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The absences.</returns>
    public Task<IReadOnlyList<PayrollAbsenceRecord>> AbsencesAsync(IReadOnlyList<Guid> employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employeeIds);
        return AbsencesCoreAsync(employeeIds, from, to, cancellationToken);
    }

    /// <summary>Reads the public holidays of the years a period touches.</summary>
    /// <param name="canton">The canton.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holidays.</returns>
    public async Task<IReadOnlyList<PublicHoliday>> HolidaysAsync(string? canton, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var holidays = new List<PublicHoliday>();
        for (var year = from.Year; year <= to.Year; year++)
        {
            foreach (var holiday in await calendar.ForYearAsync(canton, year, cancellationToken).ConfigureAwait(false))
            {
                holidays.Add(new PublicHoliday { Date = DateTime.ParseExact(holiday.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture), Name = holiday.Name, DayFraction = holiday.DayFraction });
            }
        }

        return holidays;
    }

    private static string AbsenceTypeOf(LeaveType? type) => type switch
    {
        null or { IsPaid: false } => AbsenceType.Unpaid,
        { Category: "vacation" } => AbsenceType.Vacation,
        { Category: "sick" } => AbsenceType.Sickness,
        { Category: "accident" } => AbsenceType.Accident,
        { Category: "maternity" } => AbsenceType.Maternity,
        { Category: "paternity" } => AbsenceType.Paternity,
        { Category: "military" } => AbsenceType.Military,
        _ => AbsenceType.Other,
    };

    private async Task<IReadOnlyList<PayrollAbsenceRecord>> AbsencesCoreAsync(IReadOnlyList<Guid> employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        if (employeeIds.Count == 0)
        {
            return [];
        }

        var approved = await leave.ListAsync(x => employeeIds.Contains(x.EmployeeId) && x.Status == LeaveRequestStatuses.Approved && x.EndDate >= from && x.StartDate <= to, cancellationToken).ConfigureAwait(false);
        var typeIds = approved.Select(x => x.LeaveTypeId).Distinct().ToList();
        var types = (await leaveTypes.ListAsync(x => typeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return
        [
            .. approved.OrderBy(x => x.StartDate).Select(x => new PayrollAbsenceRecord
            {
                EmployeeId = x.EmployeeId,
                AbsenceType = AbsenceTypeOf(types.GetValueOrDefault(x.LeaveTypeId)),
                StartDate = x.StartDate.ToDateTime(TimeOnly.MinValue),
                EndDate = x.EndDate.ToDateTime(TimeOnly.MinValue),
                Percent = 100m,
            }),
        ];
    }
}
