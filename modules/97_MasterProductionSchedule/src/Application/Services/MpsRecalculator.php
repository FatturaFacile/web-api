<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Domain\Contracts\CapacityPort;
use Modules\MasterProductionSchedule\Domain\Enums\TimeFenceZone;
use Modules\MasterProductionSchedule\Domain\Services\ForecastNettingEngine;
use Modules\MasterProductionSchedule\Domain\Services\MpsProjectionCalculator;
use Modules\MasterProductionSchedule\Domain\Services\RccpCalculator;
use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketInput;
use Modules\MasterProductionSchedule\Domain\ValueObjects\WorkCenterLoad;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsRccpLoad;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * The planning run of one horizon: refreshes the buckets (periods, working days, time fence zones), nets the forecast against
 * the firm orders, projects the balance and the ATP with the lot sizing policy, keeps the confirmed quantities of frozen
 * buckets and of buckets the planner edited, and rebuilds the rough-cut capacity load of the critical work centres.
 *
 * The forecast of a frozen bucket is ignored unless the planner entered it by hand: inside the frozen fence only the firm
 * orders and the management overrides count.
 */
final class MpsRecalculator
{
    public function __construct(
        private readonly MpsBucketBuilder $builder,
        private readonly ForecastNettingEngine $netting,
        private readonly MpsProjectionCalculator $projection,
        private readonly RccpCalculator $rccp,
        private readonly CapacityPort $capacity,
    ) {}

    /**
     * @return array{schedules: int, buckets: int, negative_pab_buckets: int, below_safety_buckets: int, overloaded_buckets: int}
     */
    public function recalculate(MpsPlanningHorizon $horizon): array
    {
        return DB::transaction(function () use ($horizon): array {
            $schedules = MpsItemSchedule::query()->where('mps_planning_horizon_id', $horizon->id)->orderBy('created_at')->get();
            $receipts = [];
            $negative = 0;
            $belowSafety = 0;
            $bucketCount = 0;

            foreach ($schedules as $schedule) {
                $buckets = $this->builder->sync($schedule, $horizon);
                $bucketCount += count($buckets);
                $projections = $this->projectSchedule($schedule, $horizon, $buckets);

                foreach ($buckets as $index => $bucket) {
                    $result = $projections[$index];
                    $bucket->forceFill([
                        'suggested_mps_receipt_qty' => $result['suggested'],
                        'confirmed_mps_receipt_qty' => $result['confirmed'],
                        'projected_available_balance_pab' => $result['pab'],
                        'available_to_promise_atp' => $result['atp'],
                        'consumed_forecast_qty' => $result['consumed'],
                        'net_demand_qty' => $result['net'],
                    ])->save();

                    $receipts[] = ['bucket' => $bucket->bucket_index, 'item' => $schedule->mfg_item_id, 'quantity' => $result['receipt']];
                    $negative += $result['pab'] < 0 ? 1 : 0;
                    $belowSafety += $result['pab'] < (float) $schedule->safety_stock_qty ? 1 : 0;
                }
            }

            $loads = $this->rebuildRccp($horizon, $schedules->pluck('mfg_item_id')->unique()->values()->all(), $receipts);
            $horizon->forceFill(['last_recalculated_at' => now()])->save();

            return [
                'schedules' => $schedules->count(),
                'buckets' => $bucketCount,
                'negative_pab_buckets' => $negative,
                'below_safety_buckets' => $belowSafety,
                'overloaded_buckets' => count(array_filter($loads, static fn (WorkCenterLoad $load): bool => $load->overloaded)),
            ];
        });
    }

    /**
     * @param  list<MpsTimeBucket>  $buckets
     * @return list<array{suggested: float, confirmed: float|null, pab: float, atp: float|null, consumed: float, net: float, receipt: float}>
     */
    private function projectSchedule(MpsItemSchedule $schedule, MpsPlanningHorizon $horizon, array $buckets): array
    {
        $forecast = [];
        $firm = [];
        foreach ($buckets as $bucket) {
            $ignored = $bucket->time_fence_zone === TimeFenceZone::Frozen && ! $bucket->forecast_is_manual;
            $forecast[] = $ignored ? 0.0 : (float) $bucket->forecast_demand_qty;
            $firm[] = (float) $bucket->firm_sales_order_qty;
        }

        $netted = $this->netting->net($forecast, $firm, $schedule->effectiveRule($horizon), $horizon->consumption_backward_buckets, $horizon->consumption_forward_buckets);
        $inputs = [];
        foreach ($buckets as $index => $bucket) {
            $inputs[] = new BucketInput(
                $netted[$index]['net'],
                $firm[$index],
                $bucket->is_frozen,
                $bucket->confirmed_mps_receipt_qty === null ? null : (float) $bucket->confirmed_mps_receipt_qty,
                $bucket->confirmed_is_manual,
            );
        }

        $result = [];
        foreach ($this->projection->project($inputs, $schedule->parameters()) as $index => $projected) {
            $result[] = [
                'suggested' => $projected->suggested,
                'confirmed' => $projected->confirmed,
                'pab' => $projected->pab,
                'atp' => $projected->atp,
                'consumed' => $netted[$index]['consumed'],
                'net' => $netted[$index]['net'],
                'receipt' => $projected->receipt,
            ];
        }

        return $result;
    }

    /**
     * Replaces the RCCP rows of the horizon.
     *
     * @param  list<string>  $itemIds
     * @param  list<array{bucket: int, item: string, quantity: float}>  $receipts
     * @return list<WorkCenterLoad>
     */
    private function rebuildRccp(MpsPlanningHorizon $horizon, array $itemIds, array $receipts): array
    {
        MpsRccpLoad::query()->where('mps_planning_horizon_id', $horizon->id)->forceDelete();

        $tenantId = (string) $horizon->tenant_id;
        $routings = $this->capacity->routingLoads($tenantId, $itemIds);
        $workCenterIds = [];
        foreach ($routings as $loads) {
            foreach ($loads as $load) {
                $workCenterIds[$load->workCenterId] = true;
            }
        }
        if ($workCenterIds === []) {
            return [];
        }

        $periods = $this->builder->periods($horizon);
        $available = $this->capacity->availableHours($tenantId, array_map('strval', array_keys($workCenterIds)), $periods, $horizon->working_calendar_id);
        $hours = array_map(static fn (array $entry): array => $entry['hours'], $available);
        $loads = $this->rccp->calculate($receipts, $routings, $hours);

        $byIndex = [];
        foreach ($periods as $period) {
            $byIndex[$period->index] = $period;
        }
        foreach ($loads as $load) {
            $period = $byIndex[$load->bucketIndex] ?? null;
            if ($period === null) {
                continue;
            }
            MpsRccpLoad::query()->create([
                'tenant_id' => $tenantId,
                'mps_planning_horizon_id' => $horizon->id,
                'work_center_id' => $load->workCenterId,
                'work_center_name' => $available[$load->workCenterId]['name'] ?? $load->workCenterId,
                'period_start' => $period->start->toDateString(),
                'period_end' => $period->end->toDateString(),
                'available_hours' => $load->availableHours,
                'required_hours' => $load->requiredHours,
                'load_pct' => $load->loadPct,
                'is_overloaded' => $load->overloaded,
            ]);
        }

        return $loads;
    }
}
