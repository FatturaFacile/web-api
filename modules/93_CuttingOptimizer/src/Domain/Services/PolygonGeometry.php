<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Services;

/**
 * Planar polygon helpers for the true-shape nesting (points are [x, y] pairs, the contour is implicitly closed).
 */
final class PolygonGeometry
{
    private const float EPS = 1.0e-7;

    /**
     * @param  list<array{0: float, 1: float}>  $points
     * @return list<array{0: float, 1: float}>
     */
    public static function rotate(array $points, float $degrees): array
    {
        $rad = deg2rad($degrees);
        $cos = cos($rad);
        $sin = sin($rad);

        return array_map(static fn (array $p): array => [$p[0] * $cos - $p[1] * $sin, $p[0] * $sin + $p[1] * $cos], $points);
    }

    /**
     * @param  list<array{0: float, 1: float}>  $points
     * @return array{0: float, 1: float, 2: float, 3: float} minX, minY, maxX, maxY
     */
    public static function bbox(array $points): array
    {
        $xs = array_column($points, 0);
        $ys = array_column($points, 1);

        return [min($xs), min($ys), max($xs), max($ys)];
    }

    /**
     * Shift the contour so that its bounding box starts at the origin.
     *
     * @param  list<array{0: float, 1: float}>  $points
     * @return list<array{0: float, 1: float}>
     */
    public static function normalize(array $points): array
    {
        [$minX, $minY] = self::bbox($points);

        return self::translate($points, -$minX, -$minY);
    }

    /**
     * @param  list<array{0: float, 1: float}>  $points
     * @return list<array{0: float, 1: float}>
     */
    public static function translate(array $points, float $dx, float $dy): array
    {
        return array_map(static fn (array $p): array => [$p[0] + $dx, $p[1] + $dy], $points);
    }

    /**
     * @param  list<array{0: float, 1: float}>  $points
     */
    public static function area(array $points): float
    {
        $sum = 0.0;
        $n = count($points);

        for ($i = 0; $i < $n; $i++) {
            $j = ($i + 1) % $n;
            $sum += $points[$i][0] * $points[$j][1] - $points[$j][0] * $points[$i][1];
        }

        return abs($sum) / 2;
    }

    /**
     * @return list<array{0: float, 1: float}>
     */
    public static function rectangle(float $x, float $y, float $w, float $h): array
    {
        return [[$x, $y], [$x + $w, $y], [$x + $w, $y + $h], [$x, $y + $h]];
    }

    /**
     * @param  list<array{0: float, 1: float}>  $polygon
     */
    public static function contains(array $polygon, float $x, float $y): bool
    {
        $inside = false;
        $n = count($polygon);

        for ($i = 0, $j = $n - 1; $i < $n; $j = $i++) {
            [$xi, $yi] = $polygon[$i];
            [$xj, $yj] = $polygon[$j];

            if ((($yi > $y) !== ($yj > $y)) && ($x < ($xj - $xi) * ($y - $yi) / (($yj - $yi) ?: self::EPS) + $xi)) {
                $inside = ! $inside;
            }
        }

        return $inside;
    }

    /**
     * @param  array{0: float, 1: float}  $a
     * @param  array{0: float, 1: float}  $b
     * @param  array{0: float, 1: float}  $c
     * @param  array{0: float, 1: float}  $d
     */
    public static function segmentsCross(array $a, array $b, array $c, array $d): bool
    {
        $d1 = self::orient($c, $d, $a);
        $d2 = self::orient($c, $d, $b);
        $d3 = self::orient($a, $b, $c);
        $d4 = self::orient($a, $b, $d);

        return (($d1 > self::EPS && $d2 < -self::EPS) || ($d1 < -self::EPS && $d2 > self::EPS))
            && (($d3 > self::EPS && $d4 < -self::EPS) || ($d3 < -self::EPS && $d4 > self::EPS));
    }

    /**
     * @param  array{0: float, 1: float}  $a
     * @param  array{0: float, 1: float}  $b
     * @param  array{0: float, 1: float}  $p
     */
    private static function orient(array $a, array $b, array $p): float
    {
        return ($b[0] - $a[0]) * ($p[1] - $a[1]) - ($b[1] - $a[1]) * ($p[0] - $a[0]);
    }

