<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Domain\Contracts\WorkingCalendarPort;
use Modules\MasterProductionSchedule\Domain\Services\BucketPlanner;
use Modules\MasterProductionSchedule\Domain\Services\TimeFenceClassifier;
use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * Keeps the time buckets of an item schedule in line with its horizon: one bucket per period, with its working days and time
 * fence zone. A bucket whose period survives a change of the horizon keeps its quantities; the buckets of periods that no
 * longer exist are removed and new periods start empty. Buckets already released to MRP are never removed.
 */
final class MpsBucketBuilder
{
    public function __construct(
        private readonly BucketPlanner $planner,
        private readonly TimeFenceClassifier $classifier,
        private readonly WorkingCalendarPort $calendar,
    ) {}

    /**
     * @return list<BucketPeriod>
     */
    public function periods(MpsPlanningHorizon $horizon): array
    {
        return $this->planner->plan(CarbonImmutable::parse($horizon->horizon_start), CarbonImmutable::parse($horizon->horizon_end), $horizon->bucket_granularity);
    }

    /**
     * @return array<int, int> working days per bucket index
     */
    public function workingDays(MpsPlanningHorizon $horizon): array
    {
        return $this->calendar->workingDays((string) $horizon->tenant_id, $horizon->working_calendar_id, $this->periods($horizon));
    }

    /**
     * Creates, re-indexes and removes the buckets of the schedule so that they partition the horizon.
     *
     * @return list<MpsTimeBucket> in bucket order
     */
    public function sync(MpsItemSchedule $schedule, MpsPlanningHorizon $horizon): array
    {
        $periods = $this->periods($horizon);
        $days = $this->calendar->workingDays((string) $horizon->tenant_id, $horizon->working_calendar_id, $periods);

        return DB::transaction(function () use ($schedule, $horizon, $periods, $days): array {
            $existing = MpsTimeBucket::query()->where('mps_item_schedule_id', $schedule->id)->get()->keyBy(
                static fn (MpsTimeBucket $bucket): string => $bucket->period_start->toDateString().'|'.$bucket->period_end->toDateString(),
            );

            // Hard delete: the unique (schedule, period start) index also covers soft-deleted rows.
            $wanted = array_map(static fn (BucketPeriod $period): string => $period->start->toDateString().'|'.$period->end->toDateString(), $periods);
            foreach ($existing as $key => $stale) {
                if (! in_array($key, $wanted, true) && $stale->released_at === null) {
                    $stale->forceDelete();
                    $existing->forget($key);
                }
            }

            $buckets = [];
            foreach ($periods as $period) {
                $key = $period->start->toDateString().'|'.$period->end->toDateString();
                $zone = $this->classifier->classify(CarbonImmutable::parse($horizon->anchor_date), $period->start, $horizon->frozen_time_fence_days, $horizon->slushy_time_fence_days);

                /** @var MpsTimeBucket $bucket */
                $bucket = $existing->pull($key) ?? new MpsTimeBucket(['tenant_id' => $schedule->tenant_id, 'mps_item_schedule_id' => $schedule->id]);
                $bucket->fill([
                    'mps_planning_horizon_id' => $horizon->id,
                    'bucket_index' => $period->index,
                    'period_start' => $period->start->toDateString(),
                    'period_end' => $period->end->toDateString(),
                    'working_days_count' => $days[$period->index] ?? 0,
                    'time_fence_zone' => $zone,
                    'is_frozen' => $zone->value === 'Frozen' || $bucket->is_manually_locked || $bucket->released_at !== null,
                ])->save();
                $buckets[] = $bucket;
            }

            return $buckets;
        });
    }
}
