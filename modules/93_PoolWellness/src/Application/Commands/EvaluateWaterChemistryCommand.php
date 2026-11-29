<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Commands;

/**
 * Evaluate a water sample: Langelier index, normative compliance, corrective actions and the exact dosing on the volume of the pool.
 */
final readonly class EvaluateWaterChemistryCommand
{
    /**
     * @param  array<string, mixed>  $readings
     * @param  list<string>  $treatments
     */
    public function __construct(
        public ?string $installationId,
        public ?float $volumeCubicMeters,
        public ?string $standardProfile,
        public ?string $disinfectionSystem,
        public array $readings,
        public array $treatments = [],
    ) {}
}