    /**
     * @param  array{0: float, 1: float}  $p
     * @param  array{0: float, 1: float}  $a
     * @param  array{0: float, 1: float}  $b
     */
    public static function pointSegmentDistance(array $p, array $a, array $b): float
    {
        $dx = $b[0] - $a[0];
        $dy = $b[1] - $a[1];
        $len = $dx * $dx + $dy * $dy;
        $t = $len <= 0 ? 0.0 : max(0.0, min(1.0, (($p[0] - $a[0]) * $dx + ($p[1] - $a[1]) * $dy) / $len));

        return hypot($p[0] - ($a[0] + $t * $dx), $p[1] - ($a[1] + $t * $dy));
    }

    /**
     * True when the two contours overlap or come closer than $spacing.
     *
     * @param  list<array{0: float, 1: float}>  $a
     * @param  list<array{0: float, 1: float}>  $b
     */
    public static function conflict(array $a, array $b, float $spacing): bool
    {
        [$ax0, $ay0, $ax1, $ay1] = self::bbox($a);
        [$bx0, $by0, $bx1, $by1] = self::bbox($b);

        if ($ax1 + $spacing <= $bx0 + self::EPS || $bx1 + $spacing <= $ax0 + self::EPS || $ay1 + $spacing <= $by0 + self::EPS || $by1 + $spacing <= $ay0 + self::EPS) {
            return false;
        }

        $na = count($a);
        $nb = count($b);

        for ($i = 0; $i < $na; $i++) {
            $a1 = $a[$i];
            $a2 = $a[($i + 1) % $na];

            for ($j = 0; $j < $nb; $j++) {
                if (self::segmentsCross($a1, $a2, $b[$j], $b[($j + 1) % $nb])) {
                    return true;
                }
            }
        }

        if (self::hasPointStrictlyInside($a, $b) || self::hasPointStrictlyInside($b, $a)) {
            return true;
        }

        if ($spacing <= self::EPS) {
            return false;
        }

        $limit = $spacing - 1.0e-4;

        foreach ($a as $p) {
            for ($j = 0; $j < $nb; $j++) {
                if (self::pointSegmentDistance($p, $b[$j], $b[($j + 1) % $nb]) < $limit) {
                    return true;
                }
            }
        }

        foreach ($b as $p) {
            for ($i = 0; $i < $na; $i++) {
                if (self::pointSegmentDistance($p, $a[$i], $a[($i + 1) % $na]) < $limit) {
                    return true;
                }
            }
        }

        return false;
    }

    /**
     * True when a vertex or an edge midpoint of $inner lies strictly inside $outer. A contour that is contained in another one while sharing
     * border points (so that its first vertex sits on the border) is caught by the other probes; points on the border never count.
     *
     * @param  list<array{0: float, 1: float}>  $inner
     * @param  list<array{0: float, 1: float}>  $outer
     */
    private static function hasPointStrictlyInside(array $inner, array $outer): bool
    {
        $n = count($inner);
        $m = count($outer);

        for ($i = 0; $i < $n; $i++) {
            $next = $inner[($i + 1) % $n];
            $probes = [$inner[$i], [($inner[$i][0] + $next[0]) / 2, ($inner[$i][1] + $next[1]) / 2]];

            foreach ($probes as $probe) {
                if (! self::contains($outer, $probe[0], $probe[1])) {
                    continue;
                }

                $onBorder = false;

                for ($j = 0; $j < $m; $j++) {
                    if (self::pointSegmentDistance($probe, $outer[$j], $outer[($j + 1) % $m]) < 1.0e-6) {
                        $onBorder = true;

                        break;
                    }
                }

                if (! $onBorder) {
                    return true;
                }
            }
        }

        return false;
    }

    /**
     * Evenly sampled subset of the vertices, used only to generate candidate anchor points.
     *
     * @param  list<array{0: float, 1: float}>  $points
     * @return list<array{0: float, 1: float}>
     */
    public static function sample(array $points, int $max): array
    {
        $n = count($points);

        if ($n <= $max) {
            return $points;
        }

        $out = [];

        for ($i = 0; $i < $max; $i++) {
            $out[] = $points[(int) floor($i * $n / $max)];
        }

        return $out;
    }
}
