<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\AttendanceTracking\Application\Queries\ExportSecoReportQuery;
use Modules\AttendanceTracking\Domain\Enums\AuditLogAction;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Domain\Services\SwissLaborComplianceEvaluator;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;
use Modules\HumanResources\Models\Employee;

/**
 * Switzerland SECO / OLL 1 (Art. 46 LL, Art. 73, 73a, 73b OLL 1, Art. 15 LL) full inspection audit report.
 * Includes start/end times, breaks (with Art. 15 LL >= 30m check), daily & weekly totals,
 * supplementary/overtime hours (Ueberstunden / Ueberzeit), Art. 73a/73b recording status,
 * compliance anomalies, and the immutable rectification log.
 */
final class ExportSecoReportHandler
{
    private const array COLUMNS = [
        'employee_number',
        'employee_name',
        'date',
        'iso_week',
        'seco_regime',
        'work_mode',
        'clock_events',
        'first_clock_in',
        'last_clock_out',
        'break_minutes',
        'break_30m_compliant',
        'worked_minutes',
        'scheduled_minutes',
        'weekly_worked_minutes',
        'ueberstunden_minutes',
        'ueberzeit_minutes',
        'night_minutes',
        'sunday_holiday_minutes',
        'compliance_status',
        'anomalies',
        'status',
        'manual_corrections',
    ];

