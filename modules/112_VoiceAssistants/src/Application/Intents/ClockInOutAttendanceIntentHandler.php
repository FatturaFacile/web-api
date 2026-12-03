<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\Lang;
use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Application\Handlers\RecordAttendanceClockInOutHandler;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Support\SpokenNumber;

/**
 * Starts or stops the attendance shift of the speaker (Mod 072). Without a direction the next punch of the shift is recorded; with "in" or "out" the
 * shift must be in the matching state. The punch goes through the regular attendance handler, so geofence, sequence and labour-law rules all apply.
 */
final class ClockInOutAttendanceIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly AttendanceDirectory $directory, private readonly RecordAttendanceClockInOutHandler $recorder) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::ClockInOutAttendance;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = RecordAttendanceClockInOutCommand::class;

        try {
            $employee = $this->directory->employeeOfUser($context->user);
        } catch (AttendanceException $exception) {
            return IntentResult::fail('attendance.no_employee', $exception->errorCode(), $executed);
        }

        $employeeId = (string) $employee->id;
        $state = $this->recorder->shiftState($employeeId, CarbonImmutable::now())['state'];
        $direction = $this->direction($context->slotString('action'));

        if ($direction === ClockEventType::ClockIn && $state !== 'out') {
            return IntentResult::fail('attendance.already_in', 'already_clocked_in', $executed);
        }

        if ($direction === ClockEventType::ClockOut && $state === 'out') {
            return IntentResult::fail('attendance.already_out', 'already_clocked_out', $executed);
        }

        $type = $direction ?? ($state === 'out' ? ClockEventType::ClockIn : ClockEventType::ClockOut);
        $latitude = SpokenNumber::decimal($context->slot('latitude'));
        $longitude = SpokenNumber::decimal($context->slot('longitude'));

        try {
            $outcome = $this->recorder->handle(new RecordAttendanceClockInOutCommand(
                employeeId: $employeeId,
                eventType: $type,
                workMode: WorkMode::OnSiteOffice,
                channel: ClockChannel::MobileApp,
                latitude: $latitude,
                longitude: $longitude,
                badgeOrDeviceIdentifier: 'voice:'.$context->platform->value,
                recordedByUserId: (string) $context->user->id,
                notes: $context->platform->value,
            ));
        } catch (AttendanceException $exception) {
            $key = 'attendance_tracking.errors.'.$exception->errorCode();

            return IntentResult::fail('attendance.rejected', $exception->errorCode(), $executed, [
                'reason' => Lang::has($key) ? __($key, array_map('strval', array_filter($exception->context(), 'is_scalar'))) : $exception->errorCode(),
            ]);
        }

        $time = $outcome->event->occurred_at->setTimezone((string) $outcome->event->timezone)->format('H:i');
        $key = $type === ClockEventType::ClockIn ? 'attendance.clock_in' : 'attendance.clock_out';

        return IntentResult::say($key, $executed, ['time' => $time, 'name' => (string) $context->user->name], [
            'event_type' => $type->value,
            'occurred_at' => $outcome->event->occurred_at->toIso8601String(),
            'duplicate' => $outcome->duplicate,
        ]);
    }

    private function direction(?string $action): ?ClockEventType
    {
        return match (mb_strtolower(trim((string) $action))) {
            'in', 'start', 'clock_in', 'begin' => ClockEventType::ClockIn,
            'out', 'stop', 'end', 'clock_out' => ClockEventType::ClockOut,
            default => null,
        };
    }
}
