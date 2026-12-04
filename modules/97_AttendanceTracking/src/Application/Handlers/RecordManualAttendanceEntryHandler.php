<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Application\Commands\RecordManualAttendanceEntryCommand;
use Modules\AttendanceTracking\Application\Dto\ClockOutcome;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;

/**
 * Writes a manual punch for an employee through the same immutable log as every other punch: it is marked as a rectification, carries the
 * mandatory reason in the audit log, and the day, the compliance flags and the time bank follow. Nobody enters punches about their own time.
 */
final class RecordManualAttendanceEntryHandler
{
    public function __construct(private readonly RecordAttendanceClockInOutHandler $clock) {}

    /**
     * @throws AttendanceException audit_reason_required, self_review_forbidden, daily_entry_not_allowed
     */
    public function handle(RecordManualAttendanceEntryCommand $command): ClockOutcome
    {
        $reason = trim($command->reason);

        if ($reason === '') {
            throw AttendanceException::because('audit_reason_required', [], 422);
        }

        if ($command->actorEmployeeId !== null && $command->actorEmployeeId === $command->employeeId) {
            throw AttendanceException::because('self_review_forbidden', [], 403);
        }

        if ($command->eventType === ClockEventType::SimplifiedDailyEntry) {
            throw AttendanceException::because('daily_entry_not_allowed');
        }

        return $this->clock->handle(new RecordAttendanceClockInOutCommand(
            employeeId: $command->employeeId,
            eventType: $command->eventType,
            workMode: $command->workMode,
            channel: ClockChannel::Correction,
            occurredAt: $command->occurredAt,
            recordedByUserId: $command->recordedByUserId,
            isManualCorrection: true,
            anomalyReason: 'manual_entry',
            ipAddress: $command->ipAddress,
            userAgent: $command->userAgent,
            notes: $reason,
            auditReason: $reason,
        ));
    }
}
