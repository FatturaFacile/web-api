<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Application\Queries\GetAttendanceAnomaliesAndApprovalsQuery;
use Modules\AttendanceTracking\Domain\Enums\ComplianceStatus;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

/**
 * The queue of the personnel office. Pending corrections come with the original punches of the day for the side-by-side comparison; the
 * anomalies are the days that wait for a decision or carry a labour law finding; the overtime queue totals the month of every employee and says
 * whether it can be closed.
 */
final class GetAttendanceAnomaliesAndApprovalsHandler
{
    /**
     * @return array<string, mixed>
     */
    public function handle(GetAttendanceAnomaliesAndApprovalsQuery $query): array
    {
        $from = CarbonImmutable::parse(sprintf('%04d-%02d-01', $query->year, $query->month), 'UTC')->startOfDay();
        $range = [$from->format('Y-m-d'), $from->endOfMonth()->format('Y-m-d')];
        $jurisdiction = $query->jurisdiction === null ? null : Jurisdiction::tryFrom($query->jurisdiction);

        $corrections = AttendanceCorrectionRequest::query()->with('employee')->where('status', CorrectionStatus::Pending->value)
            ->where('work_date', '>=', $range[0])->where('work_date', '<=', $range[1])
            ->when($query->employeeId !== null, static fn ($builder) => $builder->where('employee_id', $query->employeeId))
            ->orderBy('work_date')->orderBy('created_at')->get();

        $originalEvents = AttendanceClockEvent::query()->whereIn('employee_id', $corrections->pluck('employee_id')->unique()->all())
            ->where('work_date', '>=', $range[0])->where('work_date', '<=', $range[1])->orderBy('occurred_at')->orderBy('id')->get()
            ->groupBy(static fn (AttendanceClockEvent $event): string => $event->employee_id.'|'.$event->work_date->format('Y-m-d'));

        $sheets = DailyAttendanceTimesheet::query()->with('employee')->where('work_date', '>=', $range[0])->where('work_date', '<=', $range[1])
            ->when($query->employeeId !== null, static fn ($builder) => $builder->where('employee_id', $query->employeeId))
            ->when($jurisdiction !== null, static fn ($builder) => $builder->where('jurisdiction', $jurisdiction->value))
            ->orderBy('work_date')->get();

        $anomalies = $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->status === TimesheetStatus::AnomalyPending
            || ($sheet->compliance_status !== ComplianceStatus::Compliant && $sheet->status !== TimesheetStatus::ClosedForPayroll))->values();

        $closures = AttendanceMonthlyClosure::query()->where('year', $query->year)->where('month', $query->month)->get()->keyBy('employee_id');
        $pendingByEmployee = $corrections->groupBy('employee_id');

        $overtime = $sheets->groupBy('employee_id')->map(function ($employeeSheets, $employeeId) use ($closures, $pendingByEmployee): array {
            /** @var DailyAttendanceTimesheet $first */
            $first = $employeeSheets->first();
            $awaiting = $employeeSheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->status === TimesheetStatus::AnomalyPending)->count();
            $pending = $pendingByEmployee->get($employeeId, collect())->count();
            $closure = $closures->get($employeeId);

            return [
                'employee' => $first->employee,
                'jurisdiction' => $first->jurisdiction->value,
                'worked_minutes' => (int) $employeeSheets->sum('actual_worked_minutes'),
                'scheduled_minutes' => (int) $employeeSheets->sum('scheduled_minutes'),
                'delta_flextime_minutes' => (int) $employeeSheets->sum('delta_flextime_minutes'),
                'ueberstunden_minutes' => (int) $employeeSheets->sum('swiss_ueberstunden_minutes'),
                'ueberzeit_minutes' => (int) $employeeSheets->sum('swiss_ueberzeit_minutes'),
                'italian_overtime_minutes' => (int) $employeeSheets->sum('italian_overtime_minutes'),
                'overtime_minutes' => (int) $employeeSheets->sum(static fn (DailyAttendanceTimesheet $sheet): int => $sheet->overtimeMinutes()),
                'approved_overtime_minutes' => (int) $employeeSheets->sum('approved_overtime_minutes'),
                'anomaly_days' => $awaiting,
                'pending_corrections' => $pending,
                'closed' => $closure !== null,
                'closure_id' => $closure?->id,
                'can_close' => $closure === null && $awaiting === 0 && $pending === 0,
            ];
        })->values();

        return [
            'year' => $query->year,
            'month' => $query->month,
            'corrections' => $corrections,
            'original_events' => $originalEvents,
            'anomalies' => $anomalies,
            'overtime' => $overtime,
        ];
    }
}
