<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Services\ReliabilityMath;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamWorkOrder;

/**
 * Reliability KPIs of an asset from its closed corrective breakdowns (MTBF, MTTR, availability) and the maintenance cost of the last twelve months against the
 * replacement value; the results are stored on the asset when a work order is closed.
 */
final class EamKpiCalculatorService
{
    public function __construct(private readonly ReliabilityMath $math) {}

    /**
     * Recomputes and stores the KPIs of the asset.
     *
     * @return array{mtbf_hours: float, mttr_minutes: float, availability_percentage: float, breakdown_count: int, total_downtime_minutes: int, annual_cost: float, annual_cost_ratio_percentage: float|null, replacement_value: float, cost_breakdown: array{parts: float, labor: float, vendor: float}}
     */
    public function recalculate(EamAsset $asset): array
    {
        $kpis = $this->compute($asset);

        $asset->forceFill([
            'mtbf_hours' => $kpis['mtbf_hours'],
            'mttr_minutes' => $kpis['mttr_minutes'],
            'availability_percentage' => $kpis['availability_percentage'],
            'annual_cost_ratio_percentage' => $kpis['annual_cost_ratio_percentage'],
        ])->save();

        return $kpis;
    }

    /**
     * @return array{mtbf_hours: float, mttr_minutes: float, availability_percentage: float, breakdown_count: int, total_downtime_minutes: int, annual_cost: float, annual_cost_ratio_percentage: float|null, replacement_value: float, cost_breakdown: array{parts: float, labor: float, vendor: float}}
     */
    public function compute(EamAsset $asset): array
    {
        $closed = [WorkOrderStatus::Completed->value, WorkOrderStatus::VerifiedClosed->value];

        $breakdowns = EamWorkOrder::query()
            ->where('asset_id', $asset->id)
            ->where('maintenance_type', MaintenanceType::CorrectiveBreakdown->value)
            ->whereIn('status', $closed);

        $count = (clone $breakdowns)->count();
        $downtime = (int) (clone $breakdowns)->sum('actual_downtime_minutes');
        $metrics = $this->math->metrics($this->operatingHours($asset), $count, (float) $downtime);

        $since = CarbonImmutable::now()->subMonths(12);
        $costs = EamWorkOrder::query()
            ->where('asset_id', $asset->id)
            ->whereIn('status', $closed)
            ->where(static fn (Builder $query) => $query->where('completed_at', '>=', $since)->orWhereNull('completed_at'))
            ->selectRaw('COALESCE(SUM(spare_parts_total_cost), 0) as parts, COALESCE(SUM(internal_labor_cost), 0) as labor, COALESCE(SUM(external_vendor_cost), 0) as vendor')
            ->first();

        $parts = round((float) ($costs?->getAttribute('parts') ?? 0), 2);
        $labor = round((float) ($costs?->getAttribute('labor') ?? 0), 2);
        $vendor = round((float) ($costs?->getAttribute('vendor') ?? 0), 2);
        $annual = round($parts + $labor + $vendor, 2);

        return $metrics + [
            'breakdown_count' => $count,
            'total_downtime_minutes' => $downtime,
            'annual_cost' => $annual,
            'annual_cost_ratio_percentage' => $this->math->costRatio($annual, $asset->replacement_value),
            'replacement_value' => $asset->replacement_value,
            'cost_breakdown' => ['parts' => $parts, 'labor' => $labor, 'vendor' => $vendor],
        ];
    }

    /**
     * Total operating time in hours: the running hours counter, or the calendar hours since commissioning (or registration) when no counter is kept.
     */
    private function operatingHours(EamAsset $asset): float
    {
        if ($asset->running_hours_counter > 0) {
            return $asset->running_hours_counter;
        }

        $start = $asset->commissioning_date ?? $asset->created_at;

        return $start === null ? 0.0 : max(0.0, round(CarbonImmutable::parse($start)->startOfDay()->diffInSeconds(CarbonImmutable::now(), true) / 3600, 2));
    }
}
