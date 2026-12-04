<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Services;

use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;
use Modules\JobCostAllocation\Domain\ValueObjects\ThreeLevelMargins;

/**
 * Margin ladder of a job order (full costing):
 *  1st margin = revenue - (direct materials + direct labour + subcontracting)
 *  2nd margin = 1st margin - (indirect labour + technical / industrial overhead)
 *  3rd margin = 2nd margin - general and administrative overhead.
 */
final class ThreeLevelMarginCalculator
{
    public function calculate(JobMarginFigures $figures): ThreeLevelMargins
    {
        $direct = bcadd(bcadd($figures->directMaterials, $figures->directLabor, 2), $figures->subcontracting, 2);
        $first = bcsub($figures->revenue, $direct, 2);
        $second = bcsub(bcsub($first, $figures->indirectLabor, 2), $figures->industrialOverhead, 2);
        $third = bcsub($second, $figures->generalAdmin, 2);

        return new ThreeLevelMargins(
            $figures,
            $direct,
            $first,
            $second,
            $third,
            $this->percentage($first, $figures->revenue),
            $this->percentage($second, $figures->revenue),
            $this->percentage($third, $figures->revenue),
        );
    }

    /**
     * Variance of an actual figure against its standard: amount (actual - standard) and percentage of the standard (null when the standard is zero).
     *
     * @return array{amount: numeric-string, percentage: numeric-string|null}
     */
    public function variance(string $standard, string $actual): array
    {
        $amount = bcsub($actual, $standard, 2);

        return ['amount' => $amount, 'percentage' => $this->percentage($amount, $standard)];
    }

    /** @return numeric-string|null */
    private function percentage(string $part, string $base): ?string
    {
        if (bccomp($base, '0', 2) === 0) {
            return null;
        }

        return bcdiv(bcmul($part, '100', 6), $base, 2);
    }
}
