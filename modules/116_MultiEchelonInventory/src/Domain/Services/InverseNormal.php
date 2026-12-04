<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

use InvalidArgumentException;

/**
 * The inverse of the standard normal cumulative distribution, Phi^-1(p), in plain PHP (no extension): Peter Acklam's rational approximation,
 * relative error below 1.15e-9 over the whole range. The service level of a quadrant becomes its z-score here.
 */
final class InverseNormal
{
    /** @var list<float> */
    private const array A = [-3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00];

    /** @var list<float> */
    private const array B = [-5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01];

    /** @var list<float> */
    private const array C = [-7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00];

    /** @var list<float> */
    private const array D = [7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00];

    private const float LOW = 0.02425;

    /**
     * @param  float  $probability  strictly between 0 and 1 (a service level of 95 % is 0.95)
     */
    public static function quantile(float $probability): float
    {
        if ($probability <= 0.0 || $probability >= 1.0) {
            throw new InvalidArgumentException('The probability must be strictly between 0 and 1.');
        }

        if ($probability < self::LOW) {
            return self::tail(sqrt(-2.0 * log($probability)));
        }

        if ($probability > 1.0 - self::LOW) {
            return -self::tail(sqrt(-2.0 * log(1.0 - $probability)));
        }

        $q = $probability - 0.5;
        $r = $q * $q;

        return (((((self::A[0] * $r + self::A[1]) * $r + self::A[2]) * $r + self::A[3]) * $r + self::A[4]) * $r + self::A[5]) * $q
            / (((((self::B[0] * $r + self::B[1]) * $r + self::B[2]) * $r + self::B[3]) * $r + self::B[4]) * $r + 1.0);
    }

    /**
     * The z-score of a service level given in percent (clamped to 0.01 - 99.9999 so the extremes stay finite).
     */
    public static function zScoreForServiceLevel(float $serviceLevelPct): float
    {
        return self::quantile(min(max($serviceLevelPct, 0.01), 99.9999) / 100.0);
    }

    private static function tail(float $q): float
    {
        return (((((self::C[0] * $q + self::C[1]) * $q + self::C[2]) * $q + self::C[3]) * $q + self::C[4]) * $q + self::C[5])
            / ((((self::D[0] * $q + self::D[1]) * $q + self::D[2]) * $q + self::D[3]) * $q + 1.0);
    }
}
