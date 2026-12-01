<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\AttendanceTracking\Application\Queries\ExportInspectionAuditReportQuery;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\HumanResources\Models\Employee;

/**
 * The inspection audit: one row per employee and day with the punches, the hours, the overtime split of the jurisdiction, the night and holiday
 * work, the findings of the labour law check and how many punches were manual corrections. Switzerland gets the SECO / ArG columns (regime,
 * Ueberstunden, Ueberzeit), Italy the LUL / D.Lgs. 66/2003 columns (ordinary and overtime minutes, meal voucher).
 */
final class ExportInspectionAuditReportHandler
{
    private const array SECO_COLUMNS = [
        'employee_number', 'employee_name', 'date', 'seco_regime', 'work_mode', 'clock_events', 'first_clock_in', 'last_clock_out', 'break_minutes', 'worked_minutes',
        'scheduled_minutes', 'ueberstunden_minutes', 'ueberzeit_minutes', 'night_minutes', 'sunday_holiday_minutes', 'compliance_status', 'anomalies', 'status', 'manual_corrections',
    ];

    private const array LUL_COLUMNS = [
        'employee_number', 'employee_name', 'date', 'work_mode', 'clock_events', 'first_clock_in', 'last_clock_out', 'break_minutes', 'ordinary_minutes', 'overtime_minutes',
        'night_minutes', 'sunday_holiday_minutes', 'meal_voucher', 'compliance_status', 'anomalies', 'status', 'manual_corrections',
    ];

    /**
     * @return array{jurisdiction: string, from: string, to: string, generated_at: string, columns: list<string>, rows: list<array<string, scalar|null>>}
     *
     * @throws AttendanceException
     */
    public function handle(ExportInspectionAuditReportQuery $query): array
    {
        $from = $query->from->format('Y-m-d');
        $to = $query->to->format('Y-m-d');

        if ($to < $from) {
            throw AttendanceException::because('range_invalid');
        }

        if ($query->from->diffInDays($query->to) > ExportInspectionAuditReportQuery::MAXIMUM_RANGE_DAYS) {
            throw AttendanceException::because('range_too_long', ['maximum_days' => ExportInspectionAuditReportQuery::MAXIMUM_RANGE_DAYS]);
        }

        $employeeIds = $query->departmentId === null ? null : Employee::query()->where('department_id', $query->departmentId)->pluck('id')->map(static fn ($id): string => (string) $id)->all();

        /** @var Collection<int, DailyAttendanceTimesheet> $sheets */
        $sheets = DailyAttendanceTimesheet::query()->with('employee')->where('jurisdiction', $query->jurisdiction->value)
            ->where('work_date', '>=', $from)->where('work_date', '<=', $to)
            ->when($query->employeeId !== null, static fn ($builder) => $builder->where('employee_id', $query->employeeId))
            ->when($employeeIds !== null, static fn ($builder) => $builder->whereIn('employee_id', $employeeIds))
            ->orderBy('work_date')->get();

        $events = AttendanceClockEvent::query()->whereIn('employee_id', $sheets->pluck('employee_id')->unique()->all())->where('work_date', '>=', $from)->where('work_date', '<=', $to)
            ->orderBy('occurred_at')->orderBy('id')->get()
            ->groupBy(static fn (AttendanceClockEvent $event): string => $event->employee_id.'|'.$event->work_date->format('Y-m-d'));

        $swiss = $query->jurisdiction === Jurisdiction::Switzerland;
        $timezone = $query->jurisdiction->timezone();
        $rows = [];

        foreach ($sheets->sortBy(static fn (DailyAttendanceTimesheet $sheet): string => ($sheet->employee?->full_name ?? '').'|'.$sheet->work_date->format('Y-m-d')) as $sheet) {
            $dayEvents = $events->get($sheet->employee_id.'|'.$sheet->work_date->format('Y-m-d'), collect());
            $overtime = $sheet->overtimeMinutes();
            $row = [
                'employee_number' => (string) $sheet->employee?->employee_number,
                'employee_name' => (string) $sheet->employee?->full_name,
                'date' => $sheet->work_date->format('Y-m-d'),
                'seco_regime' => $sheet->seco_regime?->value,
                'work_mode' => $sheet->work_mode?->value,
                'clock_events' => $this->timeline($dayEvents, $timezone),
                'first_clock_in' => $sheet->first_clock_in_at?->setTimezone($timezone)->format('H:i'),
                'last_clock_out' => $sheet->last_clock_out_at?->setTimezone($timezone)->format('H:i'),
                'break_minutes' => $sheet->break_minutes,
                'worked_minutes' => $sheet->actual_worked_minutes,
                'scheduled_minutes' => $sheet->scheduled_minutes,
                'ueberstunden_minutes' => $sheet->swiss_ueberstunden_minutes,
                'ueberzeit_minutes' => $sheet->swiss_ueberzeit_minutes,
                'ordinary_minutes' => max(0, $sheet->actual_worked_minutes - $overtime),
                'overtime_minutes' => $overtime,
                'night_minutes' => $sheet->night_shift_minutes,
                'sunday_holiday_minutes' => $sheet->sunday_holiday_minutes,
                'meal_voucher' => $sheet->meal_voucher_eligible ? 1 : 0,
                'compliance_status' => $sheet->compliance_status->value,
                'anomalies' => implode(' ', $sheet->anomalyCodes()),
                'status' => $sheet->status->value,
                'manual_corrections' => $dayEvents->filter(static fn (AttendanceClockEvent $event): bool => $event->is_manual_correction)->count(),
            ];

            $rows[] = array_intersect_key($row, array_flip($swiss ? self::SECO_COLUMNS : self::LUL_COLUMNS));
        }

        return [
            'jurisdiction' => $query->jurisdiction->value,
            'from' => $from,
            'to' => $to,
            'generated_at' => CarbonImmutable::now()->toIso8601String(),
            'columns' => $swiss ? self::SECO_COLUMNS : self::LUL_COLUMNS,
            'rows' => $rows,
        ];
    }

    /**
     * "08:30>12:30 | 13:30>17:30" for the work intervals of the day (the Σ duration of a simplified entry).
     *
     * @param  Collection<int, AttendanceClockEvent>  $events
     */
    private function timeline(Collection $events, string $timezone): string
    {
        $segments = [];
        $start = null;

        foreach ($events as $event) {
            $time = $event->occurred_at->setTimezone($timezone)->format('H:i');

            switch ($event->event_type) {
                case ClockEventType::SimplifiedDailyEntry:
                    $segments = ['Σ '.(int) $event->duration_minutes.'m'];

                    break;
                case ClockEventType::ClockIn:
                case ClockEventType::BreakEnd:
                    $start ??= $time;

                    break;
                case ClockEventType::BreakStart:
                case ClockEventType::ClockOut:
                    if ($start !== null) {
                        $segments[] = $start.'>'.$time;
                        $start = null;
                    }

                    break;
            }
        }

        if ($start !== null) {
            $segments[] = $start.'>?';
        }

        return implode(' | ', $segments);
    }
}
