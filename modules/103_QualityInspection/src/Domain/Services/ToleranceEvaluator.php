<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Services;

/**
 * Pure tolerance logic of a quantitative check: LSL <= value <= USL (a missing limit is open on that side).
 */
final class ToleranceEvaluator
{
    /**
     * @return bool true when the value lies inside the tolerance band (limits included)
     */
    public static function withinTolerance(float $value, ?float $lsl, ?float $usl): bool
    {
        if ($lsl !== null && $value < $lsl - 1e-12) {
            return false;
        }

        return $usl === null || $value <= $usl + 1e-12;
    }

    /**
     * Position of a value in the band for the gauge of the UI: 0 at LSL, 100 at USL (outside the band below 0 / above 100).
     */
    public static function bandPosition(float $value, ?float $lsl, ?float $usl): ?float
    {
        if ($lsl === null || $usl === null || $usl <= $lsl) {
            return null;
        }

        return round(($value - $lsl) / ($usl - $lsl) * 100, 2);
    }
}
