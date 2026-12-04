<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

/**
 * The anomalies the monthly payroll reconciliation looks for. A blocking anomaly refuses the lock of the month unless it is
 * overridden with an acknowledged reason; a warning never blocks.
 */
enum AnomalyCode: string
{
    case MissingClockOut = 'missing_clock_out';
    case OrphanClockOut = 'orphan_clock_out';
    case ScheduledWithoutRecord = 'scheduled_without_record';
    case PendingLeaveApproval = 'pending_leave_approval';
    case LeaveOverlap = 'leave_overlap';
    case LeaveOverlapsAttendance = 'leave_overlaps_attendance';
    case DailyRestViolation = 'daily_rest_violation';
    case DailyRestReduced = 'daily_rest_reduced';
    case WeeklyLimitExceeded = 'weekly_limit_exceeded';
    case Weekly48hAverageExceeded = 'weekly_48h_average_exceeded';
    case BreakMissing = 'break_missing';
    case StatutoryOvertimeCapExceeded = 'statutory_overtime_cap_exceeded';
    case OvertimeAnnualLimitExceeded = 'overtime_annual_limit_exceeded';
    case OvertimeMonthlyLimitExceeded = 'overtime_monthly_limit_exceeded';
    case OvertimeWithoutRule = 'overtime_without_rule';
    case OvertimeRuleWithoutWageType = 'overtime_rule_without_wage_type';
    case NoTimeAccount = 'no_time_account';

    public const string Blocking = 'blocking';

    public const string Warning = 'warning';

    /**
     * @return 'blocking'|'warning'
     */
    public function severity(): string
    {
        return match ($this) {
            self::MissingClockOut,
            self::OrphanClockOut,
            self::ScheduledWithoutRecord,
            self::PendingLeaveApproval,
            self::LeaveOverlap,
            self::DailyRestViolation,
            self::Weekly48hAverageExceeded,
            self::StatutoryOvertimeCapExceeded,
            self::OvertimeAnnualLimitExceeded => self::Blocking,
            default => self::Warning,
        };
    }
}
