<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum ClockEventType: string
{
    use HasValues;

    case ClockIn = 'clock_in';
    case BreakStart = 'break_start';
    case BreakEnd = 'break_end';
    case ClockOut = 'clock_out';
    /** The total duration of the day (SECO art. 73b), without start, end and break times. */
    case SimplifiedDailyEntry = 'simplified_daily_entry';
}
