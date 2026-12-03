<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Services\ReliabilityMath;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamPreventivePlan;
use Modules\IndustrialEam\Models\EamWorkOrder;

/**
 * The KPI cockpit: fleet availability, mean MTBF and MTTR, open breakdowns, overdue preventive plans, critical spares under their minimum, statutory
 * inspections coming due and the assets whose annual maintenance cost approaches their replacement value.
 */
final class DashboardService
{
    public function __construct(
        private readonly PlanService $plans,
        private readonly SpareService $spares,
        private readonly SafetyRegisterService $register,
        private readonly ReliabilityMath $math,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(): array
    {
        $assets = EamAsset::query()->where('status', '!=', AssetStatus::Decommissioned->value)->get();
        $open = array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isOpen()));

        $availability = $assets->whereNotNull('availability_percentage')->avg('availability_percentage');
        $mtbf = $assets->whereNotNull('mtbf_hours')->avg('mtbf_hours');
        $mttr = $assets->whereNotNull('mttr_minutes')->avg('mttr_minutes');

        $byStatus = array_fill_keys(AssetStatus::values(), 0);

        foreach ($assets as $asset) {
            $byStatus[$asset->status->value]++;
        }

        $workOrdersByStatus = array_fill_keys($open, 0);

        foreach (EamWorkOrder::query()->whereIn('status', $open)->selectRaw('status, COUNT(*) as total')->groupBy('status')->get() as $row) {
            $workOrdersByStatus[(string) $row->getRawOriginal('status')] = (int) $row->getAttribute('total');
        }

        $overdue = EamPreventivePlan::query()->with('asset:id,asset_code,name,running_hours_counter,cycles_stroke_counter,iot_metrics_json')->where('is_active', true)->get()
            ->filter(fn (EamPreventivePlan $plan): bool => $this->plans->isOverdue($plan))->count();

        $threshold = (float) config('eam.cost_ratio_alert_percentage', 30.0);
        $alerts = $assets->filter(static fn (EamAsset $asset): bool => $asset->annual_cost_ratio_percentage !== null && $asset->annual_cost_ratio_percentage >= $threshold)
            ->sortByDesc('annual_cost_ratio_percentage')
            ->map(static fn (EamAsset $asset): array => [
                'asset_id' => (string) $asset->id,
                'asset_code' => $asset->asset_code,
                'name' => $asset->name,
                'ratio_percentage' => (float) $asset->annual_cost_ratio_percentage,
                'replacement_value' => $asset->replacement_value,
                'annual_cost' => round((float) $asset->annual_cost_ratio_percentage * $asset->replacement_value / 100, 2),
            ])
            ->values()->all();

        $breakdowns = EamWorkOrder::query()->with('asset:id,asset_code,name')->where('maintenance_type', MaintenanceType::CorrectiveBreakdown->value)
            ->orderByDesc('machine_stopped_at')->limit(10)->get()
            ->map(function (EamWorkOrder $order): array {
                $running = $order->machine_stopped_at === null ? 0 : ($order->machine_restarted_at !== null || $order->status->isFinal() || $order->status === WorkOrderStatus::Completed
                    ? $order->actual_downtime_minutes
                    : $this->math->downtimeMinutes($order->machine_stopped_at, now()));

                return [
                    'id' => (string) $order->id,
                    'work_order_number' => $order->work_order_number,
                    'asset_code' => $order->asset?->asset_code,
                    'asset_name' => $order->asset?->name,
                    'machine_stopped_at' => $order->machine_stopped_at?->toIso8601String(),
                    'running_downtime_minutes' => $running,
                    'status' => $order->status->value,
                ];
            })->all();

        return [
            'fleet_availability_percentage' => round((float) ($availability ?? 100.0), 3),
            'mean_mtbf_hours' => round((float) ($mtbf ?? 0.0), 2),
            'mean_mttr_minutes' => round((float) ($mttr ?? 0.0), 2),
            'open_breakdowns' => EamWorkOrder::query()->where('maintenance_type', MaintenanceType::CorrectiveBreakdown->value)->whereIn('status', $open)->count(),
            'overdue_preventive_plans' => $overdue,
            'critical_spares_below_min' => count($this->spares->alerts()),
            'assets_total' => $assets->count(),
            'assets_by_status' => $byStatus,
            'open_work_orders_by_status' => $workOrdersByStatus,
            'due_inspections_30d' => $this->register->due(null, 30)->filter(static fn ($schedule): bool => $schedule->getAttribute('due_status') !== 'ok')->count(),
            'cost_ratio_alerts' => $alerts,
            'recent_breakdowns' => $breakdowns,
        ];
    }
}
