<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\AttendanceTracking\Application\Queries\ExportLulReportQuery;
use Modules\AttendanceTracking\Domain\Contracts\ApprovedAbsencePort;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\HumanResources\Models\Employee;

/**
 * Italy Libro Unico del Lavoro (LUL — D.L. 112/2008 & D.Lgs. 66/2003) monthly attendance matrix exporter.
 * Aggregates ordinary hours, overtime, breaks, night/Sunday-holiday hours, approved leaves/absences,
 * meal vouchers, compliance anomalies, and totals per employee for the target YYYY-MM period.
 */
final class ExportLulReportHandler
{
    private const array COLUMNS = [
        'employee_number',
        'employee_name',
        'month',
        'days_worked',
        'absence_days',
        'ordinary_minutes',
        'overtime_minutes',
        'break_minutes',
        'night_minutes',
        'sunday_holiday_minutes',
        'total_worked_minutes',
        'meal_vouchers',
        'compliance_anomalies',
    ];

    public function __construct(private readonly ApprovedAbsencePort $absences) {}

    /**
     * @return array{
     *     report: string,
     *     jurisdiction: string,
     *     month: string,
     *     from: string,
     *     to: string,
     *     generated_at: string,
     *     columns: list<string>,
     *     rows: list<array<string, scalar|null>>,
     *     matrix: list<array<string, mixed>>,
     *     totals: array<string, int>
     * }
     */
    public function handle(ExportLulReportQuery $query): array
    {
        $fromDate = CarbonImmutable::create($query->year, $query->month, 1, 0, 0, 0, 'UTC')->startOfDay();
        $toDate = $fromDate->endOfMonth()->startOfDay();
        $from = $fromDate->format('Y-m-d');
        $to = $toDate->format('Y-m-d');
        $monthLabel = $fromDate->format('Y-m');

        $departmentEmployeeIds = $query->departmentId === null
            ? null
            : Employee::query()->where('department_id', $query->departmentId)->pluck('id')->map(static fn ($id): string => (string) $id)->all();

        /** @var Collection<int, DailyAttendanceTimesheet> $sheets */
        $sheets = DailyAttendanceTimesheet::query()
            ->with('employee')
            ->where('jurisdiction', Jurisdiction::Italy->value)
            ->where('work_date', '>=', $from)
            ->where('work_date', '<=', $to)
            ->when($query->employeeId !== null, static fn ($builder) => $builder->where('employee_id', $query->employeeId))
            ->when($departmentEmployeeIds !== null, static fn ($builder) => $builder->whereIn('employee_id', $departmentEmployeeIds))
            ->orderBy('work_date')
            ->get();

        $grouped = $sheets->groupBy('employee_id');
        $rows = [];
        $matrix = [];
        $grandTotals = [
            'employees' => 0,
            'days_worked' => 0,
            'absence_days' => 0,
            'ordinary_minutes' => 0,
            'overtime_minutes' => 0,
            'break_minutes' => 0,
            'night_minutes' => 0,
            'sunday_holiday_minutes' => 0,
            'total_worked_minutes' => 0,
            'meal_vouchers' => 0,
        ];

        $sortedGroups = $grouped->sortBy(
            static fn (Collection $empSheets): string => (string) ($empSheets->first()?->employee->full_name ?? ''),
        );

        foreach ($sortedGroups as $employeeId => $empSheets) {
            /** @var DailyAttendanceTimesheet $first */
            $first = $empSheets->first();
            $absentDates = $this->absences->absentDates((string) $employeeId, $fromDate, $toDate);
            $byDate = $empSheets->keyBy(static fn (DailyAttendanceTimesheet $sheet): string => $sheet->work_date->format('Y-m-d'));

            $daysWorked = 0;
            $ordinary = 0;
            $overtime = 0;
            $breaks = 0;
            $night = 0;
            $sundayHoliday = 0;
            $totalWorked = 0;
            $mealVouchers = 0;
            $anomalies = [];
            $dailyCells = [];

            for ($day = $fromDate; $day->lessThanOrEqualTo($toDate); $day = $day->addDay()) {
                $dateKey = $day->format('Y-m-d');
                /** @var DailyAttendanceTimesheet|null $sheet */
                $sheet = $byDate->get($dateKey);
                $isAbsent = isset($absentDates[$dateKey]);

                if ($sheet instanceof DailyAttendanceTimesheet) {
                    $dayOvertime = $sheet->overtimeMinutes();
                    $dayOrdinary = max(0, $sheet->actual_worked_minutes - $dayOvertime);

                    if ($sheet->actual_worked_minutes > 0) {
                        $daysWorked++;
                    }

                    $ordinary += $dayOrdinary;
                    $overtime += $dayOvertime;
                    $breaks += $sheet->break_minutes;
                    $night += $sheet->night_shift_minutes;
                    $sundayHoliday += $sheet->sunday_holiday_minutes;
                    $totalWorked += $sheet->actual_worked_minutes;
                    if ($sheet->meal_voucher_eligible) {
                        $mealVouchers++;
                    }

                    foreach ($sheet->anomalyCodes() as $code) {
                        $anomalies[$code] = true;
                    }

                    $dailyCells[] = [
                        'date' => $dateKey,
                        'status' => $isAbsent ? 'absence' : ($sheet->actual_worked_minutes > 0 ? 'worked' : 'off'),
                        'ordinary_minutes' => $dayOrdinary,
                        'overtime_minutes' => $dayOvertime,
                        'break_minutes' => $sheet->break_minutes,
                        'worked_minutes' => $sheet->actual_worked_minutes,
                        'meal_voucher' => $sheet->meal_voucher_eligible,
                        'anomalies' => $sheet->anomalyCodes(),
                    ];
                } else {
                    $dailyCells[] = [
                        'date' => $dateKey,
                        'status' => $isAbsent ? 'absence' : ($day->dayOfWeekIso >= 6 ? 'weekend' : 'off'),
                        'ordinary_minutes' => 0,
                        'overtime_minutes' => 0,
                        'break_minutes' => 0,
                        'worked_minutes' => 0,
                        'meal_voucher' => false,
                        'anomalies' => [],
                    ];
                }
            }

            $absenceCount = count($absentDates);
            $anomalyList = array_keys($anomalies);
            sort($anomalyList);

            $row = [
                'employee_number' => (string) ($first->employee->employee_number ?? ''),
                'employee_name' => (string) ($first->employee->full_name ?? ''),
                'month' => $monthLabel,
                'days_worked' => $daysWorked,
                'absence_days' => $absenceCount,
                'ordinary_minutes' => $ordinary,
                'overtime_minutes' => $overtime,
                'break_minutes' => $breaks,
                'night_minutes' => $night,
                'sunday_holiday_minutes' => $sundayHoliday,
                'total_worked_minutes' => $totalWorked,
                'meal_vouchers' => $mealVouchers,
                'compliance_anomalies' => implode(' ', $anomalyList),
            ];

            $rows[] = $row;
            $matrix[] = [
                'employee_id' => (string) $employeeId,
                'employee_number' => $row['employee_number'],
                'employee_name' => $row['employee_name'],
                'summary' => $row,
                'days' => $dailyCells,
            ];

            $grandTotals['employees']++;
            $grandTotals['days_worked'] += $daysWorked;
            $grandTotals['absence_days'] += $absenceCount;
            $grandTotals['ordinary_minutes'] += $ordinary;
            $grandTotals['overtime_minutes'] += $overtime;
            $grandTotals['break_minutes'] += $breaks;
            $grandTotals['night_minutes'] += $night;
            $grandTotals['sunday_holiday_minutes'] += $sundayHoliday;
            $grandTotals['total_worked_minutes'] += $totalWorked;
            $grandTotals['meal_vouchers'] += $mealVouchers;
        }

        return [
            'report' => 'lul_monthly_matrix',
            'jurisdiction' => Jurisdiction::Italy->value,
            'month' => $monthLabel,
            'from' => $from,
            'to' => $to,
            'generated_at' => CarbonImmutable::now('UTC')->toIso8601String(),
            'columns' => self::COLUMNS,
            'rows' => $rows,
            'matrix' => $matrix,
            'totals' => $grandTotals,
        ];
    }
}
