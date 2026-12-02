<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Application\Commands\RequestAttendanceCorrectionAnomalyCommand;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\TimeEntryAuditLogService;
use Modules\AttendanceTracking\Domain\Enums\AuditLogAction;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

/**
 * Files a correction request. The punch is described, not written: the log stays untouched until the personnel office approves.
 */
final class RequestAttendanceCorrectionAnomalyHandler
{
    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly TimeEntryAuditLogService $auditLogs,
    ) {}

    /**
     * @throws AttendanceException
     */
    public function handle(RequestAttendanceCorrectionAnomalyCommand $command): AttendanceCorrectionRequest
    {
        $employee = $this->directory->employee($command->employeeId);
        $timezone = $this->directory->profile((string) $employee->id)->jurisdiction->timezone();
        $day = $command->workDate->format('Y-m-d');

        if ($day > CarbonImmutable::now()->setTimezone($timezone)->format('Y-m-d')) {
            throw AttendanceException::because('event_in_future');
        }

        $closed = DailyAttendanceTimesheet::query()->where('employee_id', $command->employeeId)->where('work_date', $day)->where('status', TimesheetStatus::ClosedForPayroll->value)->exists();

        if ($closed) {
            throw AttendanceException::because('period_closed', ['work_date' => $day], 409);
        }

        $instant = null;

        if ($command->eventType === ClockEventType::SimplifiedDailyEntry) {
            if ($command->durationMinutes === null || $command->durationMinutes < 0 || $command->durationMinutes > 1440) {
                throw AttendanceException::because('duration_out_of_range', ['maximum' => 1440]);
            }
        } else {
            if (! $command->timestamp instanceof CarbonImmutable) {
                throw AttendanceException::because('timestamp_required');
            }

            // The wall-clock time the employee typed is read in the timezone of the employee.
            $local = CarbonImmutable::parse($command->timestamp->format('Y-m-d H:i:s'), $timezone);
            $dayOfPunch = $local->format('Y-m-d');

            if ($dayOfPunch !== $day && $dayOfPunch !== $command->workDate->addDay()->format('Y-m-d')) {
                throw AttendanceException::because('timestamp_outside_day', ['work_date' => $day]);
            }

            if ($local->getTimestamp() > CarbonImmutable::now()->getTimestamp() + 300) {
                throw AttendanceException::because('event_in_future');
            }

            $instant = $local->utc();
        }

        $duplicate = AttendanceCorrectionRequest::query()
            ->where('employee_id', $command->employeeId)->where('work_date', $day)
            ->where('requested_event_type', $command->eventType->value)->where('status', CorrectionStatus::Pending->value)
            ->get()->contains(static fn (AttendanceCorrectionRequest $request): bool => $request->requested_timestamp?->getTimestamp() === $instant?->getTimestamp()
                && $request->requested_duration_minutes === $command->durationMinutes);

        if ($duplicate) {
            throw AttendanceException::because('correction_already_pending', [], 409);
        }

        return DB::transaction(function () use ($command, $day, $instant): AttendanceCorrectionRequest {
            $correction = AttendanceCorrectionRequest::query()->create([
                'employee_id' => $command->employeeId,
                'work_date' => $day,
                'requested_event_type' => $command->eventType,
                'requested_timestamp' => $instant,
                'requested_duration_minutes' => $command->eventType === ClockEventType::SimplifiedDailyEntry ? $command->durationMinutes : null,
                'requested_work_mode' => $command->workMode,
                'reason_code' => $command->reason,
                'notes' => $command->notes,
                'status' => CorrectionStatus::Pending,
                'requested_by_user_id' => $command->requestedByUserId,
            ]);

            $reasonText = $command->notes !== null && trim($command->notes) !== ''
                ? $command->reason->value.': '.trim($command->notes)
                : $command->reason->value;

            $this->auditLogs->record(
                employeeId: $command->employeeId,
                action: AuditLogAction::Rectified,
                timeEntryId: (string) $correction->id,
                oldValues: null,
                newValues: [
                    'correction_request_id' => (string) $correction->id,
                    'work_date' => $day,
                    'requested_event_type' => $command->eventType->value,
                    'requested_timestamp' => $instant?->toIso8601String(),
                    'requested_duration_minutes' => $correction->requested_duration_minutes,
                    'status' => CorrectionStatus::Pending->value,
                ],
                reason: $reasonText,
                performedByUserId: $command->requestedByUserId,
                ipAddress: $command->ipAddress,
                userAgent: $command->userAgent,
            );

            return $correction;
        });
    }
}
