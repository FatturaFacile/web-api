<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Domain\Enums\TimeBankBucket;
use Modules\AttendanceTracking\Domain\Enums\TimeBankTransactionType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeTimeBankLedger;
use Modules\AttendanceTracking\Models\EmployeeTimeBankTransaction;

/**
 * The time bank: the flexitime balance and the statutory overtime balance of an employee as the sum of immutable postings. A day is posted once
 * and, when its punches or corrections change, adjusted by the difference with what is already posted, so the balance always equals the
 * timesheets without ever rewriting the history.
 */
final class TimeBankService
{
    public function ledger(string $employeeId): EmployeeTimeBankLedger
    {
        $ledger = EmployeeTimeBankLedger::query()->where('employee_id', $employeeId)->first();

        if ($ledger instanceof EmployeeTimeBankLedger) {
            return $ledger;
        }

        return EmployeeTimeBankLedger::query()->create(['employee_id' => $employeeId, 'ytd_year' => (int) CarbonImmutable::now()->year]);
    }

    /**
     * Post the flexitime delta and the statutory overtime of a timesheet.
     */
    public function syncTimesheet(DailyAttendanceTimesheet $sheet): void
    {
        DB::transaction(function () use ($sheet): void {
            $ledger = $this->ledger($sheet->employee_id);

            $this->postDifference($ledger, $sheet, TimeBankBucket::Gleitzeit, $sheet->delta_flextime_minutes);
            $this->postDifference($ledger, $sheet, TimeBankBucket::UeberzeitArg, $sheet->swiss_ueberzeit_minutes);
        });
    }

    /**
     * Take paid-out overtime out of the bank at the monthly close.
     */
    public function payout(string $employeeId, TimeBankBucket $bucket, int $minutes, string $closureId, CarbonImmutable $effectiveDate, ?string $userId): void
    {
        if ($minutes <= 0) {
            return;
        }

        DB::transaction(function () use ($employeeId, $bucket, $minutes, $closureId, $effectiveDate, $userId): void {
            $ledger = $this->ledger($employeeId);
            $this->append($ledger, null, $closureId, $bucket, TimeBankTransactionType::PayrollPayout, -$minutes, $effectiveDate, 'overtime_payroll_payout', $userId, 'monthly_closure', $closureId, null);
        });
    }

    /**
     * Records an explicit manual adjustment (accrual, usage, payout, manual_adjustment, monthly_close)
     * against the employee's hours bank ledger with mandatory audit reason.
     *
     * @throws AttendanceException
     */
    public function manualAdjust(
        string $employeeId,
        TimeBankBucket $bucket,
        TimeBankTransactionType $type,
        int $minutesDelta,
        CarbonImmutable $effectiveDate,
        string $reason,
        ?string $notes,
        ?string $userId,
        ?string $referenceType = null,
        ?string $referenceId = null,
    ): EmployeeTimeBankTransaction {
        if ($minutesDelta === 0) {
            throw AttendanceException::because('adjustment_minutes_zero');
        }

        if (trim($reason) === '') {
            throw AttendanceException::because('adjustment_reason_required');
        }

        return DB::transaction(function () use ($employeeId, $bucket, $type, $minutesDelta, $effectiveDate, $reason, $notes, $userId, $referenceType, $referenceId): EmployeeTimeBankTransaction {
            $ledger = $this->ledger($employeeId);

            return $this->append(
                $ledger,
                null,
                null,
                $bucket,
                $type,
                $minutesDelta,
                $effectiveDate,
                trim($reason),
                $userId,
                $referenceType,
                $referenceId,
                $notes,
            );
        });
    }

