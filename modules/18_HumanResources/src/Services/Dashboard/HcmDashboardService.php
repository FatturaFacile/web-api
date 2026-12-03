<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Dashboard;

use Carbon\CarbonImmutable;
use Illuminate\Support\Carbon;
use Modules\HumanResources\Contracts\ExpiryComplianceSourceInterface;
use Modules\HumanResources\Contracts\PendingLeaveSourceInterface;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Services\Analytics\HrAnalyticsService;
use Modules\HumanResources\Services\Reconciliation\PayrollReconciliationService;

/**
 * The HCM dashboard: headcount, what expires, the leave requests waiting for approval and the readiness of the payroll
 * month. Every figure is computed on request (nothing is cached) from the active company only, and the data that lives in
 * other modules (leave, health and safety, permits) arrives through the contracts of this module.
 */
final class HcmDashboardService
{
    private const int ItemLimit = 25;

    private const int PendingLeaveItemLimit = 10;

    private const int TopDepartments = 5;

    public function __construct(
        private readonly HrAnalyticsService $analytics,
        private readonly ExpiryComplianceSourceInterface $expiries,
        private readonly PendingLeaveSourceInterface $pendingLeave,
        private readonly PayrollReconciliationService $reconciliation,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function build(int $days, ?int $year = null, ?int $month = null): array
    {
        $today = CarbonImmutable::today();
        [$year, $month] = $year !== null && $month !== null ? [$year, $month] : $this->defaultPayrollMonth($today);

        return [
            'as_of' => $today->format('Y-m-d'),
            'window_days' => $days,
            'headcount' => $this->headcount($today),
            'expiring' => $this->expiring($today, $days),
            'pending_leave_approvals' => $this->pendingLeaveApprovals($today),
            'payroll_readiness' => $this->payrollReadiness($year, $month),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function headcount(CarbonImmutable $today): array
    {
        $asOf = Carbon::parse($today->format('Y-m-d'))->startOfDay();
        $figures = $this->analytics->headcount($asOf->copy(), $asOf->copy(), $asOf);
        $present = Employee::query()
            ->whereNotIn('employment_status', ['candidate', 'terminated', 'retired'])
            ->whereDate('hire_date', '<=', $today->format('Y-m-d'))
            ->where(static fn ($query) => $query->whereNull('termination_date')->orWhereDate('termination_date', '>=', $today->format('Y-m-d')))
            ->get(['id', 'employment_status'])
            ->countBy('employment_status');
        $terminated = Employee::query()
            ->whereNotNull('termination_date')
            ->whereDate('termination_date', '>=', $today->subYear()->format('Y-m-d'))
            ->whereDate('termination_date', '<=', $today->format('Y-m-d'))
            ->where('employment_status', '!=', 'candidate')
            ->count();

        return [
            'total' => (int) $figures['total'],
            'active' => (int) ($present['active'] ?? 0),
            'probation' => (int) ($present['probation'] ?? 0),
            'on_leave' => (int) ($present['on_leave'] ?? 0),
            'suspended' => (int) ($present['suspended'] ?? 0),
            'terminated_last_12m' => $terminated,
            'by_employment_type' => $figures['by_employment_type'],
            'by_department' => array_slice($figures['by_department'], 0, self::TopDepartments),
        ];
    }

    /**
     * @return array<string, array{count: int, items: list<array<string, mixed>>}>
     */
    private function expiring(CarbonImmutable $today, int $days): array
    {
        $hr = $this->analytics->upcomingExpiries(Carbon::parse($today->format('Y-m-d'))->startOfDay(), $days);
        $other = $this->expiries->expiring($today, $days);

        return [
            'contracts' => $this->list($hr['contract_expiries']),
            'probations' => $this->list($hr['probation_ends']),
            'work_permits' => $this->list($other['work_permits']),
            'safety_certificates' => $this->list($other['safety_certificates']),
            'ppe_replacements' => $this->list($other['ppe_replacements']),
            'medical_visits' => $this->list($other['medical_visits']),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $items
     * @return array{count: int, items: list<array<string, mixed>>}
     */
    private function list(array $items): array
    {
        return ['count' => count($items), 'items' => array_slice($items, 0, self::ItemLimit)];
    }

    /**
     * @return array{count: int, oldest_days: int, items: list<array<string, mixed>>}
     */
    private function pendingLeaveApprovals(CarbonImmutable $today): array
    {
        $pending = $this->pendingLeave->pending($today);

        return [
            'count' => count($pending),
            'oldest_days' => $pending === [] ? 0 : (int) max(array_column($pending, 'days_waiting')),
            'items' => array_slice($pending, 0, self::PendingLeaveItemLimit),
        ];
    }

    /**
     * @return array{year: int, month: int, closing_status: string, blocking_anomalies: int, warning_anomalies: int, ready: bool}
     */
    private function payrollReadiness(int $year, int $month): array
    {
        $report = $this->reconciliation->check($year, $month);

        return [
            'year' => $year,
            'month' => $month,
            'closing_status' => $report->closingStatus,
            'blocking_anomalies' => $report->blockingCount(),
            'warning_anomalies' => $report->warningCount(),
            'ready' => $report->blockingCount() === 0,
        ];
    }

    /**
     * The month payroll is being prepared for: the previous calendar month.
     *
     * @return array{0: int, 1: int}
     */
    private function defaultPayrollMonth(CarbonImmutable $today): array
    {
        $previous = $today->startOfMonth()->subMonth();

        return [$previous->year, $previous->month];
    }
}
