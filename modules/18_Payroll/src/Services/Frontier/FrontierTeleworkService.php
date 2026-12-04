<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\HumanResources\Models\AttendanceRecord;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Models\PayrollEmployeeProfile;
use Modules\Payroll\Models\PayrollFrontierWorkLog;
use Modules\Payroll\Notifications\FrontierTeleworkThresholdNotification;

/**
 * The work location ledger of the cross-border employees and what is derived from it: the teleworking ratio against the
 * 25 % threshold, the HR dashboard, the pre-approval of teleworking days and the alerts to HR and to the employee.
 */
final class FrontierTeleworkService
{
    /** @var list<string> Roles of the company that receive the alerts. */
    private const array AlertRoles = ['owner', 'admin', 'hr'];

    public function __construct(
        private readonly FrontierRulesResolver $rules,
        private readonly FrontierProfileService $profiles,
        private readonly TeleworkThresholdMonitorService $monitor,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function dashboard(int $year): array
    {
        $rules = $this->rules->forYear($year);
        $profiles = PayrollEmployeeProfile::query()->where('residence_country', 'IT')->get();
        $employees = Employee::query()->whereIn('id', $profiles->pluck('employee_id'))->get()->keyBy('id');
        $logs = PayrollFrontierWorkLog::query()->whereIn('employee_id', $profiles->pluck('employee_id'))->whereBetween('work_date', ["{$year}-01-01", "{$year}-12-31"])->get()->groupBy('employee_id');
        $workers = [];
        $kpis = ['total_frontier_workers' => 0, 'old_regime' => 0, 'new_regime' => 0, 'warning_zone' => 0, 'at_risk' => 0, 'breached' => 0];

        foreach ($profiles as $profile) {
            $employee = $employees->get($profile->employee_id);
            $regime = $this->profiles->classify($profile, $year, $rules)->effective;

            if ($employee === null || $regime === FrontierRegime::NotCovered) {
                continue;
            }

            $summary = $this->summary($employee, $logs->get($profile->employee_id, collect()), $year, $rules);
            $level = TeleworkLevel::from($summary['level']);
            $workers[] = ['employee_id' => (string) $employee->id, 'employee_name' => (string) $employee->full_name, 'regime' => $regime->value, ...$summary];
            $kpis['total_frontier_workers']++;
            $kpis[$regime === FrontierRegime::Old ? 'old_regime' : 'new_regime']++;
            $kpis['warning_zone'] += $level->severity() >= TeleworkLevel::Warning->severity() ? 1 : 0;
            $kpis['at_risk'] += $level->severity() >= TeleworkLevel::Critical->severity() ? 1 : 0;
            $kpis['breached'] += $level === TeleworkLevel::Breach ? 1 : 0;
        }

        usort($workers, static fn (array $a, array $b): int => $b['projected_ratio_percent'] <=> $a['projected_ratio_percent']);

        return [
            'year' => $year,
            'thresholds' => ['warning' => (float) $rules->warningPercent, 'critical' => (float) $rules->criticalPercent, 'breach' => (float) $rules->breachPercent],
            'kpis' => $kpis,
            'workers' => $workers,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function logs(Employee $employee, int $year): array
    {
        $rows = $this->yearLogs($employee, $year);

        return [
            'employee_id' => (string) $employee->id,
            'year' => $year,
            'summary' => $this->summaryOf($employee, $year, $rows),
            'logs' => $rows->sortBy(static fn (PayrollFrontierWorkLog $log): string => $log->work_date->format('Y-m-d'))->values()->map(static fn (PayrollFrontierWorkLog $log): array => [
                'id' => (string) $log->id,
                'work_date' => $log->work_date->format('Y-m-d'),
                'location' => $log->location,
                'day_fraction' => (float) $log->day_fraction,
                'source' => $log->source,
                'note' => $log->note,
            ])->all(),
        ];
    }

    /**
     * Records the days; one row per employee and day. An alert goes to HR and to the employee when the level rises to
     * warning or worse.
     *
     * @param  list<array{work_date: string, location: string, day_fraction?: float|string|null, note?: string|null}>  $entries
     * @return array<string, mixed>
     */
    public function saveLogs(Employee $employee, int $year, array $entries, ?User $actor = null, string $source = 'manual'): array
    {
        $before = TeleworkLevel::from($this->summaryOf($employee, $year, $this->yearLogs($employee, $year))['level']);

        DB::transaction(function () use ($employee, $entries, $actor, $source): void {
            foreach ($entries as $entry) {
                $log = PayrollFrontierWorkLog::query()->withTrashed()->firstOrNew(['employee_id' => $employee->id, 'work_date' => $entry['work_date']]);
                $log->location = $entry['location'];
                $log->day_fraction = $entry['day_fraction'] ?? 1;
                $log->note = $entry['note'] ?? null;
                $log->source = $source;
                $log->created_by ??= $actor?->id;
                $log->updated_by = $actor?->id;
                $log->deleted_at = null;
                $log->save();
            }
        });

        $result = $this->logs($employee, $year);
        $after = TeleworkLevel::from($result['summary']['level']);
        $result['alert'] = null;

        if ($after->severity() > $before->severity() && $after !== TeleworkLevel::Ok) {
            $risks = $this->monitor->risksOf($after);
            $this->notify($employee, $year, $after, (float) $result['summary']['projected_ratio_percent'], $risks);
            $result['alert'] = ['level' => $after->value, 'risks' => $risks];
        }

        return $result;
    }

    /**
     * Presence in Switzerland from the clock-in records: a day with an attendance record and no logged location becomes a
     * day in the Swiss office. Days already logged are left as they are.
     *
     * @return array<string, mixed>
     */
    public function importAttendance(Employee $employee, int $year, ?User $actor = null): array
    {
        $logged = $this->yearLogs($employee, $year)->map(static fn (PayrollFrontierWorkLog $log): string => $log->work_date->format('Y-m-d'))->all();
        $entries = AttendanceRecord::query()
            ->where('employee_id', $employee->id)
            ->whereBetween('work_date', ["{$year}-01-01", "{$year}-12-31"])
            ->get()
            ->map(static fn (AttendanceRecord $record): string => $record->work_date->format('Y-m-d'))
            ->unique()
            ->reject(static fn (string $date): bool => in_array($date, $logged, true))
            ->map(static fn (string $date): array => ['work_date' => $date, 'location' => WorkLocation::SwissOffice->value, 'day_fraction' => 1, 'note' => null])
            ->values()
            ->all();

        return $this->saveLogs($employee, $year, $entries, $actor, 'attendance');
    }

    /**
     * Pre-approval of teleworking days: the projected annual ratio if the request is granted.
     *
     * @return array<string, mixed>
     */
    public function validateRequest(Employee $employee, string $startDate, string $endDate, bool $includeWeekends): array
    {
        $start = CarbonImmutable::parse($startDate)->startOfDay();
        $end = CarbonImmutable::parse($endDate)->startOfDay();
        $year = $start->year;
        $rules = $this->rules->forYear($year);
        $logs = $this->yearLogs($employee, $year);
        $alreadyRemote = $logs->where('location', WorkLocation::ItalyRemote->value)->map(static fn (PayrollFrontierWorkLog $log): string => $log->work_date->format('Y-m-d'))->all();
        $requested = 0;

        for ($day = $start; $day <= $end; $day = $day->addDay()) {
            if ($day->year === $year && ($includeWeekends || ! $day->isWeekend()) && ! in_array($day->format('Y-m-d'), $alreadyRemote, true)) {
                $requested++;
            }
        }

        return $this->monitor->validateRequest($this->summaryOf($employee, $year, $logs), (string) $requested, $rules);
    }

    /**
     * HR notice: tells HR and the employee the current level of the year, with an optional message.
     *
     * @return array{level: string, notified: list<string>}
     */
    public function sendNotice(Employee $employee, int $year, ?string $message): array
    {
        $summary = $this->summaryOf($employee, $year, $this->yearLogs($employee, $year));
        $level = TeleworkLevel::from($summary['level']);

        return ['level' => $level->value, 'notified' => $this->notify($employee, $year, $level, (float) $summary['projected_ratio_percent'], $this->monitor->risksOf($level), $message)];
    }

    /**
     * @return array<string, mixed>
     */
    public function yearSummary(Employee $employee, int $year): array
    {
        return $this->summaryOf($employee, $year, $this->yearLogs($employee, $year));
    }

    /**
     * @param  Collection<int, PayrollFrontierWorkLog>  $logs
     * @return array<string, mixed>
     */
    public function summaryOf(Employee $employee, int $year, Collection $logs): array
    {
        return $this->summary($employee, $logs, $year, $this->rules->forYear($year));
    }

    /**
     * @param  Collection<int, PayrollFrontierWorkLog>  $logs
     * @return array<string, mixed>
     */
    private function summary(Employee $employee, Collection $logs, int $year, FrontierRules $rules): array
    {
        $entries = $logs->map(static fn (PayrollFrontierWorkLog $log): array => [
            'date' => $log->work_date->format('Y-m-d'),
            'location' => WorkLocation::from($log->location),
            'fraction' => (string) $log->day_fraction,
        ])->values()->all();

        return $this->monitor->summarize(
            $year,
            $employee->hire_date?->format('Y-m-d'),
            $employee->termination_date?->format('Y-m-d'),
            (string) ($employee->fte_ratio ?? '1'),
            $entries,
            $rules,
        );
    }

    /**
     * @return Collection<int, PayrollFrontierWorkLog>
     */
    private function yearLogs(Employee $employee, int $year): Collection
    {
        return PayrollFrontierWorkLog::query()->where('employee_id', $employee->id)->whereBetween('work_date', ["{$year}-01-01", "{$year}-12-31"])->get();
    }

    /**
     * @param  list<string>  $risks
     * @return list<string>
     */
    private function notify(Employee $employee, int $year, TeleworkLevel $level, float $ratio, array $risks, ?string $message = null): array
    {
        $notification = new FrontierTeleworkThresholdNotification((string) $employee->id, (string) $employee->full_name, $year, $level->value, $ratio, $risks, $message);
        $managers = $this->tenantContext->getTenant()->users()->wherePivotIn('role', self::AlertRoles)->get();
        $notified = [];

        if ($managers->isNotEmpty()) {
            Notification::send($managers, $notification);
            $notified[] = 'hr';
        }

        if ($employee->user_id !== null) {
            $user = User::query()->find($employee->user_id);

            if ($user !== null) {
                Notification::send($user, $notification);
                $notified[] = 'employee';
            }
        }

        return $notified;
    }
}
