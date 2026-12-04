<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

use Modules\MultiEchelonInventory\Domain\Enums\AbcClass;
use Modules\MultiEchelonInventory\Domain\Enums\XyzClass;
use Modules\MultiEchelonInventory\Domain\ValueObjects\DemandProfile;

/**
 * The two dimensions of the 9-quadrant matrix.
 *
 * ABC (Pareto): the items are ranked by the metric (descending, ties broken by key so the order is stable) and the cumulative share of the
 * total is computed. Class A is the first A % of the total, class B the next B %, class C the rest. Items without movement (metric <= 0) are
 * always C. Items with the same metric get one class, the one of the end of their group, so equal items are never split. A group that would
 * not be A only because it crosses the A share, while no item is A yet, is A (a single dominant item).
 *
 * XYZ (variability): X = CV <= X threshold (regular), Y = CV <= Y threshold (seasonal / oscillating), Z = above, or a series with no demand,
 * or one in which the share of empty periods reaches the intermittence threshold (erratic / intermittent, forecast with Croston).
 */
final class AbcXyzClassifier
{
    /**
     * @param  array<string, float|int>  $metrics  ranking metric per key
     * @return array<string, array{class: AbcClass, rank: int, cumulative_share_pct: float, metric: float}>
     */
    public static function classifyAbc(array $metrics, float $aPct = 80.0, float $bPct = 15.0): array
    {
        $entries = [];
        $total = 0.0;
        foreach ($metrics as $key => $metric) {
            $value = max(0.0, (float) $metric);
            $entries[] = ['key' => (string) $key, 'metric' => $value];
            $total += $value;
        }

        usort($entries, static fn (array $left, array $right): int => $right['metric'] <=> $left['metric'] ?: strcmp($left['key'], $right['key']));

        $aLimit = $aPct;
        $bLimit = $aPct + $bPct;
        $result = [];
        $running = 0.0;
        $hasA = false;
        $count = count($entries);
        $index = 0;
        $rank = 0;

        while ($index < $count) {
            $end = $index;
            while ($end + 1 < $count && abs($entries[$end + 1]['metric'] - $entries[$index]['metric']) < 1e-9) {
                $end++;
            }

            $groupMetric = $entries[$index]['metric'];
            $running += $groupMetric * ($end - $index + 1);
            $share = $total > 0.0 ? $running / $total * 100.0 : 100.0;

            $class = match (true) {
                $groupMetric <= 0.0 => AbcClass::C,
                $share <= $aLimit + 1e-9 => AbcClass::A,
                $share <= $bLimit + 1e-9 => AbcClass::B,
                default => AbcClass::C,
            };

            if ($class !== AbcClass::A && $groupMetric > 0.0 && ! $hasA) {
                $class = AbcClass::A;
            }
            $hasA = $hasA || $class === AbcClass::A;

            for ($position = $index; $position <= $end; $position++) {
                $result[$entries[$position]['key']] = [
                    'class' => $class,
                    'rank' => ++$rank,
                    'cumulative_share_pct' => round($share, 4),
                    'metric' => $entries[$position]['metric'],
                ];
            }

            $index = $end + 1;
        }

        return $result;
    }

    public static function classifyXyz(DemandProfile $profile, float $xMaxCv = 0.5, float $yMaxCv = 1.0, float $intermittentZeroRatio = 0.6): XyzClass
    {
        if ($profile->mean <= 0.0 || self::isIntermittent($profile, $intermittentZeroRatio)) {
            return XyzClass::Z;
        }

        return match (true) {
            $profile->coefficientOfVariation <= $xMaxCv => XyzClass::X,
            $profile->coefficientOfVariation <= $yMaxCv => XyzClass::Y,
            default => XyzClass::Z,
        };
    }

    /**
     * Intermittent: demand occurs, but in so few periods that the empty ones reach the threshold.
     */
    public static function isIntermittent(DemandProfile $profile, float $intermittentZeroRatio = 0.6): bool
    {
        return $profile->nonZeroPeriods > 0 && $profile->zeroRatio >= $intermittentZeroRatio;
    }

    public static function quadrant(AbcClass $abc, XyzClass $xyz): string
    {
        return $abc->value.$xyz->value;
    }

    /**
     * The nine quadrants in matrix order (AX, AY, AZ, BX, ...).
     *
     * @return list<string>
     */
    public static function quadrants(): array
    {
        $quadrants = [];
        foreach (AbcClass::cases() as $abc) {
            foreach (XyzClass::cases() as $xyz) {
                $quadrants[] = self::quadrant($abc, $xyz);
            }
        }

        return $quadrants;
    }
}
