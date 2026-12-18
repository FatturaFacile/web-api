// <copyright file="PayrollReconciliationChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.HumanResources;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// The monthly payroll reconciliation (quadratura) of the working time records: it finds the anomalies per employee and works out
/// the payable hours. Nothing is written: the lock of the month is <see cref="LockPayrollReconciliationCommand"/>.
/// </summary>
/// <param name="sources">The records the reconciliation reads.</param>
/// <param name="calculator">The working time calculator.</param>
/// <param name="overtime">The overtime calculator.</param>
/// <param name="absences">The absences and holidays.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class PayrollReconciliationChecker(
    ReconciliationSources sources,
    TimeReportCalculator calculator,
    OvertimeCalculator overtime,
    TimeAbsences absences,
    ITenantProvider tenant,
    TimeProvider clock)
{
    private const string Candidate = "candidate";
    private const string DayFormat = "yyyy-MM-dd";
    private const string NoRecording = "none";
    private const int DefaultWorkDays = 5;
    private const decimal DefaultWeeklyHours = 42m;

    private static readonly string[] LeaveStatuses = [LeaveRequestStatuses.Approved, LeaveRequestStatuses.Pending];

    /// <summary>Evaluates a month: the anomalies and the payable hours of every employee of the company.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<ReconciliationReport> CheckAsync(int year, int month, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var staff = (await sources.Employees.ListAsync(x => x.EmploymentStatus != Candidate && x.HireDate <= to && (x.TerminationDate == null || x.TerminationDate >= from), cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.LastName, StringComparer.Ordinal).ThenBy(x => x.FirstName, StringComparer.Ordinal).ThenBy(x => x.Id)
            .ToList();
        var context = await LoadAsync(staff, (from, to), cancellationToken).ConfigureAwait(false);
        var rows = new List<ReconciliationEmployeeDto>();
        var anomalies = new List<ReconciliationAnomalyDto>();
        foreach (var employee in staff)
        {
            var evaluation = await EvaluateAsync(employee, context, cancellationToken).ConfigureAwait(false);
            var blocking = evaluation.Anomalies.Count(x => x.IsBlocking);
            anomalies.AddRange(evaluation.Anomalies);
            rows.Add(new ReconciliationEmployeeDto
            {
                EmployeeId = employee.Id,
                UserId = employee.UserId,
                EmployeeNumber = employee.EmployeeNumber,
                FullName = employee.FullName,
                Jurisdiction = evaluation.Jurisdiction,
                FteRatio = employee.FteRatio,
                RecordingMode = evaluation.RecordingMode,
                Anomalies = new AnomalyCountsDto(blocking, evaluation.Anomalies.Count - blocking),
                Breakdown = evaluation.Breakdown,
            });
        }

        var closing = (await sources.Closings.ListAsync(x => x.Year == year && x.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new ReconciliationReport(
            year,
            month,
            from,
            to,
            ClosingStatusOf(closing),
            closing?.Id,
            rows,
            PayableHoursDto.Sum([.. rows.Select(x => x.Breakdown)]),
            [.. anomalies.OrderBy(x => x.IsBlocking ? 0 : 1).ThenBy(x => x.EmployeeName, StringComparer.Ordinal).ThenBy(x => x.Date ?? string.Empty, StringComparer.Ordinal).ThenBy(x => x.Code, StringComparer.Ordinal)]);
    }

    private static string ClosingStatusOf(TimePeriodClosing? closing) => closing switch
    {
        null => ReconciliationReport.StatusOpen,
        { IsClosed: true } => ReconciliationReport.StatusClosed,
        _ => ReconciliationReport.StatusReopened,
    };

    private static string Format(DateOnly day) => day.ToString(DayFormat, CultureInfo.InvariantCulture);

    private static string JurisdictionOf(TimeProfile? profile, string? country)
    {
        var configured = profile?.Jurisdiction?.Trim().ToUpperInvariant();
        var fallback = string.Equals(country, TimeJurisdictions.Italy, StringComparison.OrdinalIgnoreCase) ? TimeJurisdictions.Italy : TimeJurisdictions.Switzerland;
        return configured is not null && TimeJurisdictions.All.Contains(configured, StringComparer.Ordinal) ? configured : fallback;
    }

    private static bool IsEmployed(HrEmployeeRecord employee, DateOnly day) =>
        day >= employee.HireDate && (employee.TerminationDate is null || day <= employee.TerminationDate);

    private static int FteTarget(HrEmployeeRecord employee, string jurisdiction, ISet<DateOnly> holidays, DateOnly from, DateOnly to)
    {
        var days = 0;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !holidays.Contains(day) && IsEmployed(employee, day))
            {
                days++;
            }
        }

        var dailyMinutes = ReconciliationLimits.FullTimeWeeklyHours(jurisdiction) * 60m / DefaultWorkDays;
        return (int)decimal.Round(days * dailyMinutes * employee.FteRatio, 0, MidpointRounding.AwayFromZero);
    }

    private static List<OvertimeTierDto> FallbackTiers(int statutory, int surplus)
    {
        var tiers = new List<OvertimeTierDto>();
        if (statutory > 0)
        {
            tiers.Add(new OvertimeTierDto("statutory", "weekly", statutory, 25m, PayrollWageTypes.Overtime125));
        }
        else if (surplus > 0)
        {
            tiers.Add(new OvertimeTierDto("target_surplus", "daily", surplus, 25m, PayrollWageTypes.Overtime125));
        }

        return tiers;
    }

    private static List<AnomalyFinding> PendingLeave(IEnumerable<LeaveRequest> requests, MonthContext context)
    {
        var found = new List<AnomalyFinding>();
        foreach (var request in requests.Where(x => string.Equals(x.Status, LeaveRequestStatuses.Pending, StringComparison.Ordinal)))
        {
            var submitted = request.CreatedAt is { } at ? DateOnly.FromDateTime(at) : context.Today;
            found.Add(new AnomalyFinding(
                ReconciliationAnomalyCodes.PendingLeaveApproval,
                Format(request.StartDate > context.From ? request.StartDate : context.From),
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["request_id"] = request.Id,
                    ["source"] = "human_resources",
                    ["leave_type"] = context.LeaveTypes.GetValueOrDefault(request.LeaveTypeId)?.Code,
                    ["start_date"] = Format(request.StartDate),
                    ["end_date"] = Format(request.EndDate),
                    ["days_waiting"] = Math.Max(0, context.Today.DayNumber - submitted.DayNumber),
                }));
        }

        return found;
    }

    private static LeaveMinutes LeaveOf(HrEmployeeRecord employee, TimeProfile? profile, IEnumerable<LeaveRequest> requests, MonthContext context, ISet<DateOnly> holidays)
    {
        var approved = requests.Where(x => string.Equals(x.Status, LeaveRequestStatuses.Approved, StringComparison.Ordinal)).ToList();
        if (approved.Count == 0)
        {
            return LeaveMinutes.None;
        }

        var workDays = Math.Clamp(profile?.WorkDaysPerWeek ?? DefaultWorkDays, 1, 7);
        var dailyMinutes = (int)decimal.Round((profile?.WeeklyHours ?? DefaultWeeklyHours) * 60m / workDays, 0, MidpointRounding.AwayFromZero);
        var paid = 0;
        var unpaid = 0;
        var sick = 0;
        var accident = 0;
        for (var day = context.From; day <= context.To; day = day.AddDays(1))
        {
            if (((int)day.DayOfWeek + 6) % 7 >= workDays || holidays.Contains(day) || !IsEmployed(employee, day))
            {
                continue;
            }

            var leave = approved.Find(x => x.StartDate <= day && x.EndDate >= day);
            if (leave is null)
            {
                continue;
            }

            var type = context.LeaveTypes.GetValueOrDefault(leave.LeaveTypeId);
            switch (type?.Category)
            {
                case "sick":
                    sick += dailyMinutes;
                    break;
                case "accident":
                    accident += dailyMinutes;
                    break;
                case "unpaid":
                    unpaid += dailyMinutes;
                    break;
                default:
                    if (type is { IsPaid: false })
                    {
                        unpaid += dailyMinutes;
                    }
                    else
                    {
                        paid += dailyMinutes;
                    }

                    break;
            }
        }

        return new LeaveMinutes(paid, unpaid, sick, accident);
    }

    private static List<ReconciliationAnomalyDto> Attach(IEnumerable<AnomalyFinding> found, HrEmployeeRecord employee) =>
        [.. found.Select(x => new ReconciliationAnomalyDto(x.Code, ReconciliationAnomalyCodes.SeverityOf(x.Code), employee.Id, employee.FullName, x.Date, x.Details))];

    private async Task<MonthContext> LoadAsync(List<HrEmployeeRecord> staff, (DateOnly From, DateOnly To) period, CancellationToken cancellationToken)
    {
        var userIds = staff.Where(x => x.UserId is not null).Select(x => x.UserId!.Value).Distinct().ToList();
        var employeeIds = staff.ConvertAll(x => x.Id);
        var country = tenant.TenantId is { } tenantId ? (await sources.Tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false))?.Country : null;
        var (from, to) = period;
        var profiles = await sources.Profiles.ListAsync(x => userIds.Contains(x.UserId), cancellationToken).ConfigureAwait(false);
        var requests = await sources.Leaves.ListAsync(x => employeeIds.Contains(x.EmployeeId) && x.EndDate >= from && x.StartDate <= to && LeaveStatuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        var types = await sources.LeaveTypes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return new MonthContext(
            from,
            to,
            TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime),
            country,
            profiles.GroupBy(x => x.UserId).ToDictionary(x => x.Key, x => x.First()),
            await LoadEventsAsync(userIds, from, to, cancellationToken).ConfigureAwait(false),
            requests,
            types.ToDictionary(x => x.Id));
    }

    private async Task<Dictionary<Guid, List<ClockEvent>>> LoadEventsAsync(List<Guid> userIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var grouped = new Dictionary<Guid, List<ClockEvent>>();
        if (userIds.Count == 0)
        {
            return grouped;
        }

        var first = TimeClock.StartOfDayUtc(from.AddDays(-1));
        var after = TimeClock.StartOfDayUtc(to.AddDays(2));
        var found = await sources.Events.ListAsync(x => userIds.Contains(x.UserId) && x.VoidedAt == null && x.OccurredAt >= first && x.OccurredAt < after, cancellationToken).ConfigureAwait(false);
        foreach (var group in found.GroupBy(x => x.UserId))
        {
            grouped[group.Key] = [.. group];
        }

        return grouped;
    }

    private async Task<Evaluation> EvaluateAsync(HrEmployeeRecord employee, MonthContext context, CancellationToken cancellationToken)
    {
        var profile = employee.UserId is { } id ? context.Profiles.GetValueOrDefault(id) : null;
        var jurisdiction = JurisdictionOf(profile, context.Country);
        var holidays = (await absences.HolidaysAsync(profile?.Canton, context.From, context.To, cancellationToken).ConfigureAwait(false)).Select(x => DateOnly.FromDateTime(x.Date)).ToHashSet();
        var mine = context.Leaves.Where(x => x.EmployeeId == employee.Id).ToList();
        var summaries = mine.ConvertAll(x => new ReconciliationLeave(x.Id, x.StartDate, x.EndDate, x.Status));
        var fteTarget = FteTarget(employee, jurisdiction, holidays, context.From, context.To);
        var leave = LeaveOf(employee, profile, mine, context, holidays);
        var found = PendingLeave(mine, context);
        if (employee.UserId is not { } userId)
        {
            found.Add(new AnomalyFinding(ReconciliationAnomalyCodes.NoTimeAccount, Date: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = "employee_not_linked_to_user" }));
            found.AddRange(AttendanceAnomalyRules.LeaveOverlaps(summaries, new Dictionary<DateOnly, int>(), context.From, context.To));
            var empty = PayableHoursDto.Compute(new PayableHoursFacts(0, [], 0, 0, leave, 0, 0, fteTarget));
            return new Evaluation(jurisdiction, NoRecording, empty, Attach(found, employee));
        }

        var report = await calculator.EvaluateAsync(userId, context.From, context.To, cancellationToken).ConfigureAwait(false);
        var days = report.Days.Select(x => new ReconciliationDay(
            DateOnly.FromDateTime(x.Date),
            x.TargetMinutes,
            x.WorkedMinutes,
            x.Absence,
            x.RestBeforeMinutes,
            x.BreakMinutes,
            x.FirstIn,
            x.LastOut)).ToList();
        var detailed = string.Equals(report.RecordingMode, TimeRecordingMode.Detailed, StringComparison.Ordinal);
        if (detailed)
        {
            var punches = context.Events.GetValueOrDefault(userId, []).Select(x => new ReconciliationPunch(TimeClock.ToLocal(x.OccurredAt).DateTime, x.EventType));
            found.AddRange(AttendanceAnomalyRules.UnpairedPunches(punches, context.From, context.To, context.Today));
            found.AddRange(AttendanceAnomalyRules.ScheduledWithoutRecord(days, context.Today));
        }

        found.AddRange(AttendanceAnomalyRules.LeaveOverlaps(summaries, days.ToDictionary(x => x.Date, x => x.WorkedMinutes), context.From, context.To));
        var facts = await OvertimeFactsAsync(userId, report, jurisdiction, context.To, cancellationToken).ConfigureAwait(false);
        found.AddRange(AttendanceAnomalyRules.Overtime(facts));
        if (string.Equals(jurisdiction, TimeJurisdictions.Italy, StringComparison.Ordinal))
        {
            found.AddRange(AttendanceAnomalyRules.ItalianDailyRest(days));
            found.AddRange(AttendanceAnomalyRules.ItalianWeeklyAverage(userId, days));
        }
        else
        {
            found.AddRange(AttendanceAnomalyRules.SwissDailyRest(days));
            found.AddRange(AttendanceAnomalyRules.SwissWeeklyLimit(report.Weeks.Select(x => new ReconciliationWeek(DateOnly.FromDateTime(x.WeekStart), x.WorkedMinutes, x.LegalMaximumMinutes)), context.From));
            if (detailed)
            {
                found.AddRange(AttendanceAnomalyRules.SwissBreaks(userId, days));
            }
        }

        var tiers = facts.Tiers.Count > 0 ? facts.Tiers : FallbackTiers(report.StatutoryOvertimeMinutes, facts.TargetSurplusMinutes);
        var holidayMinutes = report.Days.Where(x => x.WorkedMinutes > 0 && (x.SundayWork || x.Absence is not null)).Sum(x => x.WorkedMinutes);
        var breakdown = PayableHoursDto.Compute(new PayableHoursFacts(
            report.WorkedMinutes,
            tiers,
            report.Days.Sum(x => x.NightMinutes),
            holidayMinutes,
            leave,
            report.CreditedMinutes,
            report.TargetMinutes,
            fteTarget));
        return new Evaluation(jurisdiction, report.RecordingMode, breakdown, Attach(found, employee));
    }

    private async Task<OvertimeFacts> OvertimeFactsAsync(Guid userId, WorkingTimeReport report, string jurisdiction, DateOnly to, CancellationToken cancellationToken)
    {
        var month = await overtime.CalculateAsync(userId, new DateOnly(to.Year, to.Month, 1), to, cancellationToken).ConfigureAwait(false);
        var tiers = month.Totals.Select(x => new OvertimeTierDto(x.RuleCode, x.Basis, x.Minutes, x.PremiumPercent, x.WageTypeCode)).ToList();
        var surplus = report.Days.Where(x => x.TargetMinutes > 0 && x.WorkedMinutes > x.TargetMinutes).Sum(x => x.WorkedMinutes - x.TargetMinutes);
        int? yearToDate = null;
        if (string.Equals(jurisdiction, TimeJurisdictions.Italy, StringComparison.Ordinal) && (tiers.Sum(x => x.Minutes) > 0 || surplus > 0))
        {
            var year = await overtime.CalculateAsync(userId, new DateOnly(to.Year, 1, 1), to, cancellationToken).ConfigureAwait(false);
            yearToDate = year.Totals.Sum(x => x.Minutes);
        }

        return new OvertimeFacts(jurisdiction, tiers, surplus, report.StatutoryOvertimeYearMinutes, report.StatutoryOvertimeCapMinutes, yearToDate);
    }

    private sealed record MonthContext(
        DateOnly From,
        DateOnly To,
        DateOnly Today,
        string? Country,
        IReadOnlyDictionary<Guid, TimeProfile> Profiles,
        IReadOnlyDictionary<Guid, List<ClockEvent>> Events,
        IReadOnlyList<LeaveRequest> Leaves,
        IReadOnlyDictionary<Guid, LeaveType> LeaveTypes);

    private sealed record Evaluation(string Jurisdiction, string RecordingMode, PayableHoursDto Breakdown, IReadOnlyList<ReconciliationAnomalyDto> Anomalies);
}
