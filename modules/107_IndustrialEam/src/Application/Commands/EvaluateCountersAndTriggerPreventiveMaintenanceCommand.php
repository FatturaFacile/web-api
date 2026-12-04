<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Evaluates the active preventive plans (all of them, or those of one asset or one plan) against the date, the running hours, the production strokes and the
 * latest IoT metrics, and opens a work order for every plan that is due and has no open one.
 */
final readonly class EvaluateCountersAndTriggerPreventiveMaintenanceCommand
{
    public function __construct(public ?string $assetId = null, public ?string $planId = null, public ?CarbonImmutable $at = null) {}
}
