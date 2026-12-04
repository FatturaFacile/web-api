<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\HumanResources\Contracts\PendingLeaveSourceInterface;
use Modules\HumanResources\Exceptions\ReconciliationBlockedException;
use Modules\HumanResources\Exceptions\ReconciliationNotLockedException;
use Modules\HumanResources\Exceptions\TimePeriodClosedException;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\LeaveRequest;
use Modules\HumanResources\Models\PayrollReconciliation;
use Modules\HumanResources\Models\TimeAuditEntry;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimePeriodClosing;
use Modules\HumanResources\Models\TimeRecordingProfile;
use Modules\HumanResources\Services\TimeTracking\OvertimeCalculator;
use Modules\HumanResources\Services\TimeTracking\PayrollTimeViewService;
use Modules\HumanResources\Services\TimeTracking\SwissWorkingTimeRules;
use Modules\HumanResources\Services\TimeTracking\TimePeriodClosingService;
use Modules\HumanResources\Services\TimeTracking\TimeRecordingMode;
use Modules\HumanResources\Services\TimeTracking\WorkingDayResult;
use Modules\HumanResources\Services\TimeTracking\WorkingTimeReport;
use Modules\HumanResources\Services\WorkingTimeCalculator;
use Modules\HumanResources\Support\Decimal;

/**
 * The monthly payroll reconciliation (quadratura) of the working time records: it finds the anomalies per employee, computes
 * the payable hours and, once the HR officer is satisfied, locks the month with the existing time period closing and keeps a
 * snapshot of what was reconciled. Blocking anomalies refuse the lock unless they are overridden with an acknowledged
 * reason, which stays in the time audit history.
 *
 * Reading the month refreshes, as the payroll view does, the night work compensation balance of the employees: derived and
 * idempotent data, never a clock event.
 */
final class PayrollReconciliationService
{
    /** @var array<string, array<string, true>> */
    private array $holidayCache = [];

