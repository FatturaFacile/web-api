<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

use Modules\MultiEchelonInventory\Domain\ValueObjects\DemandProfile;

/**
 * Mean, standard deviation and coefficient of variation of a demand series. The deviation is the sample deviation (n - 1); a series of one
 * period has none. A series without demand (mu = 0) has CV 0 here: the classifier turns it into class Z, never a division by zero.
 */
final class DemandStatistics
{
    /**
     * @param  list<float|int>  $series  demand per period, zeros included
     */
    public static function profile(array $series): DemandProfile
    {
        $periods = count($series);

        if ($periods === 0) {
            return new DemandProfile(0.0, 0.0, 0.0, 1.0, 0, 0);
        }

        $sum = 0.0;
        $nonZero = 0;
        foreach ($series as $value) {
            $sum += (float) $value;
            $nonZero += $value > 0 ? 1 : 0;
        }

        $mean = $sum / $periods;
        $variance = 0.0;
        if ($periods > 1) {
            foreach ($series as $value) {
                $variance += ((float) $value - $mean) ** 2;
            }
            $variance /= ($periods - 1);
        }

        $stdDev = sqrt($variance);

        return new DemandProfile(
            mean: $mean,
            stdDev: $stdDev,
            coefficientOfVariation: $mean > 0.0 ? $stdDev / $mean : 0.0,
            zeroRatio: ($periods - $nonZero) / $periods,
            periods: $periods,
            nonZeroPeriods: $nonZero,
        );
    }

    /**
     * The same statistics of a series given sparsely: only the non-zero periods, plus the total number of periods (the rest are zeros).
     *
     * @param  list<float|int>  $nonZeroValues
     */
    public static function profileFromSparse(array $nonZeroValues, int $periods): DemandProfile
    {
        if ($periods <= 0) {
            return new DemandProfile(0.0, 0.0, 0.0, 1.0, 0, 0);
        }

        $sum = 0.0;
        $sumOfSquares = 0.0;
        $nonZero = 0;
        foreach ($nonZeroValues as $value) {
            if ($value > 0) {
                $sum += (float) $value;
                $sumOfSquares += (float) $value ** 2;
                $nonZero++;
            }
        }

        $nonZero = min($nonZero, $periods);
        $mean = $sum / $periods;
        $variance = $periods > 1 ? max(0.0, ($sumOfSquares - $periods * $mean ** 2) / ($periods - 1)) : 0.0;
        $stdDev = sqrt($variance);

        return new DemandProfile($mean, $stdDev, $mean > 0.0 ? $stdDev / $mean : 0.0, ($periods - $nonZero) / $periods, $periods, $nonZero);
    }
}
