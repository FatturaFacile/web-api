<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Events\Dispatcher;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\AttendanceTracking\Application\Commands\ApproveOvertimeAndCloseMonthlyAttendanceCommand;
use Modules\AttendanceTracking\Application\Commands\EvaluateDailyLaborLawComplianceCommand;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\TimeBankService;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\OvertimeCompensationMode;
use Modules\AttendanceTracking\Domain\Enums\TimeBankBucket;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Events\AttendanceMonthClosedEvent;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Modules\HumanResources\Models\Employee;

/**
 * The monthly close. For every employee it builds the timesheet of each day of the month (a working day without punches counts as a missing
 * day), refuses to close while a day waits for the personnel office or a correction is pending, splits the approved overtime between the time
 * bank (it stays as time off) and the payroll (it leaves the bank and is paid), locks the daily timesheets for payroll and stores the
 * payroll-ready payload, which is also published as an event for the payroll modules (Mod 076 / 077). An employee that cannot be closed is
 * reported with the reason and never stops the others.
 *
 * The rebuild of the days and the checks run before the closing transaction and are kept when the month cannot be closed: the anomalies they
 * find (a forgotten clock out) then show in the queue of the personnel office.
 */
final class ApproveOvertimeAndCloseMonthlyAttendanceHandler
{
    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly EvaluateDailyLaborLawComplianceHandler $evaluation,
        private readonly TimeBankService $bank,
        private readonly Dispatcher $events,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * @return array{closed: list<array<string, mixed>>, blocked: list<array<string, mixed>>}
     */
    public function handle(ApproveOvertimeAndCloseMonthlyAttendanceCommand $command): array
    {
        $closed = [];
        $blocked = [];

        foreach ($this->employeeIds($command) as $employeeId) {
            try {
                $closed[] = $this->commit($this->prepare($employeeId, $command), $command);
            } catch (AttendanceException $exception) {
                $blocked[] = ['employee_id' => $employeeId, 'code' => $exception->errorCode(), 'context' => $exception->context()];
            }
        }

        return ['closed' => $closed, 'blocked' => $blocked];
    }

    /**
     * @return list<string>
     */
    private function employeeIds(ApproveOvertimeAndCloseMonthlyAttendanceCommand $command): array
    {
        if ($command->employeeIds !== null) {
            return array_values(array_unique($command->employeeIds));
        }

        $from = sprintf('%04d-%02d-01', $command->year, $command->month);
        $to = CarbonImmutable::parse($from)->endOfMonth()->format('Y-m-d');

        return DailyAttendanceTimesheet::query()->where('work_date', '>=', $from)->where('work_date', '<=', $to)->where('status', '!=', TimesheetStatus::ClosedForPayroll->value)
            ->distinct()->pluck('employee_id')
            ->merge(EmployeeAttendanceProfile::query()->pluck('employee_id'))
            ->map(static fn ($id): string => (string) $id)->unique()->values()->all();
    }

