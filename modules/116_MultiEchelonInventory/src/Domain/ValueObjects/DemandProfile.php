<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\ValueObjects;

/**
 * Descriptive statistics of a demand series: mean (mu), sample standard deviation (sigma), coefficient of variation (CV = sigma / mu) and the
 * share of periods without demand.
 */
final readonly class DemandProfile
{
    public function __construct(
        public float $mean,
        public float $stdDev,
        public float $coefficientOfVariation,
        public float $zeroRatio,
        public int $periods,
        public int $nonZeroPeriods,
    ) {}
}
