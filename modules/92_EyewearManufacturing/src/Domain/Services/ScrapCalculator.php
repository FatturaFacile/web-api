<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Services;

use DateTimeImmutable;

/**
 * Physiological scrap and yield of the chained subcontracting stages, and the forecast of the lot ETA.
 */
final class ScrapCalculator
{
    /**
     * Pieces to start so that, after the expected scrap of every stage, at least the target quantity of good frames remains.
     *
     * @param  list<float>  $scrapPercents  expected scrap of every stage, in percent of the pieces entering it
     */
    public function startQuantity(int $target, array $scrapPercents): int
    {
        $yield = 1.0;

        foreach ($scrapPercents as $percent) {
            $yield *= 1 - min(99.0, max(0.0, $percent)) / 100;
        }

        return (int) ceil(round($target / $yield, 6));
    }

    public function scrapPercent(int $quantityIn, int $scrapQuantity): float
    {
        return $quantityIn <= 0 ? 0.0 : round($scrapQuantity * 100 / $quantityIn, 2);
    }

    /** Percentage points above the expected scrap, never negative. */
    public function variance(float $actualPercent, float $expectedPercent): float
    {
        return round(max(0.0, $actualPercent - $expectedPercent), 2);
    }

    public function isOverScrap(float $actualPercent, float $expectedPercent, float $alertPoints): bool
    {
        return $this->variance($actualPercent, $expectedPercent) > $alertPoints;
    }

    /**
     * @param  list<int>  $stageDays
     */
    public function eta(DateTimeImmutable $start, array $stageDays): DateTimeImmutable
    {
        return $start->modify('+'.array_sum($stageDays).' days');
    }
}
