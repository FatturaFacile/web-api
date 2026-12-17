// <copyright file="AttendanceReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Compares the clocked attendance with the logged project hours.</summary>
/// <param name="entries">The time entries.</param>
/// <param name="attendance">The clocked attendance.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The current company.</param>
public sealed class AttendanceReconciliation(
    IRepository<PrjTimeEntry> entries,
    IAttendanceHoursSource attendance,
    IRepository<FatturaFacile.Domain.Platform.Tenant> tenants,
    ITenantProvider tenant)
{
    private const decimal Tolerance = 0.25m;
    private const string Matched = "Matched";

    /// <summary>Finds the public holidays among some days.</summary>
    /// <param name="dates">The days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holidays.</returns>
    public Task<IReadOnlySet<DateOnly>> HolidaysAsync(IReadOnlyList<DateOnly> dates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dates);
        return ReadHolidaysAsync(dates, cancellationToken);
    }

    /// <summary>Compares one week.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="week">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comparison.</returns>
    public async Task<WeekComparisonDto> ForWeekAsync(Guid userId, IsoWeek week, CancellationToken cancellationToken)
    {
        var result = await ReconcileAsync(userId, week.Start, week.End, cancellationToken).ConfigureAwait(false);
        var total = result.Weeks[0];
        return new WeekComparisonDto
        {
            HasDiscrepancy = result.Days.Any(d => !string.Equals(d.Status, Matched, StringComparison.Ordinal))
                || !string.Equals(total.Status, Matched, StringComparison.Ordinal),
            Total = new AttendanceRowDto { Date = total.WeekIso, AttendanceHours = total.AttendanceHours, LoggedHours = total.LoggedHours, Delta = total.Delta, Status = total.Status },
            Daily = result.Days.ToDictionary(d => d.Date, StringComparer.Ordinal),
            Flags = total.Flags,
        };
    }

    /// <summary>Compares a range of days, day by day and week by week.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    public async Task<ReconciliationDto> ReconcileAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var regime = await RegimeAsync(cancellationToken).ConfigureAwait(false);
        var clocked = await attendance.ClockedHoursAsync(userId, from, to, cancellationToken).ConfigureAwait(false);

        var rows = await entries.ListAsync(e => e.UserId == userId && e.WorkDate >= from && e.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        var logged = rows.GroupBy(e => e.WorkDate).ToDictionary(g => g.Key, g => g.Sum(e => e.HoursWorked));
        var dates = Enumerable.Range(0, to.DayNumber - from.DayNumber + 1).Select(from.AddDays).ToList();
        var (weeklyMax, dailyMax) = string.Equals(regime, "IT", StringComparison.Ordinal) ? (48m, 13m) : (50m, 14m);
        var holidays = Holidays(regime, dates);

        var weeks = dates.GroupBy(IsoWeek.From).Select(week =>
        {
            var present = week.Sum(d => clocked.GetValueOrDefault(d));
            var flags = new List<string>();
            if (week.Any(d => clocked.GetValueOrDefault(d) > dailyMax))
            {
                flags.Add("DAILY_MAX_EXCEEDED");
            }

            if (week.Any(d => logged.GetValueOrDefault(d) > 0m && holidays.Contains(d)))
            {
                flags.Add("HOLIDAY_WORK");
            }

            if (present > weeklyMax)
            {
                flags.Add("WEEKLY_MAX_EXCEEDED");
            }

            var row = Row(week.Key.ToString(), present, week.Sum(d => logged.GetValueOrDefault(d)), week.Any(clocked.ContainsKey));
            return new AttendanceWeekDto { WeekIso = row.Date, AttendanceHours = row.AttendanceHours, LoggedHours = row.LoggedHours, Delta = row.Delta, Status = row.Status, Flags = flags };
        }).ToList();

        return new ReconciliationDto
        {
            EmployeeId = userId,
            From = from,
            To = to,
            Regime = regime,
            Days = [.. dates.Select(d => Row(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), clocked.GetValueOrDefault(d), logged.GetValueOrDefault(d), clocked.ContainsKey(d)))],
            Weeks = weeks,
        };
    }

    private static AttendanceRowDto Row(string date, decimal attendance, decimal logged, bool hasAttendance)
    {
        var delta = attendance - logged;
        var status = delta > 0m ? "UnderLogged" : "OverLogged";
        if (!hasAttendance && logged > 0m)
        {
            status = "MissingAttendance";
        }
        else if (Math.Abs(delta) <= Tolerance)
        {
            status = Matched;
        }

        return new AttendanceRowDto { Date = date, AttendanceHours = attendance, LoggedHours = logged, Delta = delta, Status = status };
    }

    private static HashSet<DateOnly> Holidays(string regime, IReadOnlyList<DateOnly> dates)
    {
        var holidays = new HashSet<DateOnly>();
        foreach (var year in dates.Select(d => d.Year).Distinct())
        {
            holidays.UnionWith(string.Equals(regime, "IT", StringComparison.Ordinal)
                ? ItalianHolidayCalendar.ForProvince(province: null, year).Keys
                : SwissHolidayCalendar.ForCanton(canton: null, year).Select(h => DateOnly.FromDateTime(h.Date)));
        }

        holidays.IntersectWith(dates);
        return holidays;
    }

    private async Task<IReadOnlySet<DateOnly>> ReadHolidaysAsync(IReadOnlyList<DateOnly> dates, CancellationToken cancellationToken)
    {
        var regime = await RegimeAsync(cancellationToken).ConfigureAwait(false);
        return Holidays(regime, dates);
    }

    /// <summary>The regime follows the company country; a canton per person arrives with the time clock.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>IT or CH.</returns>
    private async Task<string> RegimeAsync(CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        return string.Equals(company?.Country, "IT", StringComparison.OrdinalIgnoreCase) ? "IT" : "CH";
    }
}