    public function __construct(
        private readonly WorkingTimeCalculator $calculator,
        private readonly PayrollTimeViewService $payrollView,
        private readonly OvertimeCalculator $overtime,
        private readonly TimePeriodClosingService $closings,
        private readonly PendingLeaveSourceInterface $pendingLeave,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Evaluate a month: the anomalies and the payable hours of every employee of the active company.
     */
    public function check(int $year, int $month): ReconciliationReport
    {
        $from = sprintf('%04d-%02d-01', $year, $month);
        $to = CarbonImmutable::parse($from)->endOfMonth()->format('Y-m-d');
        $now = CarbonImmutable::now(SwissWorkingTimeRules::TIMEZONE);
        $today = $now->format('Y-m-d');
        $this->holidayCache = [];

        $employees = $this->employees($from, $to);
        $users = User::query()->whereIn('id', $employees->pluck('user_id')->filter()->all())->get()->keyBy('id');
        $profiles = TimeRecordingProfile::query()->whereIn('user_id', $users->keys()->all())->get()->keyBy('user_id');
        $events = $this->events($users->keys()->all(), $from, $to);
        $leaves = $this->leaveRequests($employees->pluck('id')->all(), $from, $to);
        $pending = collect($this->pendingLeave->pending($now))
            ->filter(static fn (array $item): bool => $item['start_date'] <= $to && $item['end_date'] >= $from)
            ->groupBy('employee_id');
        $country = (string) Tenant::query()->whereKey($this->tenantContext->getTenantId())->value('country');

        $rows = [];
        $parts = [];
        $anomalies = [];

        foreach ($employees as $employee) {
            $user = $employee->user_id === null ? null : $users->get($employee->user_id);
            $profile = $user === null ? null : $profiles->get($user->id);
            $jurisdiction = $this->jurisdiction($profile, $country);
            $result = $this->evaluateEmployee(
                $employee,
                $user,
                $profile,
                $jurisdiction,
                $events->get((string) $employee->user_id, collect()),
                $leaves->get((string) $employee->id, collect()),
                $pending->get((string) $employee->id, collect())->all(),
                $from,
                $to,
                $today,
            );

            $blocking = count(array_filter($result['anomalies'], static fn (ReconciliationAnomaly $a): bool => $a->isBlocking()));
            $parts[] = $result['breakdown'];
            $anomalies = [...$anomalies, ...$result['anomalies']];
            $rows[] = [
                'employee_id' => (string) $employee->id,
                'user_id' => $employee->user_id === null ? null : (string) $employee->user_id,
                'employee_number' => (string) $employee->employee_number,
                'full_name' => (string) $employee->full_name,
                'jurisdiction' => $jurisdiction,
                'fte_ratio' => (string) $employee->fte_ratio,
                'recording_mode' => $result['recording_mode'],
                'anomalies' => ['blocking' => $blocking, 'warning' => count($result['anomalies']) - $blocking],
                'breakdown' => $result['breakdown']->toArray(),
            ];
        }

        usort($anomalies, static fn (ReconciliationAnomaly $a, ReconciliationAnomaly $b): int => [$a->isBlocking() ? 0 : 1, $a->employeeName, $a->date ?? '', $a->code]
            <=> [$b->isBlocking() ? 0 : 1, $b->employeeName, $b->date ?? '', $b->code]);

        $closing = TimePeriodClosing::query()->where('year', $year)->where('month', $month)->first();

        return new ReconciliationReport(
            year: $year,
            month: $month,
            from: $from,
            to: $to,
            closingStatus: $closing === null ? 'open' : ($closing->isClosed() ? 'closed' : 'reopened'),
            closingId: $closing === null ? null : (string) $closing->id,
            employees: $rows,
            totals: PayableHours::sum($parts)->toArray(),
            anomalies: $anomalies,
        );
    }

    /**
     * Lock a month after the reconciliation. Blocking anomalies refuse the lock unless the caller acknowledges them with a
     * reason; the reason is stored with the snapshot and in the time audit history. The month is closed with the existing
     * time period closing, so clock events and daily records of the month can no longer change.
     */
    public function lock(User $actor, int $year, int $month, ?string $overrideReason = null, bool $acknowledged = false, bool $transferToPayroll = false): PayrollReconciliation
    {
        if ($this->closings->isClosed($year, $month)) {
            throw new TimePeriodClosedException(sprintf('Il mese %02d/%d è già chiuso.', $month, $year));
        }

        $report = $this->check($year, $month);
        $blocking = $report->blockingCount();
        $reason = trim((string) $overrideReason);
        $minimumLength = (int) config('hr_reconciliation.override_reason_min_length', 10);

        if ($blocking > 0 && (! $acknowledged || mb_strlen($reason) < $minimumLength)) {
            throw ReconciliationBlockedException::forAnomalies($blocking, $minimumLength);
        }

        return DB::transaction(function () use ($actor, $year, $month, $report, $blocking, $reason, $transferToPayroll): PayrollReconciliation {
            $closing = $this->closings->close($actor, $year, $month, $transferToPayroll);
            $overridden = $blocking > 0;

            PayrollReconciliation::query()->where('year', $year)->where('month', $month)->where('status', PayrollReconciliation::StatusActive)
                ->update(['status' => PayrollReconciliation::StatusSuperseded]);

            $snapshot = PayrollReconciliation::query()->create([
                'year' => $year,
                'month' => $month,
                'time_period_closing_id' => $closing->id,
                'status' => PayrollReconciliation::StatusActive,
                'blocking_count' => $blocking,
                'warning_count' => $report->warningCount(),
                'override_reason' => $overridden ? $reason : null,
                'locked_at' => now(),
                'locked_by' => $actor->id,
                'totals' => $report->totals,
                'employees' => $report->employees,
                'anomalies' => $report->anomaliesAsArrays(),
            ]);

            $closing->forceFill(['summary' => [...($closing->summary ?? []), 'reconciliation' => [
                'id' => $snapshot->id,
                'blocking_anomalies' => $blocking,
                'warning_anomalies' => $report->warningCount(),
                'overridden' => $overridden,
            ]]])->save();

            TimeAuditEntry::create([
                'user_id' => null,
                'entity_type' => 'PayrollReconciliation',
                'entity_id' => $snapshot->id,
                'action' => $overridden ? 'LockedWithOverride' : 'Locked',
                'before_values' => null,
                'after_values' => ['year' => $year, 'month' => $month, 'blocking_anomalies' => $blocking, 'warning_anomalies' => $report->warningCount()],
                'reason' => $overridden ? $reason : null,
                'actor_id' => $actor->id,
                'actor_name' => (string) $actor->name,
                'occurred_at' => CarbonImmutable::now(),
            ]);

            return $snapshot;
        });
    }

    /**
     * The snapshot of the latest lock of a month that is still locked.
     */
    public function lockedSnapshot(int $year, int $month): PayrollReconciliation
    {
        $snapshot = $this->closings->isClosed($year, $month)
            ? PayrollReconciliation::query()->where('year', $year)->where('month', $month)->where('status', PayrollReconciliation::StatusActive)->latest('locked_at')->first()
            : null;

        return $snapshot ?? throw ReconciliationNotLockedException::forMonth($year, $month);
    }

    /**
     * @return Collection<int, Employee>
     */
    private function employees(string $from, string $to): Collection
    {
        return Employee::query()
            ->where('employment_status', '!=', 'candidate')
            ->whereDate('hire_date', '<=', $to)
            ->where(static fn ($query) => $query->whereNull('termination_date')->orWhereDate('termination_date', '>=', $from))
            ->orderBy('last_name')->orderBy('first_name')->orderBy('id')
            ->get();
    }

    /**
     * The clock events of the users from the day before to the day after the month (a night shift crosses the month end).
     *
     * @param  list<string>  $userIds
     * @return Collection<array-key, Collection<int, TimeClockEvent>>
     */
    private function events(array $userIds, string $from, string $to): Collection
    {
        if ($userIds === []) {
            return collect();
        }

        return TimeClockEvent::query()
            ->whereIn('user_id', $userIds)
            ->betweenLocalDays(SwissWorkingTimeRules::localDate($from)->subDay()->format('Y-m-d'), SwissWorkingTimeRules::localDate($to)->addDay()->format('Y-m-d'))
            ->orderBy('occurred_at')->orderBy('created_at')->orderBy('id')
            ->get()
            ->groupBy('user_id')
            ->map(static fn ($group): Collection => collect($group->all()));
    }

    /**
     * @param  list<string>  $employeeIds
     * @return Collection<array-key, Collection<int, LeaveRequest>>
     */
    private function leaveRequests(array $employeeIds, string $from, string $to): Collection
    {
        if ($employeeIds === []) {
            return collect();
        }

        return LeaveRequest::query()
            ->with('leaveType')
            ->whereIn('employee_id', $employeeIds)
            ->whereIn('status', ['approved', 'pending_approval'])
            ->whereDate('end_date', '>=', $from)
            ->whereDate('start_date', '<=', $to)
            ->orderBy('start_date')->orderBy('id')
            ->get()
            ->groupBy('employee_id')
            ->map(static fn ($group): Collection => collect($group->all()));
    }

    private function jurisdiction(?TimeRecordingProfile $profile, string $tenantCountry): string
    {
        $configured = strtoupper(trim((string) $profile?->jurisdiction));

        if (in_array($configured, ['CH', 'IT'], true)) {
            return $configured;
        }

        return strtoupper($tenantCountry) === 'IT' ? 'IT' : 'CH';
    }

    /**
     * @param  Collection<int, TimeClockEvent>  $events
     * @param  Collection<int, LeaveRequest>  $leaves
     * @param  list<array<string, mixed>>  $pending
     * @return array{breakdown: PayableHours, anomalies: list<ReconciliationAnomaly>, recording_mode: string}
     */
    private function evaluateEmployee(
        Employee $employee,
        ?User $user,
        ?TimeRecordingProfile $profile,
        string $jurisdiction,
        Collection $events,
        Collection $leaves,
        array $pending,
        string $from,
        string $to,
        string $today,
    ): array {
        $found = [];
        $fteTarget = $this->fteTargetMinutes($employee, $profile, $jurisdiction, $from, $to);
        $leaveMinutes = $this->leaveMinutes($employee, $profile, $leaves, $from, $to);
        $workedByDate = [];

        foreach ($pending as $item) {
            $found[] = [
                'code' => AnomalyCode::PendingLeaveApproval->value,
                'severity' => AnomalyCode::PendingLeaveApproval->severity(),
                'date' => max((string) $item['start_date'], $from),
                'details' => [
                    'request_id' => $item['request_id'],
                    'source' => $item['source'],
                    'leave_type' => $item['leave_type'],
                    'start_date' => $item['start_date'],
                    'end_date' => $item['end_date'],
                    'days_waiting' => $item['days_waiting'],
                ],
            ];
        }

        if ($user === null) {
            $found[] = ['code' => AnomalyCode::NoTimeAccount->value, 'severity' => AnomalyCode::NoTimeAccount->severity(), 'date' => null, 'details' => ['reason' => 'employee_not_linked_to_user']];
            $found = [...$found, ...AttendanceAnomalyRules::leaveOverlaps($this->leaveSummaries($leaves), [], $from, $to)];

            return [
                'breakdown' => PayableHours::compute(0, [], 0, 0, $leaveMinutes, 0, 0, $fteTarget),
                'anomalies' => $this->attach($found, $employee),
                'recording_mode' => 'none',
            ];
        }

        $userId = (string) $user->id;
        $report = $this->calculator->evaluate($user, $from, $to);
        $view = $this->payrollView->view($user, $from, $to);
        $rules = $this->overtime->calculate($user, $from, $to);
        $detailed = $report->recordingMode === TimeRecordingMode::Detailed;
        $days = array_map(static fn (WorkingDayResult $day): array => [
            'date' => $day->date->format('Y-m-d'),
            'planned_minutes' => $day->plannedMinutes,
            'worked_minutes' => $day->workedMinutes,
            'absence' => $day->absence,
            'rest_before_minutes' => $day->restBeforeMinutes,
            'break_minutes' => $day->breakMinutes,
            'first_in' => $day->firstIn,
            'last_out' => $day->lastOut,
        ], $report->days);

        foreach ($days as $day) {
            $workedByDate[$day['date']] = $day['worked_minutes'];
        }

        if ($detailed) {
            $found = [...$found, ...AttendanceAnomalyRules::unpairedPunches(
                $events->map(static fn (TimeClockEvent $event): array => [
                    'at' => SwissWorkingTimeRules::toLocal($event->occurred_at),
                    'type' => $event->event_type->value,
                ])->values()->all(),
                $from,
                $to,
                $today,
            ), ...AttendanceAnomalyRules::scheduledWithoutRecord($days, $today)];
        }

        $found = [...$found, ...AttendanceAnomalyRules::leaveOverlaps($this->leaveSummaries($leaves), $workedByDate, $from, $to)];
        $overtimeFacts = $this->overtimeFacts($user, $report, $rules, $jurisdiction, $to);
        $found = [...$found, ...AttendanceAnomalyRules::overtime($overtimeFacts)];

        if ($jurisdiction === 'IT') {
            $found = [
                ...$found,
                ...AttendanceAnomalyRules::italianDailyRest($userId, $days),
                ...AttendanceAnomalyRules::italianWeeklyAverage($userId, $days),
            ];
        } else {
            $thresholds = (array) config('hr_reconciliation.daily_rest_minutes.CH', ['violation' => 480, 'reduced' => 660]);
            $found = [
                ...$found,
                ...AttendanceAnomalyRules::swissDailyRest($days, (int) $thresholds['violation'], (int) $thresholds['reduced']),
                ...AttendanceAnomalyRules::swissWeeklyLimit(array_map(static fn ($week): array => $week->toArray(), $report->weeks), $from),
                ...($detailed ? AttendanceAnomalyRules::swissBreaks($userId, $days) : []),
            ];
        }

        $effectiveTiers = $overtimeFacts['tiers'] !== [] ? $overtimeFacts['tiers'] : $this->fallbackTiers($report, $overtimeFacts['target_surplus_minutes']);
        $breakdown = PayableHours::compute(
            workedMinutes: (int) $view['totals']['payroll_minutes'],
            overtimeTiers: $effectiveTiers,
            nightMinutes: (int) $view['totals']['night_minutes'],
            sundayHolidayMinutes: $this->sundayHolidayMinutes($report, $view['days']),
            leave: $leaveMinutes,
            creditedMinutes: $report->creditedMinutes(),
            targetMinutes: $report->targetMinutes(),
            fteTargetMinutes: $fteTarget,
        );

        return ['breakdown' => $breakdown, 'anomalies' => $this->attach($found, $employee), 'recording_mode' => $report->recordingMode->value];
    }

    /**
     * @param  list<array{code: string, severity: string, date: string|null, details: array<string, mixed>}>  $found
     * @return list<ReconciliationAnomaly>
     */
    private function attach(array $found, Employee $employee): array
    {
        return array_map(
            static fn (array $item): ReconciliationAnomaly => ReconciliationAnomaly::fromRule($item, (string) $employee->id, (string) $employee->full_name),
            $found,
        );
    }

    /**
     * @param  Collection<int, LeaveRequest>  $leaves
     * @return list<array{id: string, start: string, end: string, status: string}>
     */
    private function leaveSummaries(Collection $leaves): array
    {
        return $leaves->map(static fn (LeaveRequest $leave): array => [
            'id' => (string) $leave->id,
            'start' => $leave->start_date->format('Y-m-d'),
            'end' => $leave->end_date->format('Y-m-d'),
            'status' => (string) $leave->status,
        ])->values()->all();
    }

    /**
     * @param  array{totals: list<array<string, mixed>>}  $rules
     * @return array{jurisdiction: string, tiers: list<array{rule_code: string|null, basis: string|null, minutes: int, premium_percent: string|null, wage_type_code: string|null}>, month_overtime_minutes: int, target_surplus_minutes: int, statutory_year_minutes: int|null, statutory_cap_minutes: int|null, year_to_date_overtime_minutes: int|null, it_annual_limit_minutes: int, monthly_limit_minutes: int|null, without_rule_minimum_minutes: int}
     */
    private function overtimeFacts(User $user, WorkingTimeReport $report, array $rules, string $jurisdiction, string $to): array
    {
        $tiers = array_map(static fn (array $total): array => [
            'rule_code' => $total['rule_code'] === null ? null : (string) $total['rule_code'],
            'basis' => $total['basis'] === null ? null : (string) $total['basis'],
            'minutes' => (int) $total['minutes'],
            'premium_percent' => $total['premium_percent'] === null ? null : (string) $total['premium_percent'],
            'wage_type_code' => $total['wage_type_code'] === null ? null : (string) $total['wage_type_code'],
        ], $rules['totals']);
        $surplus = 0;

        foreach ($report->days as $day) {
            if ($day->targetMinutes > 0 && $day->workedMinutes > $day->targetMinutes) {
                $surplus += $day->workedMinutes - $day->targetMinutes;
            }
        }

        $monthOvertime = (int) array_sum(array_column($tiers, 'minutes'));
        $yearToDate = null;

        if ($jurisdiction === 'IT' && ($monthOvertime > 0 || $surplus > 0)) {
            $yearToDate = (int) array_sum(array_column($this->overtime->calculate($user, substr($to, 0, 4).'-01-01', $to)['totals'], 'minutes'));
        }

        $monthlyLimit = config('hr_reconciliation.overtime.monthly_limit_minutes');

        return [
            'jurisdiction' => $jurisdiction,
            'tiers' => $tiers,
            'month_overtime_minutes' => $monthOvertime,
            'target_surplus_minutes' => $surplus,
            'statutory_year_minutes' => $report->statutoryOvertimeYearMinutes(),
            'statutory_cap_minutes' => $report->statutoryOvertimeCapMinutes,
            'year_to_date_overtime_minutes' => $yearToDate,
            'it_annual_limit_minutes' => (int) config('hr_reconciliation.overtime.it_annual_limit_minutes', 15000),
            'monthly_limit_minutes' => $monthlyLimit === null ? null : (int) $monthlyLimit,
            'without_rule_minimum_minutes' => (int) config('hr_reconciliation.overtime.without_rule_minimum_minutes', 60),
        ];
    }

    /**
     * Without overtime rules the payroll transfer pays the statutory overtime, or else the daily surplus over the target at
     * 125%: the breakdown shows the same minutes.
     *
     * @return list<array{rule_code: string|null, basis: string|null, minutes: int, premium_percent: string|null, wage_type_code: string|null}>
     */
    private function fallbackTiers(WorkingTimeReport $report, int $surplus): array
    {
        $statutory = $report->statutoryOvertimeMinutes();

        if ($statutory > 0) {
            return [['rule_code' => 'statutory', 'basis' => 'weekly', 'minutes' => $statutory, 'premium_percent' => '25', 'wage_type_code' => '1010']];
        }

        return $surplus > 0 ? [['rule_code' => 'target_surplus', 'basis' => 'daily', 'minutes' => $surplus, 'premium_percent' => '25', 'wage_type_code' => '1010']] : [];
    }

    /**
     * The Sunday and public holiday minutes, as the transfer to payroll counts them for the 50% supplement.
     *
     * @param  list<array<string, mixed>>  $viewDays
     */
    private function sundayHolidayMinutes(WorkingTimeReport $report, array $viewDays): int
    {
        $byDate = [];

        foreach ($viewDays as $viewDay) {
            $byDate[(string) $viewDay['date']] = $viewDay;
        }

        $minutes = 0;

        foreach ($report->days as $day) {
            $viewDay = $byDate[$day->date->format('Y-m-d')] ?? null;
            $payable = (int) ($viewDay['payroll_minutes'] ?? $day->workedMinutes);
            $holidayWork = ((int) ($viewDay['holiday_allowance_minutes'] ?? 0) > 0) || ($day->absence !== null && $payable > 0);

            if ($payable > 0 && ($day->sundayWork || $holidayWork)) {
                $minutes += $payable;
            }
        }

        return $minutes;
    }

    /**
     * The minutes of the working days covered by approved leave, by kind. A day counts once (the first leave that covers
     * it, as in the working time engine) and only when it is a working day of the employee, not a public holiday and inside
     * the employment.
     *
     * @param  Collection<int, LeaveRequest>  $leaves
     * @return array{paid: int, unpaid: int, sick: int, accident: int}
     */
    private function leaveMinutes(Employee $employee, ?TimeRecordingProfile $profile, Collection $leaves, string $from, string $to): array
    {
        $buckets = ['paid' => 0, 'unpaid' => 0, 'sick' => 0, 'accident' => 0];
        $approved = $leaves->filter(static fn (LeaveRequest $leave): bool => $leave->status === 'approved')->values();

        if ($approved->isEmpty()) {
            return $buckets;
        }

        $workDays = max(1, min(7, $profile === null ? 5 : (int) $profile->work_days_per_week));
        $dailyMinutes = (int) round(($profile === null ? 42.0 : (float) $profile->weekly_hours) * 60 / $workDays);
        $holidays = $this->holidays($profile?->canton, $from, $to);

        for ($day = CarbonImmutable::parse($from); $day->format('Y-m-d') <= $to; $day = $day->addDay()) {
            $date = $day->format('Y-m-d');

            if (($day->dayOfWeek + 6) % 7 >= $workDays || isset($holidays[$date]) || ! $this->isEmployed($employee, $date)) {
                continue;
            }

            $leave = $approved->first(static fn (LeaveRequest $candidate): bool => $candidate->start_date->format('Y-m-d') <= $date && $candidate->end_date->format('Y-m-d') >= $date);

            if ($leave === null) {
                continue;
            }

            $category = (string) $leave->leaveType?->category;
            $bucket = match (true) {
                $category === 'sick' => 'sick',
                $category === 'accident' => 'accident',
                $category === 'unpaid' || ! (bool) $leave->leaveType?->is_paid => 'unpaid',
                default => 'paid',
            };
            $buckets[$bucket] += $dailyMinutes;
        }

        return $buckets;
    }

    /**
     * The full-time monthly target of the jurisdiction times the FTE ratio, on the Monday to Friday days of the month that
     * are not public holidays and fall inside the employment.
     */
    private function fteTargetMinutes(Employee $employee, ?TimeRecordingProfile $profile, string $jurisdiction, string $from, string $to): int
    {
        $holidays = $this->holidays($profile?->canton, $from, $to);
        $days = 0;

        for ($day = CarbonImmutable::parse($from); $day->format('Y-m-d') <= $to; $day = $day->addDay()) {
            $date = $day->format('Y-m-d');

            if ($day->isWeekday() && ! isset($holidays[$date]) && $this->isEmployed($employee, $date)) {
                $days++;
            }
        }

        $weeklyHours = (string) config('hr_reconciliation.full_time_weekly_hours.'.$jurisdiction, $jurisdiction === 'IT' ? 40 : 42);
        $dailyMinutes = Decimal::div(Decimal::mul($weeklyHours, '60'), '5');

        return (int) Decimal::round(Decimal::mul(Decimal::mul((string) $days, $dailyMinutes), Decimal::of($employee->fte_ratio)), 0);
    }

    private function isEmployed(Employee $employee, string $date): bool
    {
        return $date >= $employee->hire_date->format('Y-m-d')
            && ($employee->termination_date === null || $date <= $employee->termination_date->format('Y-m-d'));
    }

    /**
     * @return array<string, true>
     */
    private function holidays(?string $canton, string $from, string $to): array
    {
        $dates = [];

        for ($year = (int) substr($from, 0, 4); $year <= (int) substr($to, 0, 4); $year++) {
            $key = ($canton ?? '').'|'.$year;
            $this->holidayCache[$key] ??= array_fill_keys(array_map(static fn ($holiday): string => $holiday->date, $this->calculator->holidays($canton, $year)), true);
            $dates += $this->holidayCache[$key];
        }

        return $dates;
    }
}
