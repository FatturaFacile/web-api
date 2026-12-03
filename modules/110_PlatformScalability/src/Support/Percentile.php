<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use InvalidArgumentException;

/**
 * Nearest-rank percentile of a list of measurements.
 */
final class Percentile
{
    /**
     * @param  list<float|int>  $values
     */
    public static function of(array $values, float $percentile): float
    {
        if ($values === []) {
            throw new InvalidArgumentException('At least one measurement is required.');
        }

        sort($values);
        $rank = (int) ceil($percentile / 100 * count($values));

        return (float) $values[max(0, min(count($values) - 1, $rank - 1))];
    }
}
