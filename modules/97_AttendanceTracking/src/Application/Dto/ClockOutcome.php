<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Dto;

use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

/**
 * The result of a punch: the stored event, whether it repeated an event that already existed, and the timesheet of its day after the evaluation.
 */
final readonly class ClockOutcome
{
    public function __construct(
        public AttendanceClockEvent $event,
        public bool $duplicate,
        public ?DailyAttendanceTimesheet $timesheet,
    ) {}
}
