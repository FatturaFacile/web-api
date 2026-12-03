<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Services\FrontierTeleworkMonitor;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Modules\AttendanceTracking\Models\EmployeeTimeBankLedger;

/**
 * The figures the widgets and the time bank page show next to the balances: the meal vouchers earned in a month and the telework quota of the
 * year of a cross-border commuter.
 */
final class AttendanceSummaryService
{
    public function __construct(private readonly TimeBankService $bank) {}

    public function mealVouchersInMonth(string $employeeId, int $year, int $month): int
    {
        $from = sprintf('%04d-%02d-01', $year, $month);
        $to = CarbonImmutable::parse($from)->endOfMonth()->format('Y-m-d');

        return DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', '>=', $from)->where('work_date', '<=', $to)->where('meal_voucher_eligible', true)->count();
    }

    /**
     * @return array{applicable: bool, telework_days: int, working_days: int, percentage: float, maximum_percentage: float, warning_percentage: float, year: int}
     */
    public function telework(EmployeeAttendanceProfile $profile, ?EmployeeTimeBankLedger $ledger = null): array
    {
        $year = (int) CarbonImmutable::now()->setTimezone($profile->jurisdiction === Jurisdiction::Switzerland ? 'Europe/Zurich' : 'Europe/Rome')->year;
        $ledger ??= $this->bank->refreshTeleworkCounters((string) $profile->employee_id, $year);
        $maximum = (float) $profile->telework_max_percentage;

        return [
            'applicable' => $profile->is_cross_border_commuter,
            'telework_days' => $ledger->telework_days_ytd,
            'working_days' => $ledger->total_working_days_ytd,
            'percentage' => (float) $ledger->telework_percentage_ytd,
            'maximum_percentage' => $maximum,
            'warning_percentage' => round($maximum * FrontierTeleworkMonitor::WARNING_SHARE_OF_QUOTA, 2),
            'year' => $year,
        ];
    }
}
