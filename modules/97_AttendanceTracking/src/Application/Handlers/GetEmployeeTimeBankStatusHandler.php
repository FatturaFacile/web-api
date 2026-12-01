<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Application\Queries\GetEmployeeTimeBankStatusQuery;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\AttendanceSummaryService;
use Modules\AttendanceTracking\Application\Services\TimeBankService;
use Modules\AttendanceTracking\Models\EmployeeTimeBankTransaction;

/**
 * The time bank of an employee: both balances, the latest postings (newest first) and the telework quota.
 */
final class GetEmployeeTimeBankStatusHandler
{
    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly TimeBankService $bank,
        private readonly AttendanceSummaryService $summary,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetEmployeeTimeBankStatusQuery $query): array
    {
        $employee = $this->directory->employee($query->employeeId);
        $profile = $this->directory->profile($query->employeeId);
        $ledger = $this->bank->ledger($query->employeeId);
        $local = CarbonImmutable::now()->setTimezone($profile->jurisdiction->timezone());

        return [
            'employee' => $employee,
            'ledger' => $ledger,
            'transactions' => EmployeeTimeBankTransaction::query()->where('employee_id', $query->employeeId)->orderByDesc('effective_date')->orderByDesc('id')->limit(max(1, min(500, $query->transactionLimit)))->get(),
            'meal_vouchers_month' => $this->summary->mealVouchersInMonth($query->employeeId, (int) $local->year, (int) $local->month),
            'telework' => $this->summary->telework($profile, $ledger),
        ];
    }
}
