<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Application\Commands\RecordSimplifiedDailyAttendanceCommand;
use Modules\AttendanceTracking\Application\Dto\ClockOutcome;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;

/**
 * The daily entry of the simplified recording (art. 73b OLL 1) and of the waiver (art. 73a): the total duration of a day and the work mode,
 * without start, end or break. The entry is written as a punch at noon of the day (or now, for today), so the day is evaluated like any other.
 */
final class RecordSimplifiedDailyAttendanceHandler
{
    private const int MAXIMUM_DAY_MINUTES = 1440;

    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly RecordAttendanceClockInOutHandler $recorder,
    ) {}

    /**
     * @throws AttendanceException
     */
    public function handle(RecordSimplifiedDailyAttendanceCommand $command): ClockOutcome
    {
        if ($command->durationMinutes < 0 || $command->durationMinutes > self::MAXIMUM_DAY_MINUTES) {
            throw AttendanceException::because('duration_out_of_range', ['maximum' => self::MAXIMUM_DAY_MINUTES]);
        }

        $timezone = $this->directory->profile($command->employeeId)->jurisdiction->timezone();
        $day = $command->workDate->format('Y-m-d');
        $now = CarbonImmutable::now();

        if ($day > $now->setTimezone($timezone)->format('Y-m-d')) {
            throw AttendanceException::because('event_in_future');
        }

        $noon = CarbonImmutable::parse($day.' 12:00:00', $timezone)->utc();
        $at = $noon > $now ? $now : $noon;

        return $this->recorder->handle(new RecordAttendanceClockInOutCommand(
            employeeId: $command->employeeId,
            eventType: ClockEventType::SimplifiedDailyEntry,
            workMode: $command->workMode,
            channel: $command->channel,
            occurredAt: $at,
            recordedByUserId: $command->recordedByUserId,
            durationMinutes: $command->durationMinutes,
        ));
    }
}