    /**
     * Paginated immutable hours bank ledger query for an employee.
     *
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EmployeeTimeBankTransaction>
     */
    public function paginateTransactions(string $employeeId, array $filters, int $perPage): LengthAwarePaginator
    {
        return EmployeeTimeBankTransaction::query()
            ->where('employee_id', $employeeId)
            ->when(! empty($filters['bucket']), static fn ($query) => $query->where('bucket', (string) $filters['bucket']))
            ->when(! empty($filters['type']), static fn ($query) => $query->where('type', (string) $filters['type']))
            ->when(! empty($filters['from']), static fn ($query) => $query->where('effective_date', '>=', (string) $filters['from']))
            ->when(! empty($filters['to']), static fn ($query) => $query->where('effective_date', '<=', (string) $filters['to']))
            ->orderByDesc('effective_date')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * Recompute the telework counters of the year from the timesheets: the remote days against the days with worked time.
     */
    public function refreshTeleworkCounters(string $employeeId, int $year): EmployeeTimeBankLedger
    {
        $ledger = $this->ledger($employeeId);
        $sheets = DailyAttendanceTimesheet::query()
            ->where('employee_id', $employeeId)
            ->where('work_date', '>=', sprintf('%04d-01-01', $year))
            ->where('work_date', '<=', sprintf('%04d-12-31', $year))
            ->where('actual_worked_minutes', '>', 0)
            ->get(['work_mode']);

        $working = $sheets->count();
        $telework = $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->work_mode === WorkMode::RemoteSmartWorking)->count();

        $ledger->forceFill([
            'ytd_year' => $year,
            'telework_days_ytd' => $telework,
            'total_working_days_ytd' => $working,
            'telework_percentage_ytd' => $working === 0 ? '0.00' : number_format($telework * 100 / $working, 2, '.', ''),
        ])->save();

        return $ledger;
    }

    private function postDifference(EmployeeTimeBankLedger $ledger, DailyAttendanceTimesheet $sheet, TimeBankBucket $bucket, int $target): void
    {
        $posted = EmployeeTimeBankTransaction::query()
            ->where('daily_attendance_timesheet_id', $sheet->id)
            ->where('bucket', $bucket->value)
            ->whereIn('type', [TimeBankTransactionType::DailyDelta->value, TimeBankTransactionType::Adjustment->value]);

        $alreadyPosted = (int) (clone $posted)->sum('minutes');
        $difference = $target - $alreadyPosted;

        if ($difference === 0) {
            return;
        }

        $type = (clone $posted)->exists() ? TimeBankTransactionType::Adjustment : TimeBankTransactionType::DailyDelta;
        $this->append($ledger, $sheet->id, null, $bucket, $type, $difference, CarbonImmutable::parse($sheet->work_date->format('Y-m-d')), null, null);
    }

    private function append(
        EmployeeTimeBankLedger $ledger,
        ?string $timesheetId,
        ?string $closureId,
        TimeBankBucket $bucket,
        TimeBankTransactionType $type,
        int $minutes,
        CarbonImmutable $effectiveDate,
        ?string $reason,
        ?string $userId,
        ?string $referenceType = null,
        ?string $referenceId = null,
        ?string $notes = null,
    ): EmployeeTimeBankTransaction {
        $column = $bucket === TimeBankBucket::Gleitzeit ? 'gleitzeit_balance_minutes' : 'ueberzeit_arg_balance_minutes';
        $balance = (int) $ledger->{$column} + $minutes;

        $transaction = EmployeeTimeBankTransaction::query()->create([
            'ledger_id' => $ledger->id,
            'employee_id' => $ledger->employee_id,
            'daily_attendance_timesheet_id' => $timesheetId,
            'monthly_closure_id' => $closureId,
            'bucket' => $bucket,
            'type' => $type,
            'minutes' => $minutes,
            'balance_after_minutes' => $balance,
            'effective_date' => $effectiveDate->format('Y-m-d'),
            'reason_code' => $reason,
            'reference_type' => $referenceType,
            'reference_id' => $referenceId,
            'notes' => $notes,
            'created_by_user_id' => $userId,
        ]);

        $ledger->forceFill([$column => $balance])->save();

        return $transaction;
    }
}
