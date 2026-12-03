<?php

declare(strict_types=1);

namespace Modules\Cmms\Listeners;

use Modules\Cmms\Application\Services\PlanEvaluator;
use Modules\Cmms\Events\MeterReadingRecorded;

/**
 * A new meter reading may take a usage or hybrid plan over its threshold: the preventive work order is generated at once, not at the next scheduled run.
 */
final class EvaluatePlansOnMeterReading
{
    public function __construct(private readonly PlanEvaluator $evaluator) {}

    public function handle(MeterReadingRecorded $event): void
    {
        $this->evaluator->evaluateForAsset($event->assetId);
    }
}
