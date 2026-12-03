<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Application\Queries\GetEmployeeMonthlyTimesheetQuery;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\TimeBankService;
use Modules\AttendanceTracking\Domain\Contracts\ApprovedAbsencePort;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Services\HolidayCalendar;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

/**
 * The monthly timesheet grid: a row for every day of the month, with the punches, the computed timesheet when there is one, the pending
 * correction requests and, for a day without a timesheet, the scheduled time the employee owes.
 */
final class GetEmployeeMonthlyTimesheetHandler
{
    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly HolidayCalendar $holidays,
        private readonly ApprovedAbsencePort $absences,
        private readonly TimeBankService $bank,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetEmployeeMonthlyTimesheetQuery $query): array
    {
        $employee = $this->directory->employee($query->employeeId);
        $profile = $this->directory->profile($query->employeeId);
        $jurisdiction = $profile->jurisdiction;
        $from = CarbonImmutable::parse(sprintf('%04d-%02d-01', $query->year, $query->month), 'UTC')->startOfDay();
        $to = $from->endOfMonth()->startOfDay();
        $range = [$from->format('Y-m-d'), $to->format('Y-m-d')];

        $sheets = DailyAttendanceTimesheet::query()->where('employee_id', $query->employeeId)->where('work_date', '>=', $range[0])->where('work_date', '<=', $range[1])->get()
            ->keyBy(static fn (DailyAttendanceTimesheet $sheet): string => $sheet->work_date->format('Y-m-d'));
        $events = AttendanceClockEvent::query()->where('employee_id', $query->employeeId)->where('work_date', '>=', $range[0])->where('work_date', '<=', $range[1])
            ->orderBy('occurred_at')->orderBy('id')->get()->groupBy(static fn (AttendanceClockEvent $event): string => $event->work_date->format('Y-m-d'));
        $pending = AttendanceCorrectionRequest::query()->where('employee_id', $query->employeeId)->where('work_date', '>=', $range[0])->where('work_date', '<=', $range[1])
            ->where('status', CorrectionStatus::Pending->value)->get()->groupBy(static fn (AttendanceCorrectionRequest $request): string => $request->work_date->format('Y-m-d'));
        $absent = $this->absences->absentDates($query->employeeId, $from, $to);
        $weekMinutes = (int) round($profile->weekly_contractual_minutes / 5);

        $days = [];

        for ($day = $from; $day <= $to; $day = $day->addDay()) {
            $key = $day->format('Y-m-d');
            $holiday = $this->holidays->isHoliday($jurisdiction, $day);
            $working = $day->dayOfWeekIso <= 5 && ! $holiday && ! isset($absent[$key]);

            $days[] = [
                'date' => $key,
                'weekday' => $day->dayOfWeekIso,
                'is_holiday' => $holiday,
                'is_weekend' => $day->dayOfWeekIso >= 6,
                'is_absent' => isset($absent[$key]),
                'scheduled_minutes' => $sheets->has($key) ? $sheets->get($key)->scheduled_minutes : ($working ? $weekMinutes : 0),
                'timesheet' => $sheets->get($key),
                'events' => $events->get($key, collect()),
                'pending_corrections' => $pending->get($key, collect()),
            ];
        }

        return [
            'employee' => $employee,
            'profile' => $profile,
            'year' => $query->year,
            'month' => $query->month,
            'days' => $days,
            'totals' => [
                'scheduled_minutes' => (int) $sheets->sum('scheduled_minutes'),
                'worked_minutes' => (int) $sheets->sum('actual_worked_minutes'),
                'break_minutes' => (int) $sheets->sum('break_minutes'),
                'delta_flextime_minutes' => (int) $sheets->sum('delta_flextime_minutes'),
                'ueberstunden_minutes' => (int) $sheets->sum('swiss_ueberstunden_minutes'),
                'ueberzeit_minutes' => (int) $sheets->sum('swiss_ueberzeit_minutes'),
                'italian_overtime_minutes' => (int) $sheets->sum('italian_overtime_minutes'),
                'night_minutes' => (int) $sheets->sum('night_shift_minutes'),
                'sunday_holiday_minutes' => (int) $sheets->sum('sunday_holiday_minutes'),
                'meal_vouchers' => $sheets->where('meal_voucher_eligible', true)->count(),
                'anomaly_days' => $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->compliance_status->value !== 'compliant')->count(),
            ],
            'time_bank' => $this->bank->ledger($query->employeeId),
            'closure' => AttendanceMonthlyClosure::query()->where('employee_id', $query->employeeId)->where('year', $query->year)->where('month', $query->month)->first(),
        ];
    }
}
