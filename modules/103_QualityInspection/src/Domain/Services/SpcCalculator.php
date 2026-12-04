<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Services;

/**
 * Statistical process control on subgroups (one subgroup = the measurements of one inspection): X-bar / R chart limits, standard
 * deviation, Cp and Cpk. Control limits come from the average range (A2, D3, D4 of ASTM E2587); the capability indices use the
 * overall sample standard deviation of every measurement (Pp / Ppk style, conservative) and are null below two values.
 */
final class SpcCalculator
{
    /** @var array<int, array{A2: float, D3: float, D4: float}> Control chart constants by subgroup size. */
    private const array Constants = [
        2 => ['A2' => 1.880, 'D3' => 0.0, 'D4' => 3.267],
        3 => ['A2' => 1.023, 'D3' => 0.0, 'D4' => 2.574],
        4 => ['A2' => 0.729, 'D3' => 0.0, 'D4' => 2.282],
        5 => ['A2' => 0.577, 'D3' => 0.0, 'D4' => 2.114],
        6 => ['A2' => 0.483, 'D3' => 0.0, 'D4' => 2.004],
        7 => ['A2' => 0.419, 'D3' => 0.076, 'D4' => 1.924],
        8 => ['A2' => 0.373, 'D3' => 0.136, 'D4' => 1.864],
        9 => ['A2' => 0.337, 'D3' => 0.184, 'D4' => 1.816],
        10 => ['A2' => 0.308, 'D3' => 0.223, 'D4' => 1.777],
    ];

    /**
     * @param  list<array{key: string, values: list<float>}>  $subgroups  chronological subgroups
     * @return array{
     *     points: list<array{key: string, n: int, mean: float, range: float, out_of_control: bool, out_of_spec: bool}>,
     *     center_line: float|null, ucl: float|null, lcl: float|null, range_center: float|null, range_ucl: float|null, range_lcl: float|null,
     *     sigma: float|null, mean: float|null, cp: float|null, cpk: float|null, out_of_spec_pct: float, sample_count: int, subgroup_count: int
     * }
     */
    public static function analyse(array $subgroups, ?float $lsl, ?float $usl): array
    {
        $points = [];
        $all = [];

        foreach ($subgroups as $group) {
            $values = $group['values'];

            if ($values === []) {
                continue;
            }

            $all = array_merge($all, $values);
            $points[] = [
                'key' => $group['key'],
                'n' => count($values),
                'mean' => array_sum($values) / count($values),
                'range' => max($values) - min($values),
                'out_of_control' => false,
                'out_of_spec' => false,
            ];
        }

        $count = count($all);
        $mean = $count > 0 ? array_sum($all) / $count : null;
        $sigma = self::sigma($all, $mean);
        [$grandMean, $rangeBar, $ucl, $lcl, $rangeUcl, $rangeLcl] = self::controlLimits($points);

        $outOfSpec = 0;

        foreach ($all as $value) {
            if (! ToleranceEvaluator::withinTolerance($value, $lsl, $usl)) {
                $outOfSpec++;
            }
        }

        foreach ($points as $index => $point) {
            $points[$index]['out_of_control'] = $ucl !== null && $lcl !== null && ($point['mean'] > $ucl || $point['mean'] < $lcl);
            $points[$index]['out_of_spec'] = ! ToleranceEvaluator::withinTolerance($point['mean'], $lsl, $usl);
        }

        [$cp, $cpk] = [null, null];

        if ($sigma !== null && $sigma > 0.0 && $mean !== null) {
            $cp = $lsl !== null && $usl !== null ? ($usl - $lsl) / (6 * $sigma) : null;
            $upper = $usl !== null ? ($usl - $mean) / (3 * $sigma) : null;
            $lower = $lsl !== null ? ($mean - $lsl) / (3 * $sigma) : null;
            $candidates = array_filter([$upper, $lower], static fn (?float $value): bool => $value !== null);
            $cpk = $candidates === [] ? null : min($candidates);
        }

        return [
            'points' => $points,
            'center_line' => self::r($grandMean),
            'ucl' => self::r($ucl),
            'lcl' => self::r($lcl),
            'range_center' => self::r($rangeBar),
            'range_ucl' => self::r($rangeUcl),
            'range_lcl' => self::r($rangeLcl),
            'sigma' => self::r($sigma),
            'mean' => self::r($mean),
            'cp' => self::r($cp, 3),
            'cpk' => self::r($cpk, 3),
            'out_of_spec_pct' => $count === 0 ? 0.0 : round($outOfSpec / $count * 100, 2),
            'sample_count' => $count,
            'subgroup_count' => count($points),
        ];
    }

    /**
     * @param  list<float>  $values
     */
    private static function sigma(array $values, ?float $mean): ?float
    {
        return $mean === null || count($values) < 2 ? null : self::standardDeviation($values, $mean);
    }

    /**
     * Grand mean, average range and the X-bar and R chart limits (the limits need subgroups of at least two values).
     *
     * @param  list<array{key: string, n: int, mean: float, range: float, out_of_control: bool, out_of_spec: bool}>  $points
     * @return array{0: float|null, 1: float|null, 2: float|null, 3: float|null, 4: float|null, 5: float|null}
     */
    private static function controlLimits(array $points): array
    {
        if ($points === []) {
            return [null, null, null, null, null, null];
        }

        $grandMean = array_sum(array_column($points, 'mean')) / count($points);
        $rangeBar = array_sum(array_column($points, 'range')) / count($points);
        $size = (int) round(array_sum(array_column($points, 'n')) / count($points));

        if ($size < 2) {
            return [$grandMean, $rangeBar, null, null, null, null];
        }

        $constants = self::Constants[min(10, $size)];

        return [
            $grandMean,
            $rangeBar,
            $grandMean + $constants['A2'] * $rangeBar,
            $grandMean - $constants['A2'] * $rangeBar,
            $constants['D4'] * $rangeBar,
            $constants['D3'] * $rangeBar,
        ];
    }

    /**
     * @param  list<float>  $values
     */
    private static function standardDeviation(array $values, float $mean): float
    {
        $sum = 0.0;

        foreach ($values as $value) {
            $sum += ($value - $mean) ** 2;
        }

        return sqrt($sum / (count($values) - 1));
    }

    private static function r(?float $value, int $precision = 5): ?float
    {
        return $value === null ? null : round($value, $precision);
    }
}
