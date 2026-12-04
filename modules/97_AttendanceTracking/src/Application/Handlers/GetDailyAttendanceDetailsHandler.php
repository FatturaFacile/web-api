<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Illuminate\Support\Collection;
use Modules\AttendanceTracking\Application\Queries\GetDailyAttendanceDetailsQuery;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;

/**
 * Full breakdown of one day for an employee: daily summary, chronological punches, correction requests, and immutable audit log entries.
 */
final class GetDailyAttendanceDetailsHandler
{
    public function __construct(private readonly AttendanceDirectory $directory) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetDailyAttendanceDetailsQuery $query): array
    {
        $employee = $this->directory->employee($query->employeeId);
        $profile = $this->directory->profile($query->employeeId);
        $day = $query->workDate->format('Y-m-d');

        $timesheet = DailyAttendanceTimesheet::query()
            ->where('employee_id', $query->employeeId)
            ->where('work_date', $day)
            ->first();

        /** @var Collection<int, AttendanceClockEvent> $events */
        $events = AttendanceClockEvent::query()
            ->with('site')
            ->where('employee_id', $query->employeeId)
            ->where('work_date', $day)
            ->orderBy('occurred_at')
            ->orderBy('id')
            ->get();

        /** @var Collection<int, AttendanceCorrectionRequest> $corrections */
        $corrections = AttendanceCorrectionRequest::query()
            ->where('employee_id', $query->employeeId)
            ->where('work_date', $day)
            ->orderByDesc('created_at')
            ->get();

        $relatedIds = array_values(array_unique(array_merge(
            $events->pluck('id')->map(static fn ($id): string => (string) $id)->all(),
            $corrections->pluck('id')->map(static fn ($id): string => (string) $id)->all(),
        )));

        $auditLogs = $relatedIds === []
            ? collect()
            : TimeEntryAuditLog::query()
                ->where('employee_id', $query->employeeId)
                ->whereIn('time_entry_id', $relatedIds)
                ->orderByDesc('performed_at')
                ->get();

        return [
            'work_date' => $day,
            'employee' => $employee,
            'profile' => $profile,
            'timesheet' => $timesheet,
            'events' => $events,
            'corrections' => $corrections,
            'audit_logs' => $auditLogs,
        ];
    }
}
