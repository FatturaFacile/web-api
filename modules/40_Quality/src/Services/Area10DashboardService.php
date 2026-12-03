<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsInstrument;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityInspection\Application\Queries\GetCopqAnalyticsQuery;
use Modules\QualityInspection\Services\CopqService;

/**
 * Area 10 (quality and maintenance) executive dashboard: the quality indicators (first pass yield, open
 * non-conformities by severity, cost of poor quality, on-time CAPA closure, overdue calibrations) next to the
 * maintenance indicators (preventive compliance, MTTR, MTBF, open breakdowns, maintenance cost) and the lists a manager
 * must act on. Everything is read for the active company.
 */
final readonly class Area10DashboardService
{
    private const int UpcomingDays = 30;

    private const int ListLimit = 10;

    public function __construct(private QualityKpiService $quality, private CopqService $copq) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(string $tenantId, ?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();

        return [
            'as_of' => $today->toDateString(),
            'qms' => $this->qms($tenantId, $today),
            'eam' => $this->eam($tenantId, $today),
            'alerts' => $this->alerts($tenantId, $today),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function qms(string $tenantId, CarbonImmutable $today): array
    {
        $analytics = $this->copq->analytics(new GetCopqAnalyticsQuery)['kpis'];

        $bySeverity = array_fill_keys(QmsNonconformity::Severities, 0);
        $open = QmsNonconformity::query()->where('tenant_id', $tenantId)->whereIn('status', QmsNonconformity::OpenStatuses)
            ->select('severity', DB::raw('count(*) as total'))->groupBy('severity')->pluck('total', 'severity');

        foreach ($open as $severity => $total) {
            $bySeverity[(string) $severity] = (int) $total;
        }

        $copq = ['CHF' => '0.00', 'EUR' => '0.00'];
        $costs = QmsNonconformity::query()->where('tenant_id', $tenantId)->where('status', '!=', 'cancelled')->whereNotNull('non_quality_cost')
            ->select('cost_currency', DB::raw('sum(non_quality_cost) as total'))->groupBy('cost_currency')->pluck('total', 'cost_currency');

        foreach ($costs as $currency => $total) {
            $copq[(string) ($currency === '' ? 'CHF' : $currency)] = number_format((float) $total, 2, '.', '');
        }

        $capa = $this->quality->summary($today)['capa'];

        return [
            'fpy_percent' => $analytics['first_pass_yield_pct'],
            'inspections_completed' => $analytics['inspections_completed'],
            'open_ncr_by_severity' => $bySeverity,
            'copq' => $copq,
            'inspection_copq_total' => $analytics['total_copq'],
            'active_8d' => $analytics['active_8d'],
            'on_time_closure_rate' => $capa['on_time_rate'] ?? null,
            'overdue_calibrations' => $this->overdueCalibrations($tenantId, $today)->count(),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function eam(string $tenantId, CarbonImmutable $today): array
    {
        $orders = MaintenanceWorkOrder::query()->where('tenant_id', $tenantId)->where('status', '!=', 'cancelled');

        $due = (clone $orders)->where('maintenance_type', 'preventive')->whereNotNull('scheduled_date')->whereDate('scheduled_date', '<=', $today->toDateString())->get(['scheduled_date', 'completed_at', 'status']);
        $onTime = $due->filter(static fn (MaintenanceWorkOrder $wo): bool => $wo->completed_at !== null && $wo->completed_at->toDateString() <= $wo->scheduled_date->toDateString())->count();

        $corrective = (clone $orders)->whereIn('maintenance_type', ['corrective', 'emergency']);
        $completedCorrective = (clone $corrective)->where('status', 'completed')->whereNotNull('completed_at')->orderBy('completed_at')->get(['started_at', 'completed_at']);

        $mtbf = null;
        if ($completedCorrective->count() > 1) {
            $first = CarbonImmutable::parse($completedCorrective->first()->completed_at);
            $last = CarbonImmutable::parse($completedCorrective->last()->completed_at);
            $mtbf = round($first->diffInDays($last) / ($completedCorrective->count() - 1), 1);
        }

        $repair = $completedCorrective->filter(static fn (MaintenanceWorkOrder $wo): bool => $wo->started_at !== null)
            ->map(static fn (MaintenanceWorkOrder $wo): float => max(0.0, $wo->started_at->diffInMinutes($wo->completed_at, true) / 60));

        return [
            'pm_compliance_percent' => $due->isEmpty() ? null : round($onTime / $due->count() * 100, 1),
            'mttr_hours' => $repair->isEmpty() ? null : round((float) $repair->avg(), 2),
            'mtbf_days' => $mtbf,
            'open_breakdown_work_orders' => (clone $corrective)->whereIn('status', ['scheduled', 'pending_approval', 'in_progress'])->count(),
            'total_maintenance_cost' => number_format((float) (clone $orders)->where('status', 'completed')->sum('total_cost'), 2, '.', ''),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function alerts(string $tenantId, CarbonImmutable $today): array
    {
        $capa = QmsCapaAction::query()->where('tenant_id', $tenantId)->whereIn('status', QmsCapaAction::OpenStatuses)
            ->whereDate('due_date', '<', $today->toDateString())->orderBy('due_date')->limit(self::ListLimit)->get();

        $plans = MaintenancePlan::query()->where('tenant_id', $tenantId)->where('is_active', true)->whereNotNull('next_due_date')
            ->whereDate('next_due_date', '<=', $today->addDays(self::UpcomingDays)->toDateString())->orderBy('next_due_date')->limit(self::ListLimit)->get();

        return [
            'overdue_capa' => $capa->map(static fn (QmsCapaAction $action): array => ['id' => $action->id, 'description' => $action->title, 'due_date' => $action->due_date->toDateString()])->values()->all(),
            'overdue_calibrations' => $this->overdueCalibrations($tenantId, $today)->take(self::ListLimit)
                ->map(static fn (QmsInstrument $instrument): array => ['id' => $instrument->id, 'code' => $instrument->code, 'name' => $instrument->name, 'next_due_on' => $instrument->next_due_on->toDateString()])->values()->all(),
            'upcoming_preventive' => $plans->map(static fn (MaintenancePlan $plan): array => ['id' => $plan->id, 'name' => (string) $plan->name, 'asset_id' => $plan->asset_id, 'next_due_date' => $plan->next_due_date->toDateString()])->values()->all(),
        ];
    }

    /**
     * @return Collection<int, QmsInstrument>
     */
    private function overdueCalibrations(string $tenantId, CarbonImmutable $today): Collection
    {
        return QmsInstrument::query()->where('tenant_id', $tenantId)->where('status', 'active')->whereNotNull('next_due_on')
            ->whereDate('next_due_on', '<', $today->toDateString())->orderBy('next_due_on')->get();
    }
}
