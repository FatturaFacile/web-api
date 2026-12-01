<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Application\Commands\FreezeAndReleaseMpsToMrpCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsLineWriter;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;
use Modules\MasterProductionSchedule\Application\Services\MpsReleaseValidator;
use Modules\MasterProductionSchedule\Domain\Enums\MpsScheduleStatus;
use Modules\MasterProductionSchedule\Domain\Events\MpsEvent;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * Validates the plan, freezes the buckets that carry a confirmed receipt and writes them as MPS lines, the independent demand
 * MRP I and II (Mod 063) explodes through the BOMs into component requisitions and semi-finished production orders. All or
 * nothing. A bucket released earlier is refreshed; a released bucket whose receipt became zero loses its line.
 */
final class FreezeAndReleaseMpsToMrpHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly MpsReleaseValidator $validator,
        private readonly MpsRecalculator $recalculator,
        private readonly MpsLineWriter $lines,
        private readonly EventDispatcher $dispatcher,
    ) {}

    /**
     * @return array{released_buckets: int, released_quantity: float, released_items: int, validation: array<string, mixed>}
     */
    public function handle(FreezeAndReleaseMpsToMrpCommand $command): array
    {
        $horizon = $this->lookup->horizon($command->tenantId, $command->horizonId);

        return DB::transaction(function () use ($command, $horizon): array {
            // Release works on a fresh plan: a stale projection could hide a shortage.
            $this->recalculator->recalculate($horizon);
            $horizon->refresh();

            $validation = $this->validator->validate($horizon, $command->scheduleIds);
            if (! $validation['can_release']) {
                throw new MpsException('The plan cannot be released: '.implode(', ', $validation['blocking']).'.');
            }
            if ($validation['requires_acknowledgement'] && ! $command->acknowledgeWarnings) {
                throw new MpsException(sprintf('The plan has %d negative balance bucket(s) and %d capacity overload(s); acknowledge them to release.', count($validation['negative_pab']), count($validation['rccp_overloads'])));
            }

            $schedules = MpsItemSchedule::query()->where('mps_planning_horizon_id', $horizon->id)
                ->when($command->scheduleIds !== [], static fn ($query) => $query->whereIn('id', $command->scheduleIds))->get();

            $count = 0;
            $total = 0.0;
            foreach ($schedules as $schedule) {
                foreach (MpsTimeBucket::query()->where('mps_item_schedule_id', $schedule->id)->orderBy('bucket_index')->get() as $bucket) {
                    $quantity = (float) $bucket->confirmed_mps_receipt_qty;
                    if ($quantity > 0.0) {
                        $bucket->forceFill(['is_frozen' => true, 'released_at' => $bucket->released_at ?? now()])->save();
                        $this->lines->upsert($schedule, $bucket, $command->userId);
                        $count++;
                        $total += $quantity;
                    } elseif ($bucket->released_at !== null) {
                        $this->lines->remove($bucket);
                        $bucket->forceFill(['released_at' => null])->save();
                    }
                }
                $schedule->forceFill(['status' => MpsScheduleStatus::ReleasedToMrp])->save();
            }

            $horizon->forceFill(['released_at' => now()])->save();
            $this->dispatcher->publishAndDispatch(new MpsEvent(MpsEvent::ReleasedToMrp, 'mps_planning_horizon', (string) $horizon->id, [
                'tenant_id' => $command->tenantId, 'horizon_id' => $horizon->id, 'buckets' => $count, 'quantity' => round($total, 4), 'schedule_ids' => $schedules->pluck('id')->all(),
            ], $command->tenantId));

            return ['released_buckets' => $count, 'released_quantity' => round($total, 4), 'released_items' => $schedules->count(), 'validation' => $validation];
        });
    }
}