    /**
     * Rebuilds every day of the month and checks that the month can be closed.
     *
     * @return array{employee: Employee, profile: EmployeeAttendanceProfile, from: CarbonImmutable, to: CarbonImmutable, sheets: Collection<int, DailyAttendanceTimesheet>, mode: OvertimeCompensationMode, approved: int}
     *
     * @throws AttendanceException
     */
    private function prepare(string $employeeId, ApproveOvertimeAndCloseMonthlyAttendanceCommand $command): array
    {
        $profile = $this->directory->profile($employeeId);
        $employee = $this->directory->employee($employeeId);
        $from = CarbonImmutable::parse(sprintf('%04d-%02d-01', $command->year, $command->month), 'UTC')->startOfDay();
        $to = $from->endOfMonth()->startOfDay();

        if (AttendanceMonthlyClosure::query()->where('employee_id', $employeeId)->where('year', $command->year)->where('month', $command->month)->exists()) {
            throw AttendanceException::because('month_already_closed', ['year' => $command->year, 'month' => $command->month], 409);
        }

        if ($to->format('Y-m-d') >= CarbonImmutable::now()->setTimezone($profile->jurisdiction->timezone())->format('Y-m-d')) {
            throw AttendanceException::because('month_not_finished', ['year' => $command->year, 'month' => $command->month]);
        }

        for ($day = $from; $day <= $to; $day = $day->addDay()) {
            $this->evaluation->handle(new EvaluateDailyLaborLawComplianceCommand($employeeId, $day, false));
        }

        $pending = AttendanceCorrectionRequest::query()->where('employee_id', $employeeId)->where('status', CorrectionStatus::Pending->value)
            ->where('work_date', '>=', $from->format('Y-m-d'))->where('work_date', '<=', $to->format('Y-m-d'))->count();

        if ($pending > 0) {
            throw AttendanceException::because('month_has_pending_corrections', ['count' => $pending]);
        }

        /** @var Collection<int, DailyAttendanceTimesheet> $sheets */
        $sheets = DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', '>=', $from->format('Y-m-d'))
            ->where('work_date', '<=', $to->format('Y-m-d'))->orderBy('work_date')->get();

        if ($sheets->isEmpty()) {
            throw AttendanceException::because('nothing_to_close', ['year' => $command->year, 'month' => $command->month]);
        }

        $awaiting = $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->status === TimesheetStatus::AnomalyPending);

        if ($awaiting->isNotEmpty()) {
            throw AttendanceException::because('month_has_anomalies', ['count' => $awaiting->count(), 'dates' => $awaiting->map(static fn (DailyAttendanceTimesheet $sheet): string => $sheet->work_date->format('Y-m-d'))->values()->all()]);
        }

        $allocation = $command->allocations[$employeeId] ?? ['mode' => $command->defaultMode, 'approved_minutes' => null];
        $overtimeTotal = (int) $sheets->sum(static fn (DailyAttendanceTimesheet $sheet): int => $sheet->overtimeMinutes());
        $approved = $allocation['approved_minutes'] ?? $overtimeTotal;

        if ($approved < 0 || $approved > $overtimeTotal) {
            throw AttendanceException::because('approved_exceeds_overtime', ['approved' => $approved, 'overtime' => $overtimeTotal]);
        }

