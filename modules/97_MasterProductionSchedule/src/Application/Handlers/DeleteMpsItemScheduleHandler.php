<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Application\Commands\DeleteMpsItemScheduleCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;
use Modules\MasterProductionSchedule\Domain\Enums\MpsScheduleStatus;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * Removes an item from a horizon with its buckets, then refreshes the capacity load. A schedule released to MRP stays: its
 * demand already feeds the material plan.
 */
final class DeleteMpsItemScheduleHandler
{
    public function __construct(private readonly MpsLookup $lookup, private readonly MpsRecalculator $recalculator) {}

    public function handle(DeleteMpsItemScheduleCommand $command): void
    {
        $schedule = $this->lookup->schedule($command->tenantId, $command->scheduleId);
        if ($schedule->status === MpsScheduleStatus::ReleasedToMrp) {
            throw new MpsException('An item schedule released to MRP cannot be removed.');
        }

        DB::transaction(function () use ($schedule, $command): void {
            MpsTimeBucket::query()->where('mps_item_schedule_id', $schedule->id)->forceDelete();
            $horizon = $this->lookup->horizon($command->tenantId, $schedule->mps_planning_horizon_id);
            $schedule->delete();
            $this->recalculator->recalculate($horizon);
        });
    }
}
