<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

use InvalidArgumentException;

/**
 * Croston's method for intermittent demand: the size of the non-zero demands (z) and the interval between them (p) are smoothed apart,
 * z_t = a*y_t + (1-a)*z_(t-1) and p_t = a*q_t + (1-a)*p_(t-1), updated only in the periods with demand (y_t > 0, q_t = periods since the
 * previous demand), and the demand rate per period is z_t / p_t. The first demand starts z, and the periods up to it start p.
 */
final class CrostonForecaster
{
    /**
     * @param  list<float|int>  $series  demand per period, zeros included, oldest first
     * @return array{size: float, interval: float, rate: float}
     */
    public static function forecast(array $series, float $alpha = 0.2): array
    {
        if ($alpha < 0.1 || $alpha > 0.3) {
            throw new InvalidArgumentException('The smoothing factor must be between 0.1 and 0.3.');
        }

        $size = null;
        $interval = null;
        $sinceLast = 1;

        foreach ($series as $demand) {
            if ($demand > 0) {
                $size = $size === null ? (float) $demand : $alpha * (float) $demand + (1.0 - $alpha) * $size;
                $interval = $interval === null ? (float) $sinceLast : $alpha * $sinceLast + (1.0 - $alpha) * $interval;
                $sinceLast = 1;

                continue;
            }

            $sinceLast++;
        }

        if ($size === null || $interval === null || $interval <= 0.0) {
            return ['size' => 0.0, 'interval' => 0.0, 'rate' => 0.0];
        }

        return ['size' => $size, 'interval' => $interval, 'rate' => $size / $interval];
    }
}
