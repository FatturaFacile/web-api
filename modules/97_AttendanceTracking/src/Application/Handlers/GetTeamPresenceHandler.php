<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\HumanResources\Models\Employee;

/**
 * Who is working, on a break or out right now. The state of each employee is read from the last punch inside the longest plausible shift:
 * an older open shift is a forgotten clock out and counts as out, like in the shift state of the clock.
 */
final class GetTeamPresenceHandler
{
    public const int MAX_EMPLOYEES = 500;

    /**
     * @return array{employees: list<array<string, mixed>>, totals: array{working: int, break: int, out: int}}
     */
    public function handle(?string $state = null, ?string $departmentId = null): array
    {
        $employees = Employee::query()
            ->whereNull('termination_date')
            ->when($departmentId !== null, static fn ($query) => $query->where('department_id', $departmentId))
            ->orderBy('full_name')
            ->limit(self::MAX_EMPLOYEES)
            ->get(['id', 'full_name', 'employee_number', 'department_id']);

        $now = CarbonImmutable::now();
        $since = $now->subMinutes(EvaluateDailyLaborLawComplianceHandler::MAXIMUM_SHIFT_MINUTES);

        $latest = AttendanceClockEvent::query()
            ->whereIn('employee_id', $employees->pluck('id')->all())
            ->where('occurred_at', '>=', $since)
            ->where('occurred_at', '<=', $now)
            ->where('event_type', '!=', ClockEventType::SimplifiedDailyEntry->value)
            ->orderBy('occurred_at')
            ->orderBy('id')
            ->get()
            ->keyBy('employee_id');

        $totals = ['working' => 0, 'break' => 0, 'out' => 0];
        $rows = [];

        foreach ($employees as $employee) {
            $last = $latest->get($employee->id);
            $current = $last instanceof AttendanceClockEvent
                ? match ($last->event_type) {
                    ClockEventType::ClockIn, ClockEventType::BreakEnd => 'working',
                    ClockEventType::BreakStart => 'break',
                    default => 'out',
                }
            : 'out';
            $totals[$current]++;

            if ($state !== null && $state !== $current) {
                continue;
            }

            $rows[] = [
                'employee_id' => (string) $employee->id,
                'full_name' => (string) $employee->full_name,
                'employee_number' => $employee->employee_number,
                'department_id' => $employee->department_id,
                'state' => $current,
                'since' => $last instanceof AttendanceClockEvent && $current !== 'out' ? $last->occurred_at->toIso8601String() : null,
                'last_event_type' => $last instanceof AttendanceClockEvent ? $last->event_type->value : null,
                'is_within_geofence' => $last instanceof AttendanceClockEvent && $current !== 'out' ? $last->is_within_geofence : null,
                'virtual_geofence_site_id' => $last instanceof AttendanceClockEvent && $current !== 'out' ? $last->virtual_geofence_site_id : null,
            ];
        }

        return ['employees' => $rows, 'totals' => $totals];
    }
}
