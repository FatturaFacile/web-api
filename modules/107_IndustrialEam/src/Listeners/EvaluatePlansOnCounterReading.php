<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Listeners;

use Modules\IndustrialEam\Application\Commands\EvaluateCountersAndTriggerPreventiveMaintenanceCommand;
use Modules\IndustrialEam\Application\Commands\EvaluateCountersAndTriggerPreventiveMaintenanceHandler;
use Modules\IndustrialEam\Events\CountersRecorded;

/**
 * A new reading of the counters evaluates the preventive plans of the asset at once.
 */
final class EvaluatePlansOnCounterReading
{
    public function __construct(private readonly EvaluateCountersAndTriggerPreventiveMaintenanceHandler $handler) {}

    public function handle(CountersRecorded $event): void
    {
        $this->handler->handle(new EvaluateCountersAndTriggerPreventiveMaintenanceCommand(assetId: $event->assetId));
    }
}
