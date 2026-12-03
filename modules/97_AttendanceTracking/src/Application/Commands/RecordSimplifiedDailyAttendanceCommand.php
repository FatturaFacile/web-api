<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * Record the total duration of a day for an employee under the simplified recording of art. 73b OLL 1.
 */
final readonly class RecordSimplifiedDailyAttendanceCommand
{
    public function __construct(
        public string $employeeId,
        public CarbonImmutable $workDate,
        public int $durationMinutes,
        public WorkMode $workMode,
        public ClockChannel $channel,
        public ?string $recordedByUserId = null,
    ) {}
}
