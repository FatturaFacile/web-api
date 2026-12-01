<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Application\Commands\ReviewAttendanceCorrectionCommand;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;

/**
 * The personnel office decides a correction request. An approval writes the manual punch to the log (channel "correction", flagged as a manual
 * correction with the reason) and the day is evaluated again; a rejection keeps the log as it is and records why. Nobody reviews a request about
 * the own time (separation of duties).
 */
final class ReviewAttendanceCorrectionHandler
{
    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly RecordAttendanceClockInOutHandler $recorder,
    ) {}

    /**
     * @throws AttendanceException
     */
    public function handle(ReviewAttendanceCorrectionCommand $command): AttendanceCorrectionRequest
    {
        return DB::transaction(function () use ($command): AttendanceCorrectionRequest {
            $request = AttendanceCorrectionRequest::query()->find($command->correctionId);

            if (! $request instanceof AttendanceCorrectionRequest) {
                throw AttendanceException::because('correction_not_found', [], 404);
            }

            if ($request->status !== CorrectionStatus::Pending) {
                throw AttendanceException::because('correction_already_reviewed', [], 409);
            }

            $employee = $this->directory->employee($request->employee_id);

            if ($employee->user_id !== null && (string) $employee->user_id === $command->reviewerUserId) {
                throw AttendanceException::because('self_review_forbidden', [], 403);
            }

            if (! $command->approve) {
                if ($command->rejectionReason === null || trim($command->rejectionReason) === '') {
                    throw AttendanceException::because('rejection_reason_required');
                }

                $request->forceFill([
                    'status' => CorrectionStatus::Rejected,
                    'reviewed_by_user_id' => $command->reviewerUserId,
                    'reviewed_at' => CarbonImmutable::now(),
                    'rejection_reason' => $command->rejectionReason,
                ])->save();

                return $request;
            }

            $timezone = $this->directory->profile($request->employee_id)->jurisdiction->timezone();
            $occurredAt = $request->requested_event_type === ClockEventType::SimplifiedDailyEntry
                ? CarbonImmutable::parse($request->work_date->format('Y-m-d').' 12:00:00', $timezone)->utc()
                : $request->requested_timestamp?->toImmutable();

            $outcome = $this->recorder->handle(new RecordAttendanceClockInOutCommand(
                employeeId: $request->employee_id,
                eventType: $request->requested_event_type,
                workMode: $request->requested_work_mode,
                channel: ClockChannel::Correction,
                occurredAt: $occurredAt,
                recordedByUserId: $command->reviewerUserId,
                isManualCorrection: true,
                correctionRequestId: (string) $request->id,
                anomalyReason: $request->reason_code->value,
                durationMinutes: $request->requested_duration_minutes,
            ));

            $request->forceFill([
                'status' => CorrectionStatus::Approved,
                'reviewed_by_user_id' => $command->reviewerUserId,
                'reviewed_at' => CarbonImmutable::now(),
                'resulting_event_id' => (string) $outcome->event->id,
            ])->save();

            return $request;
        });
    }
}
