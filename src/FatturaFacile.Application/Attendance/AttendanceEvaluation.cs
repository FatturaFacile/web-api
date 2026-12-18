// <copyright file="AttendanceEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Rebuilds the daily timesheet of an employee from the punches and judges it against the labour law of the employee: the minutes worked,
/// the breaks, the overtime of the week, the night and holiday work, the meal voucher and the anomalies; then posts the day to the time
/// bank. A closed day is never touched. The days that follow in the same week are rebuilt too, because their overtime depends on the total
/// of the week. The changes are added to the unit of work: save them before evaluating again.
/// </summary>
/// <param name="events">The clock events.</param>
/// <param name="records">The daily records.</param>
/// <param name="details">The attendance details of the clock events.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="profiles">The labour rules of the employees.</param>
/// <param name="settings">The attendance settings.</param>
/// <param name="holidays">The public holidays.</param>
/// <param name="absences">The approved absences.</param>
/// <param name="bank">The time bank.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AttendanceEvaluation(
    IRepository<ClockEvent> events,
    IRepository<DailyTimeRecord> records,
    IRepository<AttClockDetail> details,
    IRepository<AttTimesheet> sheets,
    AttendanceProfiles profiles,
    AttendanceSettings settings,
    AttendanceHolidays holidays,
    AttendanceAbsences absences,
    AttendanceTimeBank bank,
    TimeProvider clock)
{
    /// <summary>A shift that lasts longer than this without a clock out is a forgotten clock out.</summary>
    public const int MaximumShiftMinutes = 960;

    private const int ReferenceDays = 119;
    private const int WeeklyRestDays = 7;

    /// <summary>Rebuilds a day and, with the cascade, the neighbouring days its overtime depends on.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="day">The local day that changed.</param>
    /// <param name="cascade">Whether the days of the same week that follow, and the day before, are rebuilt too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The timesheets that were rebuilt or kept, in date order.</returns>
    public async Task<IReadOnlyList<AttTimesheet>> EvaluateAsync(Guid userId, DateOnly day, bool cascade, CancellationToken cancellationToken)
    {
        var dates = cascade ? await CascadeAsync(userId, day, cancellationToken).ConfigureAwait(false) : [day];
        return await EvaluateRangeAsync(userId, dates, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rebuilds a list of days, oldest first.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="dates">The local days, in ascending order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The timesheets that were rebuilt or kept, in date order.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    public async Task<IReadOnlyList<AttTimesheet>> EvaluateRangeAsync(Guid userId, IReadOnlyList<DateOnly> dates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dates);
        if (dates.Count == 0)
        {
            return [];
        }

        var context = await LoadAsync(userId, dates, cancellationToken).ConfigureAwait(false);
        var result = new List<AttTimesheet>();
        foreach (var date in dates)
        {
            if (Evaluate(context, date) is { } sheet)
            {
                await bank.SyncAsync(sheet, cancellationToken).ConfigureAwait(false);
                result.Add(sheet);
            }
        }

        await RefreshTeleworkAsync(context, cancellationToken).ConfigureAwait(false);
        return result;
    }

    private static DateOnly StartOfWeek(DateOnly day) => day.AddDays(-(((int)day.DayOfWeek + 6) % 7));

    private static bool SameCodes(IReadOnlyList<string> before, IEnumerable<string> after) =>
        before.Order(StringComparer.Ordinal).SequenceEqual(after.Order(StringComparer.Ordinal), StringComparer.Ordinal);

    private static int SumWorked(Context context, DateOnly from, DateOnly before) =>
        context.Sheets.Where(p => p.Key >= from && p.Key < before).Sum(p => p.Value.ActualWorkedMinutes);

    private static string? ModeOf(Context context, AttWorkdayFacts? shift, DailyTimeRecord? record)
    {
        var opening = shift is { EventIds.Count: > 0 } && context.Events.TryGetValue(shift.EventIds[0], out var first) ? first : null;
        var stored = opening is not null && context.Details.TryGetValue(opening.Id, out var detail) ? detail.WorkMode : null;
        return stored ?? (opening is null && record is null ? null : AttWorkModes.FromLocation(opening?.WorkLocation ?? record?.WorkLocation));
    }

    private static bool HasUnverifiedPunch(Context context, AttWorkdayFacts? shift) =>
        shift?.EventIds.Any(id => IsUnverified(context, id)) == true;

    private static bool IsUnverified(Context context, Guid id) =>
        context.Events.TryGetValue(id, out var punch)
        && context.Details.TryGetValue(id, out var detail)
        && IsClockPunch(punch.EventType)
        && IsUnvouched(detail);

    private static bool IsClockPunch(string eventType) =>
        string.Equals(eventType, ClockEventTypes.In, StringComparison.Ordinal) || string.Equals(eventType, ClockEventTypes.Out, StringComparison.Ordinal);

    private static bool IsUnvouched(AttClockDetail detail) =>
        IsRemoteChannel(detail.Channel) && !detail.IsManualCorrection && detail.IsWithinGeofence != true && !detail.WifiSsidMatched;

    private static bool IsRemoteChannel(string? channel) =>
        string.Equals(channel, AttChannels.Web, StringComparison.Ordinal) || string.Equals(channel, AttChannels.MobileApp, StringComparison.Ordinal);

    private static (int Telework, int Working) YearCounters(Context context, DateOnly date, bool remoteToday, bool workedToday)
    {
        var yearStart = new DateOnly(date.Year, 1, 1);
        var earlier = context.Sheets.Where(p => p.Key >= yearStart && p.Key < date && p.Value.ActualWorkedMinutes > 0).Select(p => p.Value).ToList();
        var telework = earlier.Count(s => string.Equals(s.WorkMode, AttWorkModes.RemoteSmartWorking, StringComparison.Ordinal));
        return (telework + (remoteToday && workedToday ? 1 : 0), earlier.Count + (workedToday ? 1 : 0));
    }

    private static int? WeeklyRest(Context context, DateOnly date, DateTime first, DateTime lastOut)
    {
        var shifts = context.Sheets
            .Where(p => p.Key >= date.AddDays(-WeeklyRestDays) && p.Key < date && p.Value.FirstClockInAt != null && p.Value.LastClockOutAt != null)
            .Select(p => (TimeClock.AsUtc(p.Value.FirstClockInAt!.Value), TimeClock.AsUtc(p.Value.LastClockOutAt!.Value)))
            .ToList();
        shifts.Add((TimeClock.AsUtc(first), TimeClock.AsUtc(lastOut)));
        return AttWeeklyRest.MaxConsecutiveRestMinutes(shifts, TimeClock.AsUtc(lastOut));
    }

    private async Task<IReadOnlyList<DateOnly>> CascadeAsync(Guid userId, DateOnly first, CancellationToken cancellationToken)
    {
        var previous = first.AddDays(-1);
        var last = StartOfWeek(first).AddDays(6);
        if (last <= first)
        {
            last = first.AddDays(1);
        }

        var known = await sheets.ListAsync(s => s.UserId == userId && s.WorkDate >= previous && s.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        var from = TimeClock.StartOfDayUtc(first);
        var to = TimeClock.StartOfDayUtc(last.AddDays(1));
        var punches = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= from && e.OccurredAt < to, cancellationToken).ConfigureAwait(false);
        var recorded = await records.ListAsync(r => r.UserId == userId && r.WorkDate > first && r.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        var dates = new SortedSet<DateOnly> { first };
        if (known.Any(s => s.WorkDate == previous))
        {
            _ = dates.Add(previous);
        }

        foreach (var date in known.Where(s => s.WorkDate > first).Select(s => s.WorkDate)
                     .Concat(AttendanceDays.Walk(punches).Select(f => f.Day).Where(d => d > first && d <= last))
                     .Concat(recorded.Select(r => r.WorkDate)))
        {
            _ = dates.Add(date);
        }

        return [.. dates];
    }

    private async Task<Context> LoadAsync(Guid userId, IReadOnlyList<DateOnly> dates, CancellationToken cancellationToken)
    {
        var first = dates[0];
        var last = dates[^1];
        var rules = await profiles.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var from = first.AddDays(-ReferenceDays) < new DateOnly(first.Year, 1, 1) ? first.AddDays(-ReferenceDays) : new DateOnly(first.Year, 1, 1);
        var stored = await sheets.ListAsync(s => s.UserId == userId && s.WorkDate >= from && s.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        var start = TimeClock.StartOfDayUtc(first.AddDays(-1));
        var end = TimeClock.StartOfDayUtc(last.AddDays(2));
        var punches = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var ids = punches.Select(e => e.Id).ToList();
        var attached = ids.Count == 0 ? [] : await details.ListAsync(d => ids.Contains(d.ClockEventId), cancellationToken).ConfigureAwait(false);
        var recorded = await records.ListAsync(r => r.UserId == userId && r.WorkDate >= first && r.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        var calendar = await holidays.LoadAsync(rules.Jurisdiction, rules.Canton, [first.Year, last.Year, first.AddDays(-1).Year, last.AddDays(2).Year], cancellationToken).ConfigureAwait(false);
        var away = await absences.AbsentDaysAsync(userId, first, last, cancellationToken).ConfigureAwait(false);
        bool IsSundayOrHoliday(DateOnly d) => d.DayOfWeek == DayOfWeek.Sunday || calendar.Contains(d);
        var shifts = AttendanceWorkdays.Calculate(punches, rules.Jurisdiction, IsSundayOrHoliday).ToDictionary(f => f.Day);
        return new Context(userId, rules, setting, stored.ToDictionary(s => s.WorkDate), punches.ToDictionary(e => e.Id), attached.ToDictionary(d => d.ClockEventId), recorded.ToDictionary(r => r.WorkDate), shifts, calendar, away, IsSundayOrHoliday);
    }

    private AttTimesheet? Evaluate(Context context, DateOnly date)
    {
        var rules = context.Rules;
        _ = context.Sheets.TryGetValue(date, out var existing);
        if (existing is { IsClosed: true })
        {
            return existing;
        }

        _ = context.Shifts.TryGetValue(date, out var shift);
        _ = context.Records.TryGetValue(date, out var record);
        var simplified = record is not null && (shift is null || (shift.WorkedMinutes == 0 && !shift.Open));
        var workingDay = date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !context.Holidays.Contains(date) && !context.Absent.Contains(date);
        var scheduled = workingDay && !rules.IsWaiver ? rules.DailyContractualMinutes : 0;
        var hasEvents = shift is not null || record is not null;
        if (!hasEvents && existing is null && scheduled == 0)
        {
            return null;
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var today = TimeClock.LocalDay(now);
        var worked = simplified ? record!.WorkedMinutes : shift?.WorkedMinutes ?? 0;
        var breaks = simplified ? 0 : shift?.BreakMinutes ?? 0;
        var night = simplified ? 0 : shift?.NightMinutes ?? 0;
        var simplifiedHoliday = context.IsSundayOrHoliday(date) ? worked : 0;
        var holiday = simplified ? simplifiedHoliday : shift?.SundayHolidayMinutes ?? 0;
        var first = simplified ? null : shift?.FirstInAt;
        var lastOut = simplified ? null : shift?.LastOutAt;
        var open = !simplified && shift is { Open: true };
        var missingClockOut = open && (date < today || (first is { } at && (now - at).TotalMinutes > MaximumShiftMinutes));
        var mode = ModeOf(context, shift, record) ?? existing?.WorkMode ?? AttWorkModes.OnSiteOffice;
        var remoteToday = string.Equals(mode, AttWorkModes.RemoteSmartWorking, StringComparison.Ordinal);
        var (teleworkDays, workingDays) = YearCounters(context, date, remoteToday, worked > 0);
        var setting = context.Setting;
        var outsideGeofence = !string.Equals(setting.GeofenceEnforcementMode, AttEnforcementModes.Disabled, StringComparison.Ordinal)
            && rules.Extras.GeofencingRequiredOnsite
            && string.Equals(mode, AttWorkModes.OnSiteOffice, StringComparison.Ordinal)
            && HasUnverifiedPunch(context, shift);
        var yearStart = new DateOnly(date.Year, 1, 1);
        var input = new AttLaborInput
        {
            Jurisdiction = rules.Jurisdiction,
            Regime = rules.Regime,
            WorkMode = mode,
            WorkedMinutes = worked,
            BreakMinutes = breaks,
            FirstInAt = first,
            PreviousShiftEndAt = context.Sheets.Where(p => p.Key < date && p.Value.LastClockOutAt != null).OrderByDescending(p => p.Key).Select(p => p.Value.LastClockOutAt).FirstOrDefault(),
            MissingClockOut = missingClockOut,
            WeekMinutesBefore = SumWorked(context, StartOfWeek(date), date),
            RollingWindowMinutesBefore = SumWorked(context, date.AddDays(-ReferenceDays), date),
            WeeklyContractualMinutes = rules.WeeklyContractualMinutes,
            SwissMaxWeeklyLegalMinutes = rules.LegalMaxWeeklyMinutes,
            AutoDeductMandatoryBreak = rules.Extras.AutoDeductMandatoryBreak,
            MealVoucherEligible = rules.Extras.MealVoucherEligible,
            MealVoucherMinWorkedMinutes = rules.Extras.MealVoucherMinWorkedMinutes,
            CrossBorderCommuter = rules.Extras.IsCrossBorderCommuter,
            TeleworkMaxPercentage = rules.Extras.TeleworkMaxPercentage,
            TeleworkDaysYtd = teleworkDays,
            WorkingDaysYtd = workingDays,
            OutsideGeofence = outsideGeofence,
            YtdOvertimeMinutesBefore = rules.IsItalian ? context.Sheets.Where(p => p.Key >= yearStart && p.Key < date).Sum(p => p.Value.ItalianOvertimeMinutes) : 0,
            AnnualOvertimeCapMinutes = setting.AnnualOvertimeCapMinutes,
            MaxConsecutiveRestMinutesLast7Days = rules.IsItalian && first is not null && lastOut is not null ? WeeklyRest(context, date, first.Value, lastOut.Value) : null,
        };
        var verdict = AttLaborEvaluator.Evaluate(input);
        var actual = rules.IsWaiver ? worked : verdict.NetWorkedMinutes;
        var codes = verdict.Anomalies.Select(a => a.Code).ToList();
        var needsReview = verdict.Anomalies.Any(a => AttAnomalyCodes.NeedsReview(a.Code) || a.IsViolation);
        var keepValidated = existing is not null
            && string.Equals(existing.Status, AttTimesheetStatuses.Validated, StringComparison.Ordinal)
            && SameCodes(AttAnomalyJson.Codes(existing.ComplianceAnomalies), codes)
            && existing.ActualWorkedMinutes == actual;
        var sheet = existing ?? new AttTimesheet { UserId = context.UserId, WorkDate = date };
        sheet.Jurisdiction = rules.Jurisdiction;
        sheet.SecoRegime = rules.Regime;
        sheet.WorkMode = hasEvents ? mode : null;
        sheet.FirstClockInAt = first;
        sheet.LastClockOutAt = lastOut;
        sheet.ScheduledMinutes = scheduled;
        sheet.ActualWorkedMinutes = actual;
        sheet.BreakMinutes = breaks;
        sheet.MandatoryUnpaidBreakDeductedMinutes = verdict.DeductedBreakMinutes;
        sheet.DeltaFlextimeMinutes = rules.IsWaiver ? 0 : actual - scheduled;
        sheet.SwissUeberstundenMinutes = verdict.UeberstundenMinutes;
        sheet.SwissUeberzeitMinutes = verdict.UeberzeitMinutes;
        sheet.ItalianOvertimeMinutes = verdict.ItalianOvertimeMinutes;
        sheet.NightShiftMinutes = night;
        sheet.SundayHolidayMinutes = holiday;
        sheet.MealVoucherEligible = verdict.MealVoucherEligible;
        sheet.ComplianceStatus = verdict.Status;
        sheet.ComplianceAnomalies = AttAnomalyJson.Write(verdict.Anomalies);
        var undecided = needsReview ? AttTimesheetStatuses.AnomalyPending : AttTimesheetStatuses.Open;
        sheet.Status = keepValidated ? AttTimesheetStatuses.Validated : undecided;
        if (!keepValidated)
        {
            sheet.ValidatedAt = null;
            sheet.ValidatedByUserId = null;
            sheet.ValidationNote = null;
        }

        if (existing is null)
        {
            context.Added.Add(sheet);
            context.Sheets[date] = sheet;
        }
        else
        {
            context.Updated.Add(sheet);
        }

        return sheet;
    }

    private async Task RefreshTeleworkAsync(Context context, CancellationToken cancellationToken)
    {
        var year = TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime).Year;
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);
        var inYear = (await sheets.ListAsync(s => s.UserId == context.UserId && s.WorkDate >= from && s.WorkDate <= to && s.ActualWorkedMinutes > 0, cancellationToken).ConfigureAwait(false))
            .Where(s => !context.Sheets.ContainsKey(s.WorkDate))
            .Concat(context.Sheets.Where(p => p.Key.Year == year && p.Value.ActualWorkedMinutes > 0).Select(p => p.Value))
            .ToList();
        var telework = inYear.Count(s => string.Equals(s.WorkMode, AttWorkModes.RemoteSmartWorking, StringComparison.Ordinal));
        await bank.SetTeleworkAsync(context.UserId, year, telework, inYear.Count, cancellationToken).ConfigureAwait(false);
        await FlushAsync(context, cancellationToken).ConfigureAwait(false);
    }

    private async Task FlushAsync(Context context, CancellationToken cancellationToken)
    {
        foreach (var sheet in context.Added)
        {
            await sheets.AddAsync(sheet, cancellationToken).ConfigureAwait(false);
        }

        foreach (var sheet in context.Updated.Distinct())
        {
            sheets.Update(sheet);
        }

        context.Added.Clear();
        context.Updated.Clear();
    }

    private sealed record Context(
        Guid UserId,
        AttEmployeeRules Rules,
        AttSetting Setting,
        Dictionary<DateOnly, AttTimesheet> Sheets,
        Dictionary<Guid, ClockEvent> Events,
        Dictionary<Guid, AttClockDetail> Details,
        Dictionary<DateOnly, DailyTimeRecord> Records,
        Dictionary<DateOnly, AttWorkdayFacts> Shifts,
        IReadOnlySet<DateOnly> Holidays,
        IReadOnlySet<DateOnly> Absent,
        Func<DateOnly, bool> IsSundayOrHoliday)
    {
        public List<AttTimesheet> Added { get; } = [];

        public List<AttTimesheet> Updated { get; } = [];
    }
}
