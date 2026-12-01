<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Application\Commands\SaveMpsPlanningHorizonCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Domain\Services\BucketPlanner;
use Modules\MasterProductionSchedule\Domain\Services\TimeFenceClassifier;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;

/**
 * Creates or updates a planning horizon. Changing the window, the granularity, the anchor or the fences re-cuts the buckets of
 * its item schedules (quantities of surviving periods are kept) and recalculates the plan.
 */
final class SaveMpsPlanningHorizonHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly TimeFenceClassifier $classifier,
        private readonly BucketPlanner $planner,
        private readonly MpsRecalculator $recalculator,
    ) {}

    public function handle(SaveMpsPlanningHorizonCommand $command): MpsPlanningHorizon
    {
        $anchor = CarbonImmutable::parse($command->anchorDate)->startOfDay();
        $start = CarbonImmutable::parse($command->horizonStart)->startOfDay();
        $end = $command->horizonEnd !== null
            ? CarbonImmutable::parse($command->horizonEnd)->startOfDay()
            : $this->classifier->windowEnd($anchor, $command->frozenDays, $command->slushyDays, $command->liquidDays)->max($start);
        $this->planner->plan($start, $end, $command->granularity);

        $duplicate = MpsPlanningHorizon::query()->where('tenant_id', $command->tenantId)->where('code', $command->code)
            ->when($command->id !== null, static fn ($query) => $query->where('id', '!=', $command->id))->exists();
        if ($duplicate) {
            throw new MpsException('A planning horizon with this code already exists.');
        }

        return DB::transaction(function () use ($command, $anchor, $start, $end): MpsPlanningHorizon {
            $horizon = $command->id !== null
                ? $this->lookup->horizon($command->tenantId, $command->id)
                : new MpsPlanningHorizon(['tenant_id' => $command->tenantId]);

            $horizon->fill([
                'code' => $command->code,
                'name' => $command->name,
                'is_active' => $command->isActive,
                'horizon_start' => $start->toDateString(),
                'horizon_end' => $end->toDateString(),
                'anchor_date' => $anchor->toDateString(),
                'bucket_granularity' => $command->granularity,
                'frozen_time_fence_days' => $command->frozenDays,
                'slushy_time_fence_days' => $command->slushyDays,
                'liquid_time_fence_days' => $command->liquidDays,
                'net_demand_consumption_rule' => $command->rule,
                'consumption_backward_buckets' => $command->backwardBuckets,
                'consumption_forward_buckets' => $command->forwardBuckets,
                'working_calendar_id' => $command->workingCalendarId,
            ]);
            $wasExisting = $horizon->exists;
            $horizon->save();

            if ($wasExisting) {
                $this->recalculator->recalculate($horizon);
            }

            return $horizon->refresh();
        });
    }
}
