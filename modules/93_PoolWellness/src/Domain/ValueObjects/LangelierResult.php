<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\ValueObjects;

use Modules\PoolWellness\Domain\Enums\WaterBalanceState;

/**
 * Outcome of the Langelier Saturation Index: LSI = pH - pHs, with the four factors of the saturation pH.
 */
final readonly class LangelierResult
{
    /**
     * @param  array{a: float, b: float, c: float, d: float}  $factors
     */
    public function __construct(
        public float $value,
        public float $phSaturation,
        public WaterBalanceState $state,
        public array $factors,
    ) {}

    /**
     * @return array{value: float, ph_saturation: float, state: string, factors: array{a: float, b: float, c: float, d: float}}
     */
    public function toArray(): array
    {
        return ['value' => $this->value, 'ph_saturation' => $this->phSaturation, 'state' => $this->state->value, 'factors' => $this->factors];
    }
}
