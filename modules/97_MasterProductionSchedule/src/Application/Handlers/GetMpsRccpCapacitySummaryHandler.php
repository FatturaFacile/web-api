<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Modules\MasterProductionSchedule\Application\Queries\GetMpsRccpCapacitySummaryQuery;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsRccpLoad;

/**
 * The rough-cut capacity series of a horizon: per critical work centre the available hours, the required hours and the load
 * percentage of every bucket, and how many buckets are above 100 %.
 */
final class GetMpsRccpCapacitySummaryHandler
{
    public function __construct(private readonly MpsLookup $lookup) {}

    /**
     * @return array{work_centers: list<array{work_center_id: string, work_center_name: string, peak_load_pct: float, overloaded_buckets: int, buckets: list<array{period_start: string, period_end: string, available_hours: float, required_hours: float, load_pct: float, is_overloaded: bool}>}>, overloaded_buckets: int, generated_at: string|null}
     */
    public function handle(GetMpsRccpCapacitySummaryQuery $query): array
    {
        $horizon = $this->lookup->horizon($query->tenantId, $query->horizonId);
        $loads = MpsRccpLoad::query()->where('mps_planning_horizon_id', $horizon->id)->orderBy('work_center_name')->orderBy('period_start')->get();

        $centers = [];
        foreach ($loads->groupBy('work_center_id') as $workCenterId => $rows) {
            $buckets = $rows->map(static fn (MpsRccpLoad $load): array => [
                'period_start' => $load->period_start->toDateString(),
                'period_end' => $load->period_end->toDateString(),
                'available_hours' => (float) $load->available_hours,
                'required_hours' => (float) $load->required_hours,
                'load_pct' => (float) $load->load_pct,
                'is_overloaded' => $load->is_overloaded,
            ])->values()->all();

            $centers[] = [
                'work_center_id' => (string) $workCenterId,
                'work_center_name' => (string) $rows->first()->work_center_name,
                'peak_load_pct' => (float) max(array_column($buckets, 'load_pct')),
                'overloaded_buckets' => count(array_filter($buckets, static fn (array $bucket): bool => $bucket['is_overloaded'])),
                'buckets' => $buckets,
            ];
        }

        return [
            'work_centers' => $centers,
            'overloaded_buckets' => array_sum(array_column($centers, 'overloaded_buckets')),
            'generated_at' => $horizon->last_recalculated_at?->toIso8601String(),
        ];
    }
}
