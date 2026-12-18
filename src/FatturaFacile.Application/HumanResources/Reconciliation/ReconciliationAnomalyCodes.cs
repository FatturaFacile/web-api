// <copyright file="ReconciliationAnomalyCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// The anomalies the monthly payroll reconciliation looks for. A blocking anomaly refuses the lock of the month unless it is
/// overridden with an acknowledged reason; a warning never blocks.
/// </summary>
public static class ReconciliationAnomalyCodes
{
    /// <summary>The severity that refuses the lock.</summary>
    public const string Blocking = "blocking";

    /// <summary>The severity that never refuses the lock.</summary>
    public const string Warning = "warning";

    /// <summary>A clock in with no clock out.</summary>
    public const string MissingClockOut = "missing_clock_out";

    /// <summary>A clock out with no clock in.</summary>
    public const string OrphanClockOut = "orphan_clock_out";

    /// <summary>A scheduled day in the past with no record and no absence.</summary>
    public const string ScheduledWithoutRecord = "scheduled_without_record";

    /// <summary>A leave request still waiting for approval.</summary>
    public const string PendingLeaveApproval = "pending_leave_approval";

    /// <summary>Two leave requests that cover the same day.</summary>
    public const string LeaveOverlap = "leave_overlap";

    /// <summary>Approved leave on a day with recorded work.</summary>
    public const string LeaveOverlapsAttendance = "leave_overlaps_attendance";

    /// <summary>A daily rest below the legal minimum.</summary>
    public const string DailyRestViolation = "daily_rest_violation";

    /// <summary>A daily rest that was reduced but is above the legal minimum.</summary>
    public const string DailyRestReduced = "daily_rest_reduced";

    /// <summary>A week above the legal weekly maximum (Switzerland).</summary>
    public const string WeeklyLimitExceeded = "weekly_limit_exceeded";

    /// <summary>An average week above 48 hours (Italy).</summary>
    public const string Weekly48hAverageExceeded = "weekly_48h_average_exceeded";

    /// <summary>A day without the mandatory break (Switzerland).</summary>
    public const string BreakMissing = "break_missing";

    /// <summary>More statutory overtime in the year than the cap allows (Switzerland).</summary>
    public const string StatutoryOvertimeCapExceeded = "statutory_overtime_cap_exceeded";

    /// <summary>More overtime in the year than the annual limit allows (Italy).</summary>
    public const string OvertimeAnnualLimitExceeded = "overtime_annual_limit_exceeded";

    /// <summary>More overtime in the month than the company limit.</summary>
    public const string OvertimeMonthlyLimitExceeded = "overtime_monthly_limit_exceeded";

    /// <summary>A surplus over the target with no overtime rule to pay it.</summary>
    public const string OvertimeWithoutRule = "overtime_without_rule";

    /// <summary>Overtime of a rule that has no wage type.</summary>
    public const string OvertimeRuleWithoutWageType = "overtime_rule_without_wage_type";

    /// <summary>An employee with no user, so no working time account.</summary>
    public const string NoTimeAccount = "no_time_account";

    private static readonly string[] BlockingCodes =
    [
        MissingClockOut,
        OrphanClockOut,
        ScheduledWithoutRecord,
        PendingLeaveApproval,
        LeaveOverlap,
        DailyRestViolation,
        Weekly48hAverageExceeded,
        StatutoryOvertimeCapExceeded,
        OvertimeAnnualLimitExceeded,
    ];

    /// <summary>Gets every code.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        MissingClockOut,
        OrphanClockOut,
        ScheduledWithoutRecord,
        PendingLeaveApproval,
        LeaveOverlap,
        LeaveOverlapsAttendance,
        DailyRestViolation,
        DailyRestReduced,
        WeeklyLimitExceeded,
        Weekly48hAverageExceeded,
        BreakMissing,
        StatutoryOvertimeCapExceeded,
        OvertimeAnnualLimitExceeded,
        OvertimeMonthlyLimitExceeded,
        OvertimeWithoutRule,
        OvertimeRuleWithoutWageType,
        NoTimeAccount,
    ];

    /// <summary>Gets the two severities.</summary>
    public static IReadOnlyList<string> Severities { get; } = [Blocking, Warning];

    /// <summary>Tells the severity of an anomaly.</summary>
    /// <param name="code">The code.</param>
    /// <returns>Blocking or warning.</returns>
    public static string SeverityOf(string code) => BlockingCodes.Contains(code, StringComparer.Ordinal) ? Blocking : Warning;
}
