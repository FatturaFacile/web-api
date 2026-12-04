<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Services;

/** Turns the raw driver bases of the active jobs into percentage weights (scale 6) that sum to exactly 100. */
final class DriverWeightNormalizer
{
    public function __construct(private readonly PennyAllocator $allocator = new PennyAllocator) {}

    /**
     * @param  array<string, numeric-string>  $bases  raw driver base per job (hours, euros, sqm, custom %)
     * @return array<string, numeric-string> percentage per job, summing to 100.000000
     */
    public function normalize(array $bases): array
    {
        return $this->allocator->allocate('100', $bases, 6);
    }

    /**
     * @param  array<string, numeric-string>  $weights
     */
    public function sumsToHundred(array $weights): bool
    {
        $sum = '0';

        foreach ($weights as $weight) {
            $sum = bcadd($sum, $weight, 6);
        }

        return bccomp($sum, '100', 6) === 0;
    }
}
