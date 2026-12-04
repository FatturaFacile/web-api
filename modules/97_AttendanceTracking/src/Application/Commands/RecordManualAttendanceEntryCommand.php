<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * A punch entered by the personnel office for an employee (a missed or wrong punch). The reason is mandatory and goes to the audit log.
 */
final readonly class RecordManualAttendanceEntryCommand
{
    public function __construct(
        public string $employeeId,
        public ClockEventType $eventType,
        public CarbonImmutable $occurredAt,
        public WorkMode $workMode,
        public string $reason,
        public ?string $recordedByUserId,
        /** The employee record of the signed-in user, if any: nobody enters punches about their own time. */
        public ?string $actorEmployeeId = null,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
    ) {}
}