        return ['employee' => $employee, 'profile' => $profile, 'from' => $from, 'to' => $to, 'sheets' => $sheets, 'mode' => $allocation['mode'], 'approved' => $approved];
    }

    /**
     * Allocates the approved overtime, locks the days, posts the payout to the time bank and stores and publishes the payroll payload.
     *
     * @param  array{employee: Employee, profile: EmployeeAttendanceProfile, from: CarbonImmutable, to: CarbonImmutable, sheets: Collection<int, DailyAttendanceTimesheet>, mode: OvertimeCompensationMode, approved: int}  $plan
     * @return array<string, mixed>
     */
    private function commit(array $plan, ApproveOvertimeAndCloseMonthlyAttendanceCommand $command): array
    {
        ['employee' => $employee, 'profile' => $profile, 'from' => $from, 'to' => $to, 'sheets' => $sheets, 'mode' => $mode, 'approved' => $approved] = $plan;
        $employeeId = (string) $employee->id;
        $jurisdiction = $profile->jurisdiction;

        return DB::transaction(function () use ($employeeId, $command, $employee, $profile, $jurisdiction, $from, $to, $sheets, $mode, $approved): array {
            $remaining = $approved;
            $now = CarbonImmutable::now();

            foreach ($sheets as $sheet) {
                $share = min($remaining, $sheet->overtimeMinutes());
                $remaining -= $share;
                $sheet->forceFill([
                    'approved_overtime_minutes' => $share,
                    'overtime_compensation_mode' => $share > 0 ? $mode : null,
                    'status' => TimesheetStatus::ClosedForPayroll,
                    'closed_at' => $now,
                    'closed_by_user_id' => $command->closedByUserId,
                ])->save();
            }

            $statutory = (int) $sheets->sum('swiss_ueberzeit_minutes');
            $payoutStatutory = $mode === OvertimeCompensationMode::PayrollPayout ? min($approved, $statutory) : 0;
            $payoutTotal = $mode === OvertimeCompensationMode::PayrollPayout ? $approved : 0;
            $closureId = (string) Str::uuid7();

            $this->bank->payout($employeeId, TimeBankBucket::Gleitzeit, $payoutTotal, $closureId, $to, $command->closedByUserId);
            $this->bank->payout($employeeId, TimeBankBucket::UeberzeitArg, $payoutStatutory, $closureId, $to, $command->closedByUserId);
            $ledger = $this->bank->ledger($employeeId);

            $payoutContractual = $jurisdiction === Jurisdiction::Switzerland ? $payoutTotal - $payoutStatutory : 0;
            $payoutItalian = $jurisdiction === Jurisdiction::Italy ? $payoutTotal : 0;

            $totals = [
                'working_days' => $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->actual_worked_minutes > 0)->count(),
                'remote_days' => $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->actual_worked_minutes > 0 && $sheet->work_mode === WorkMode::RemoteSmartWorking)->count(),
                'scheduled_minutes' => (int) $sheets->sum('scheduled_minutes'),
                'worked_minutes' => (int) $sheets->sum('actual_worked_minutes'),
                'break_minutes' => (int) $sheets->sum('break_minutes'),
                'deducted_break_minutes' => (int) $sheets->sum('mandatory_unpaid_break_deducted_minutes'),
                'delta_flextime_minutes' => (int) $sheets->sum('delta_flextime_minutes'),
                'ueberstunden_minutes' => (int) $sheets->sum('swiss_ueberstunden_minutes'),
                'ueberzeit_minutes' => $statutory,
                'italian_overtime_minutes' => (int) $sheets->sum('italian_overtime_minutes'),
                'approved_overtime_minutes' => $approved,
                'night_minutes' => (int) $sheets->sum('night_shift_minutes'),
                'sunday_holiday_minutes' => (int) $sheets->sum('sunday_holiday_minutes'),
                'meal_vouchers' => $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->meal_voucher_eligible)->count(),
            ];

            $payload = [
                'employee' => ['id' => $employeeId, 'employee_number' => (string) $employee->employee_number, 'full_name' => (string) $employee->full_name],
                'period' => ['year' => $command->year, 'month' => $command->month, 'from' => $from->format('Y-m-d'), 'to' => $to->format('Y-m-d')],
                'jurisdiction' => $jurisdiction->value,
                'seco_regime' => $profile->effectiveRegime()?->value,
                'totals' => $totals,
                'overtime' => [
                    'compensation_mode' => $mode->value,
                    'approved_minutes' => $approved,
                    'payout' => ['ueberzeit_minutes' => $payoutStatutory, 'ueberstunden_minutes' => $payoutContractual, 'italian_overtime_minutes' => $payoutItalian],
                    'time_bank_credit_minutes' => $mode === OvertimeCompensationMode::TimeBankGleitzeit ? $approved : 0,
                ],
                'time_bank' => ['gleitzeit_balance_minutes' => $ledger->gleitzeit_balance_minutes, 'ueberzeit_arg_balance_minutes' => $ledger->ueberzeit_arg_balance_minutes],
                'generated_at' => $now->toIso8601String(),
            ];

            AttendanceMonthlyClosure::query()->create([
                'id' => $closureId,
                'employee_id' => $employeeId,
                'year' => $command->year,
                'month' => $command->month,
                'jurisdiction' => $jurisdiction,
                'totals' => $totals,
                'payroll_payload' => $payload,
                'closed_by_user_id' => $command->closedByUserId,
                'closed_at' => $now,
            ]);

            $this->events->dispatch(new AttendanceMonthClosedEvent((string) $this->tenants->getTenantId(), $employeeId, $command->year, $command->month, $closureId, $payload));

            return ['employee_id' => $employeeId, 'closure_id' => $closureId, 'approved_overtime_minutes' => $approved, 'compensation_mode' => $mode->value, 'payout_minutes' => $payoutTotal, 'days' => $sheets->count()];
        });
    }
}
