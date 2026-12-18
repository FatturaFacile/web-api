// <copyright file="AttendanceReports.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Builds the inspection reports from the evaluated days (one row per employee and day): the audit of one labour law, the monthly matrix of
/// Italy (Libro Unico del Lavoro) and the SECO audit of Switzerland with the weekly totals and the rectification log.
/// </summary>
/// <param name="sheets">The timesheets.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="records">The daily records.</param>
/// <param name="employees">The employees.</param>
/// <param name="history">The history of the working time.</param>
/// <param name="directory">The employees' summaries.</param>
/// <param name="absences">The approved absences.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AttendanceReports(
    IRepository<AttTimesheet> sheets,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    IRepository<DailyTimeRecord> records,
    IRepository<Employee> employees,
    IRepository<TimeAuditRecord> history,
    AttendanceDirectory directory,
    AttendanceAbsences absences,
    TimeProvider clock)
{
    private static readonly string[] SecoAuditColumns =
    [
        "employee_number", "employee_name", "date", "seco_regime", "work_mode", "clock_events", "first_clock_in", "last_clock_out", "break_minutes", "worked_minutes",
        "scheduled_minutes", "ueberstunden_minutes", "ueberzeit_minutes", "night_minutes", "sunday_holiday_minutes", "compliance_status", "anomalies", "status", "manual_corrections",
    ];

    private static readonly string[] LulAuditColumns =
    [
        "employee_number", "employee_name", "date", "work_mode", "clock_events", "first_clock_in", "last_clock_out", "break_minutes", "ordinary_minutes", "overtime_minutes",
        "night_minutes", "sunday_holiday_minutes", "meal_voucher", "compliance_status", "anomalies", "status", "manual_corrections",
    ];

    private static readonly string[] SecoColumns =
    [
        "employee_number", "employee_name", "date", "iso_week", "seco_regime", "work_mode", "clock_events", "first_clock_in", "last_clock_out", "break_minutes",
        "break_30m_compliant", "worked_minutes", "scheduled_minutes", "weekly_worked_minutes", "ueberstunden_minutes", "ueberzeit_minutes", "night_minutes",
        "sunday_holiday_minutes", "compliance_status", "anomalies", "status", "manual_corrections",
    ];

    private static readonly string[] LulColumns =
    [
        "employee_number", "employee_name", "month", "days_worked", "absence_days", "ordinary_minutes", "overtime_minutes", "break_minutes", "night_minutes",
        "sunday_holiday_minutes", "total_worked_minutes", "meal_vouchers", "compliance_anomalies",
    ];

    private static readonly string[] LulTotals =
    [
        "days_worked", "absence_days", "ordinary_minutes", "overtime_minutes", "break_minutes", "night_minutes", "sunday_holiday_minutes", "total_worked_minutes", "meal_vouchers",
    ];

    /// <summary>Builds the audit of the days of one labour law.</summary>
    /// <param name="jurisdiction">The labour law.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="employeeId">The person filter.</param>
    /// <param name="departmentId">The department filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The period is reversed or too long.</exception>
    public async Task<AttReport> AuditAsync(string jurisdiction, DateOnly from, DateOnly to, Guid? employeeId, Guid? departmentId, CancellationToken cancellationToken)
    {
        EnsureRange(from, to);
        var data = await LoadAsync(jurisdiction, from, to, employeeId, departmentId, cancellationToken).ConfigureAwait(false);
        var swiss = string.Equals(jurisdiction, AttJurisdictions.Switzerland, StringComparison.Ordinal);
        var columns = swiss ? SecoAuditColumns : LulAuditColumns;
        var rows = data.Days.Select(day =>
        {
            var overtime = day.Sheet.OvertimeMinutes;
            var all = DayRow(data, day);
            all["ordinary_minutes"] = Math.Max(0, day.Sheet.ActualWorkedMinutes - overtime);
            all["overtime_minutes"] = overtime;
            all["meal_voucher"] = day.Sheet.MealVoucherEligible ? 1 : 0;
            return Pick(all, columns);
        }).ToList();
        return new AttReport(AttReportKinds.Audit, jurisdiction, Month: null, Day(from), Day(to), Now(), columns, rows, new Dictionary<string, object?>(StringComparer.Ordinal));
    }

    /// <summary>Builds the Italian monthly attendance matrix.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="employeeId">The person filter.</param>
    /// <param name="departmentId">The department filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<AttReport> LulAsync(int year, int month, Guid? employeeId, Guid? departmentId, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var label = string.Create(CultureInfo.InvariantCulture, $"{year:0000}-{month:00}");
        var data = await LoadAsync(AttJurisdictions.Italy, from, to, employeeId, departmentId, cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyDictionary<string, object?>>();
        var matrix = new List<IReadOnlyDictionary<string, object?>>();
        var totals = LulTotals.ToDictionary(c => c, _ => 0, StringComparer.Ordinal);
        foreach (var person in data.Days.GroupBy(d => d.Sheet.UserId).OrderBy(g => data.NameOf(g.Key), StringComparer.Ordinal))
        {
            var absent = await absences.AbsentDaysAsync(person.Key, from, to, cancellationToken).ConfigureAwait(false);
            var byDate = person.ToDictionary(d => d.Sheet.WorkDate);
            var cells = new List<IReadOnlyDictionary<string, object?>>();
            var figures = LulTotals.ToDictionary(c => c, _ => 0, StringComparer.Ordinal);
            var anomalies = new SortedSet<string>(StringComparer.Ordinal);
            for (var day = from; day <= to; day = day.AddDays(1))
            {
                cells.Add(LulCell(day, byDate.GetValueOrDefault(day), absent.Contains(day), figures, anomalies));
            }

            figures["absence_days"] = absent.Count;
            var row = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["employee_number"] = data.NumberOf(person.Key),
                ["employee_name"] = data.NameOf(person.Key),
                ["month"] = label,
                ["compliance_anomalies"] = string.Join(' ', anomalies),
            };
            foreach (var key in LulTotals)
            {
                row[key] = figures[key];
                totals[key] += figures[key];
            }

            rows.Add(Pick(row, LulColumns));
            matrix.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["employee_id"] = person.Key.ToString("D"),
                ["employee_number"] = row["employee_number"],
                ["employee_name"] = row["employee_name"],
                ["summary"] = Pick(row, LulColumns),
                ["days"] = cells,
            });
        }

        var summary = new Dictionary<string, object?>(StringComparer.Ordinal) { ["employees"] = rows.Count };
        foreach (var key in LulTotals)
        {
            summary[key] = totals[key];
        }

        var extras = new Dictionary<string, object?>(StringComparer.Ordinal) { ["matrix"] = matrix, ["totals"] = summary };
        return new AttReport(AttReportKinds.Lul, AttJurisdictions.Italy, label, Day(from), Day(to), Now(), LulColumns, rows, extras);
    }

    /// <summary>Builds the SECO inspection audit of Switzerland.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="employeeId">The person filter.</param>
    /// <param name="departmentId">The department filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The period is reversed or too long.</exception>
    public async Task<AttReport> SecoAsync(DateOnly from, DateOnly to, Guid? employeeId, Guid? departmentId, CancellationToken cancellationToken)
    {
        EnsureRange(from, to);
        var data = await LoadAsync(AttJurisdictions.Switzerland, from, to, employeeId, departmentId, cancellationToken).ConfigureAwait(false);
        var weeks = new Dictionary<string, Dictionary<string, object?>>(StringComparer.Ordinal);
        var weekly = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var day in data.Days)
        {
            var key = WeekKey(day.Sheet);
            if (!weeks.TryGetValue(key, out var bucket))
            {
                bucket = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["employee_number"] = data.NumberOf(day.Sheet.UserId),
                    ["employee_name"] = data.NameOf(day.Sheet.UserId),
                    ["iso_week"] = IsoWeek(day.Sheet.WorkDate),
                    ["worked_minutes"] = 0,
                    ["break_minutes"] = 0,
                    ["ueberstunden_minutes"] = 0,
                    ["ueberzeit_minutes"] = 0,
                };
                weeks[key] = bucket;
            }

            bucket["worked_minutes"] = (int)bucket["worked_minutes"]! + day.Sheet.ActualWorkedMinutes;
            bucket["break_minutes"] = (int)bucket["break_minutes"]! + day.Sheet.BreakMinutes;
            bucket["ueberstunden_minutes"] = (int)bucket["ueberstunden_minutes"]! + day.Sheet.SwissUeberstundenMinutes;
            bucket["ueberzeit_minutes"] = (int)bucket["ueberzeit_minutes"]! + day.Sheet.SwissUeberzeitMinutes;
            weekly[key] = (int)bucket["worked_minutes"]!;
        }

        var rows = data.Days.Select(day =>
        {
            var all = DayRow(data, day);
            var required = AttendanceDays.RequiredBreakMinutes(AttJurisdictions.Switzerland, day.Sheet.ActualWorkedMinutes);
            all["iso_week"] = IsoWeek(day.Sheet.WorkDate);
            all["break_30m_compliant"] = required == 0 || day.Sheet.BreakMinutes >= required ? "yes" : "no";
            all["weekly_worked_minutes"] = weekly[WeekKey(day.Sheet)];
            return Pick(all, SecoColumns);
        }).ToList();

        var extras = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["weekly_totals"] = weeks.Values.ToList(),
            ["rectification_log"] = await RectificationsAsync(data, from, to, cancellationToken).ConfigureAwait(false),
        };
        return new AttReport(AttReportKinds.Seco, AttJurisdictions.Switzerland, Month: null, Day(from), Day(to), Now(), SecoColumns, rows, extras);
    }

    private static void EnsureRange(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw AttErrors.RangeInvalid();
        }

        if (to.DayNumber - from.DayNumber > AttReportKinds.MaximumRangeDays)
        {
            throw AttErrors.RangeTooLong(AttReportKinds.MaximumRangeDays);
        }
    }

    private static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string IsoWeek(DateOnly value)
    {
        var moment = value.ToDateTime(TimeOnly.MinValue);
        return ISOWeek.GetYear(moment).ToString(CultureInfo.InvariantCulture) + "-W" + ISOWeek.GetWeekOfYear(moment).ToString("00", CultureInfo.InvariantCulture);
    }

    private static string WeekKey(AttTimesheet sheet) => sheet.UserId.ToString("D", CultureInfo.InvariantCulture) + "|" + IsoWeek(sheet.WorkDate);

    private static string? Hour(DateTime? utc) => utc is { } value ? TimeClock.ToLocal(value).ToString("HH:mm", CultureInfo.InvariantCulture) : null;

    private static IReadOnlyDictionary<string, object?> Pick(IReadOnlyDictionary<string, object?> all, IReadOnlyList<string> columns) =>
        columns.ToDictionary(c => c, c => all.GetValueOrDefault(c), StringComparer.Ordinal);

    private static Dictionary<string, object?> DayRow(AttReportData data, AttReportDay day) => new(StringComparer.Ordinal)
    {
        ["employee_number"] = data.NumberOf(day.Sheet.UserId),
        ["employee_name"] = data.NameOf(day.Sheet.UserId),
        ["date"] = Day(day.Sheet.WorkDate),
        ["seco_regime"] = day.Sheet.SecoRegime,
        ["work_mode"] = day.Sheet.WorkMode,
        ["clock_events"] = day.Timeline,
        ["first_clock_in"] = Hour(day.Sheet.FirstClockInAt),
        ["last_clock_out"] = Hour(day.Sheet.LastClockOutAt),
        ["break_minutes"] = day.Sheet.BreakMinutes,
        ["worked_minutes"] = day.Sheet.ActualWorkedMinutes,
        ["scheduled_minutes"] = day.Sheet.ScheduledMinutes,
        ["ueberstunden_minutes"] = day.Sheet.SwissUeberstundenMinutes,
        ["ueberzeit_minutes"] = day.Sheet.SwissUeberzeitMinutes,
        ["night_minutes"] = day.Sheet.NightShiftMinutes,
        ["sunday_holiday_minutes"] = day.Sheet.SundayHolidayMinutes,
        ["compliance_status"] = day.Sheet.ComplianceStatus,
        ["anomalies"] = string.Join(' ', AttAnomalyJson.Codes(day.Sheet.ComplianceAnomalies)),
        ["status"] = day.Sheet.Status,
        ["manual_corrections"] = day.ManualCorrections,
    };

    private static Dictionary<string, object?> LulCell(DateOnly day, AttReportDay? found, bool absent, Dictionary<string, int> figures, SortedSet<string> anomalies)
    {
        if (found is null)
        {
            var off = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? "weekend" : "off";
            return new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["date"] = Day(day),
                ["status"] = absent ? "absence" : off,
                ["ordinary_minutes"] = 0,
                ["overtime_minutes"] = 0,
                ["break_minutes"] = 0,
                ["worked_minutes"] = 0,
                ["meal_voucher"] = false,
                ["anomalies"] = Array.Empty<string>(),
            };
        }

        var sheet = found.Sheet;
        var overtime = sheet.OvertimeMinutes;
        var worked = sheet.ActualWorkedMinutes > 0 ? "worked" : "off";
        var ordinary = Math.Max(0, sheet.ActualWorkedMinutes - overtime);
        var codes = AttAnomalyJson.Codes(sheet.ComplianceAnomalies);
        figures["days_worked"] += sheet.ActualWorkedMinutes > 0 ? 1 : 0;
        figures["ordinary_minutes"] += ordinary;
        figures["overtime_minutes"] += overtime;
        figures["break_minutes"] += sheet.BreakMinutes;
        figures["night_minutes"] += sheet.NightShiftMinutes;
        figures["sunday_holiday_minutes"] += sheet.SundayHolidayMinutes;
        figures["total_worked_minutes"] += sheet.ActualWorkedMinutes;
        figures["meal_vouchers"] += sheet.MealVoucherEligible ? 1 : 0;
        foreach (var code in codes)
        {
            _ = anomalies.Add(code);
        }

        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["date"] = Day(day),
            ["status"] = absent ? "absence" : worked,
            ["ordinary_minutes"] = ordinary,
            ["overtime_minutes"] = overtime,
            ["break_minutes"] = sheet.BreakMinutes,
            ["worked_minutes"] = sheet.ActualWorkedMinutes,
            ["meal_voucher"] = sheet.MealVoucherEligible,
            ["anomalies"] = codes,
        };
    }

    private static string Timeline(IReadOnlyList<ClockEvent> day, int? dailyMinutes)
    {
        if (dailyMinutes is { } total)
        {
            return string.Create(CultureInfo.InvariantCulture, $"Σ {total}m");
        }

        var segments = new List<string>();
        string? start = null;
        foreach (var punch in day)
        {
            var time = Hour(punch.OccurredAt);
            if (ClockEventTypes.StartsWork(punch.EventType))
            {
                start ??= time;
            }
            else if (start is not null)
            {
                segments.Add(start + ">" + time);
                start = null;
            }
        }

        if (start is not null)
        {
            segments.Add(start + ">?");
        }

        return string.Join(" | ", segments);
    }

    private string Now() => clock.GetUtcNow().UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

    private async Task<List<Dictionary<string, object?>>> RectificationsAsync(AttReportData data, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var start = TimeClock.StartOfDayUtc(from);
        var end = TimeClock.StartOfDayUtc(to.AddDays(1));
        var kinds = AttAuditActions.EntityTypes.ToList();
        var actions = new[] { AttAuditActions.Rectified, AttAuditActions.Approved, AttAuditActions.Rejected }.SelectMany(AttAuditActions.ToRecords).ToList();
        var scope = data.Scope;
        var stored = await history.ListAsync(h => kinds.Contains(h.EntityType) && actions.Contains(h.Action) && h.OccurredAt >= start && h.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var rows = stored.Where(h => scope is null || (h.UserId is { } id && scope.Contains(id))).ToList();
        var people = await directory.SummariesAsync([.. rows.Where(h => h.UserId is not null).Select(h => h.UserId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderBy(h => h.OccurredAt).ThenBy(h => h.Id).Select(h => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = h.Id.ToString("D"),
                ["time_entry_id"] = h.EntityId?.ToString("D"),
                ["employee_id"] = h.UserId?.ToString("D"),
                ["employee_name"] = h.UserId is { } id && people.TryGetValue(id, out var summary) ? summary.FullName : string.Empty,
                ["action"] = AttAuditActions.FromRecord(h.Action),
                ["reason"] = h.Reason,
                ["performed_by_user_id"] = h.ActorId?.ToString("D"),
                ["performed_at"] = TimeClock.FormatUtc(h.OccurredAt),
                ["old_values"] = h.BeforeValues,
                ["new_values"] = h.AfterValues,
            }),
        ];
    }

    private async Task<AttReportData> LoadAsync(string jurisdiction, DateOnly from, DateOnly to, Guid? employeeId, Guid? departmentId, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<Guid>? scope = null;
        if (departmentId is { } department)
        {
            scope = [.. (await employees.ListAsync(e => e.DepartmentId == department && e.UserId != null, cancellationToken).ConfigureAwait(false)).Select(e => e.UserId!.Value)];
        }

        var law = jurisdiction;
        var person = employeeId;
        var stored = person is { } one
            ? await sheets.ListAsync(s => s.UserId == one && s.Jurisdiction == law && s.WorkDate >= from && s.WorkDate <= to, cancellationToken).ConfigureAwait(false)
            : await sheets.ListAsync(s => s.Jurisdiction == law && s.WorkDate >= from && s.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        var found = stored.Where(s => scope?.Contains(s.UserId) ?? true).ToList();
        var users = found.Select(s => s.UserId).Distinct().ToList();
        var names = await directory.SummariesAsync(users, cancellationToken).ConfigureAwait(false);
        var punches = await PunchesAsync(users, from, to, cancellationToken).ConfigureAwait(false);
        var totals = new Dictionary<(Guid UserId, DateOnly Day), int?>();
        if (users.Count > 0)
        {
            foreach (var record in await records.ListAsync(r => users.Contains(r.UserId) && r.WorkDate >= from && r.WorkDate <= to, cancellationToken).ConfigureAwait(false))
            {
                totals[(record.UserId, record.WorkDate)] = record.WorkedMinutes;
            }
        }

        var days = found
            .OrderBy(s => names.TryGetValue(s.UserId, out var n) ? n.FullName : string.Empty, StringComparer.Ordinal)
            .ThenBy(s => s.WorkDate)
            .Select(s =>
            {
                var key = (s.UserId, s.WorkDate);
                var dayPunches = punches.GetValueOrDefault(key) ?? [];
                return new AttReportDay(s, Timeline([.. dayPunches.Select(p => p.Event)], totals.GetValueOrDefault(key)), dayPunches.Count(p => p.Detail?.IsManualCorrection == true));
            })
            .ToList();
        return new AttReportData(days, names, scope);
    }

    private async Task<Dictionary<(Guid UserId, DateOnly Day), List<(ClockEvent Event, AttClockDetail? Detail)>>> PunchesAsync(IReadOnlyList<Guid> users, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var result = new Dictionary<(Guid, DateOnly), List<(ClockEvent, AttClockDetail?)>>();
        if (users.Count == 0)
        {
            return result;
        }

        var start = TimeClock.StartOfDayUtc(from.AddDays(-1));
        var end = TimeClock.StartOfDayUtc(to.AddDays(2));
        var rows = await events.ListAsync(e => users.Contains(e.UserId) && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(e => e.Id).ToList();
        var detailed = (await details.ListAsync(d => ids.Contains(d.ClockEventId), cancellationToken).ConfigureAwait(false)).GroupBy(d => d.ClockEventId).ToDictionary(g => g.Key, g => g.First());
        foreach (var punch in rows.OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id))
        {
            var detail = detailed.GetValueOrDefault(punch.Id);
            var key = (punch.UserId, detail?.WorkDate ?? TimeClock.LocalDay(punch.OccurredAt));
            if (!result.TryGetValue(key, out var list))
            {
                list = [];
                result[key] = list;
            }

            list.Add((punch, detail));
        }

        return result;
    }
}
