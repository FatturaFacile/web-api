<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

/**
 * The personnel office acknowledges a day with anomalies (a law finding, a missing clock out, a punch outside the geofence) so the month can be
 * closed. The decision is kept with the user, the instant and a note; a new punch or correction on the day reopens the decision.
 */
final class ValidateDailyTimesheetHandler
{
    /**
     * @throws AttendanceException
     */
    public function handle(string $timesheetId, string $userId, ?string $note): DailyAttendanceTimesheet
    {
        $sheet = DailyAttendanceTimesheet::query()->find($timesheetId);

        if (! $sheet instanceof DailyAttendanceTimesheet) {
            throw AttendanceException::because('timesheet_not_found', [], 404);
        }

        if ($sheet->isClosed()) {
            throw AttendanceException::because('period_closed', ['work_date' => $sheet->work_date->format('Y-m-d')], 409);
        }

        $sheet->forceFill([
            'status' => TimesheetStatus::Validated,
            'validated_at' => CarbonImmutable::now(),
            'validated_by_user_id' => $userId,
            'validation_note' => $note,
        ])->save();

        return $sheet;
    }
}
