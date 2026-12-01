<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Enterprise\EventBus\Services\EventDispatcher;
use Modules\MasterProductionSchedule\Application\Commands\RecalculateMpsNettingAndPabCommand;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Application\Services\MpsRecalculator;
use Modules\MasterProductionSchedule\Domain\Events\MpsEvent;

/**
 * Recalculates a horizon and publishes the integration event.
 */
final class RecalculateMpsNettingAndPabHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly MpsRecalculator $recalculator,
        private readonly EventDispatcher $dispatcher,
    ) {}

    /**
     * @return array{schedules: int, buckets: int, negative_pab_buckets: int, below_safety_buckets: int, overloaded_buckets: int}
     */
    public function handle(RecalculateMpsNettingAndPabCommand $command): array
    {
        $horizon = $this->lookup->horizon($command->tenantId, $command->horizonId);
        $summary = $this->recalculator->recalculate($horizon);

        $this->dispatcher->publishAndDispatch(new MpsEvent(MpsEvent::Recalculated, 'mps_planning_horizon', (string) $horizon->id, ['tenant_id' => $command->tenantId, ...$summary], $command->tenantId));

        return $summary;
    }
}