    /**
     * @return array{
     *     report: string,
     *     jurisdiction: string,
     *     from: string,
     *     to: string,
     *     generated_at: string,
     *     columns: list<string>,
     *     rows: list<array<string, scalar|null>>,
     *     weekly_totals: list<array<string, scalar>>,
     *     rectification_log: list<array<string, mixed>>
     * }
     *
     * @throws AttendanceException
     */
    public function handle(ExportSecoReportQuery $query): array
    {
        $from = $query->from->format('Y-m-d');
        $to = $query->to->format('Y-m-d');

        if ($to < $from) {
            throw AttendanceException::because('range_invalid');
        }

        if ($query->from->diffInDays($query->to) > ExportSecoReportQuery::MAXIMUM_RANGE_DAYS) {
            throw AttendanceException::because('range_too_long', ['maximum_days' => ExportSecoReportQuery::MAXIMUM_RANGE_DAYS]);
        }

        $departmentEmployeeIds = $query->departmentId === null
            ? null
            : Employee::query()->where('department_id', $query->departmentId)->pluck('id')->map(static fn ($id): string => (string) $id)->all();

        /** @var Collection<int, DailyAttendanceTimesheet> $sheets */
        $sheets = DailyAttendanceTimesheet::query()
            ->with('employee')
            ->where('jurisdiction', Jurisdiction::Switzerland->value)
            ->where('work_date', '>=', $from)
            ->where('work_date', '<=', $to)
            ->when($query->employeeId !== null, static fn ($builder) => $builder->where('employee_id', $query->employeeId))
            ->when($departmentEmployeeIds !== null, static fn ($builder) => $builder->whereIn('employee_id', $departmentEmployeeIds))
            ->orderBy('work_date')
            ->get();

        $employeeIds = $sheets->pluck('employee_id')->unique()->values()->all();

        $events = $employeeIds === []
            ? collect()
            : AttendanceClockEvent::query()
                ->whereIn('employee_id', $employeeIds)
                ->where('work_date', '>=', $from)
                ->where('work_date', '<=', $to)
                ->orderBy('occurred_at')
                ->orderBy('id')
                ->get()
                ->groupBy(static fn (AttendanceClockEvent $event): string => $event->employee_id.'|'.$event->work_date->format('Y-m-d'));

        $timezone = Jurisdiction::Switzerland->timezone();
        $weeklyBuckets = [];

        foreach ($sheets as $sheet) {
            $weekKey = $sheet->employee_id.'|'.$sheet->work_date->format('o-\WW');
            if (! isset($weeklyBuckets[$weekKey])) {
                $weeklyBuckets[$weekKey] = [
                    'employee_number' => (string) ($sheet->employee->employee_number ?? ''),
                    'employee_name' => (string) ($sheet->employee->full_name ?? ''),
                    'iso_week' => $sheet->work_date->format('o-\WW'),
                    'worked_minutes' => 0,
                    'break_minutes' => 0,
                    'ueberstunden_minutes' => 0,
                    'ueberzeit_minutes' => 0,
                ];
            }

            $weeklyBuckets[$weekKey]['worked_minutes'] += $sheet->actual_worked_minutes;
            $weeklyBuckets[$weekKey]['break_minutes'] += $sheet->break_minutes;
            $weeklyBuckets[$weekKey]['ueberstunden_minutes'] += $sheet->swiss_ueberstunden_minutes;
            $weeklyBuckets[$weekKey]['ueberzeit_minutes'] += $sheet->swiss_ueberzeit_minutes;
        }

        $rows = [];
        foreach ($sheets->sortBy(static fn (DailyAttendanceTimesheet $sheet): string => ($sheet->employee->full_name ?? '').'|'.$sheet->work_date->format('Y-m-d')) as $sheet) {
            $dayEvents = $events->get($sheet->employee_id.'|'.$sheet->work_date->format('Y-m-d'), collect());
            $isoWeek = $sheet->work_date->format('o-\WW');
            $weekKey = $sheet->employee_id.'|'.$isoWeek;
            $requiredBreak = SwissLaborComplianceEvaluator::requiredBreakMinutes($sheet->actual_worked_minutes);
            $breakCompliant = $requiredBreak === 0 || $sheet->break_minutes >= $requiredBreak;

            $rows[] = [
                'employee_number' => (string) ($sheet->employee->employee_number ?? ''),
                'employee_name' => (string) ($sheet->employee->full_name ?? ''),
                'date' => $sheet->work_date->format('Y-m-d'),
                'iso_week' => $isoWeek,
                'seco_regime' => $sheet->seco_regime?->value,
                'work_mode' => $sheet->work_mode?->value,
                'clock_events' => $this->timeline($dayEvents, $timezone),
                'first_clock_in' => $sheet->first_clock_in_at?->setTimezone($timezone)->format('H:i'),
                'last_clock_out' => $sheet->last_clock_out_at?->setTimezone($timezone)->format('H:i'),
                'break_minutes' => $sheet->break_minutes,
                'break_30m_compliant' => $breakCompliant ? 'yes' : 'no',
                'worked_minutes' => $sheet->actual_worked_minutes,
                'scheduled_minutes' => $sheet->scheduled_minutes,
                'weekly_worked_minutes' => (int) ($weeklyBuckets[$weekKey]['worked_minutes'] ?? $sheet->actual_worked_minutes),
                'ueberstunden_minutes' => $sheet->swiss_ueberstunden_minutes,
                'ueberzeit_minutes' => $sheet->swiss_ueberzeit_minutes,
                'night_minutes' => $sheet->night_shift_minutes,
                'sunday_holiday_minutes' => $sheet->sunday_holiday_minutes,
                'compliance_status' => $sheet->compliance_status->value,
                'anomalies' => implode(' ', $sheet->anomalyCodes()),
                'status' => $sheet->status->value,
                'manual_corrections' => $dayEvents->filter(static fn (AttendanceClockEvent $event): bool => $event->is_manual_correction)->count(),
            ];
        }

        $rectificationLogs = TimeEntryAuditLog::query()
            ->with('employee')
            ->whereIn('action', [AuditLogAction::Rectified->value, AuditLogAction::Approved->value, AuditLogAction::Rejected->value])
            ->where('performed_at', '>=', $query->from->startOfDay())
            ->where('performed_at', '<=', $query->to->endOfDay())
            ->when($query->employeeId !== null, static fn ($builder) => $builder->where('employee_id', $query->employeeId))
            ->when($departmentEmployeeIds !== null, static fn ($builder) => $builder->whereIn('employee_id', $departmentEmployeeIds))
            ->orderBy('performed_at')
            ->get()
            ->map(static fn (TimeEntryAuditLog $log): array => [
                'id' => (string) $log->id,
                'time_entry_id' => $log->time_entry_id,
                'employee_id' => $log->employee_id,
                'employee_name' => (string) ($log->employee->full_name ?? ''),
                'action' => $log->action->value,
                'reason' => $log->reason,
                'performed_by_user_id' => $log->performed_by_user_id,
                'performed_at' => $log->performed_at->toIso8601String(),
                'old_values' => $log->old_values,
                'new_values' => $log->new_values,
            ])
            ->all();

        return [
            'report' => 'seco_oll1_audit',
            'jurisdiction' => Jurisdiction::Switzerland->value,
            'from' => $from,
            'to' => $to,
            'generated_at' => CarbonImmutable::now('UTC')->toIso8601String(),
            'columns' => self::COLUMNS,
            'rows' => $rows,
            'weekly_totals' => array_values($weeklyBuckets),
            'rectification_log' => $rectificationLogs,
        ];
    }

    /**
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
