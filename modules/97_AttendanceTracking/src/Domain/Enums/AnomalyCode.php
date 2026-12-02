<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * The stable codes of the anomalies of a day. The client translates them (ATTENDANCE.ANOMALY_<CODE>) and the export prints them.
 */
enum AnomalyCode: string
{
    use HasValues;

    case ChArgArt15BreakShortfall = 'CH_ARG_ART15_BREAK_SHORTFALL';
    case ChArgDailyRestUnder11h = 'CH_ARG_DAILY_REST_UNDER_11H';
    case ChArgWeeklyMaxExceeded = 'CH_ARG_WEEKLY_MAX_EXCEEDED';
    case ItDlgs66Break6hMissing = 'IT_DLGS66_BREAK_6H_MISSING';
    case ItDlgs66Rest11hViolation = 'IT_DLGS66_REST_11H_VIOLATION';
    case ItDlgs66Weekly48hAvgExceeded = 'IT_DLGS66_WEEKLY_48H_AVG_EXCEEDED';
    case ItDlgs66AnnualOvertimeCapExceeded = 'IT_DLGS66_ANNUAL_OVERTIME_CAP_EXCEEDED';
    case ItDlgs66WeeklyRest35hViolation = 'IT_DLGS66_WEEKLY_REST_35H_VIOLATION';
    case FrontaliereTelework25PctThresholdWarning = 'FRONTALIERE_TELEWORK_25PCT_THRESHOLD_WARNING';
    case MissingClockOut = 'MISSING_CLOCK_OUT';
    case OutsideGeofence = 'OUTSIDE_GEOFENCE';

    /** Whether the day needs a decision of the personnel office before the month can be closed. */
    public function needsReview(): bool
    {
        return $this === self::MissingClockOut || $this === self::OutsideGeofence;
    }
}
