<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\CorrectionReason;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * An employee justifies a missing or wrong punch (giustificativo di mancata timbratura).
 */
final readonly class RequestAttendanceCorrectionAnomalyCommand
{
    public function __construct(
        public string $employeeId,
        public CarbonImmutable $workDate,
        public ClockEventType $eventType,
        /** The wall-clock time of the punch, already read in the timezone of the employee (null for a simplified daily entry). */
        public ?CarbonImmutable $timestamp,
        public ?int $durationMinutes,
        public WorkMode $workMode,
        public CorrectionReason $reason,
        public ?string $notes,
        public ?string $requestedByUserId,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
    ) {}
}
