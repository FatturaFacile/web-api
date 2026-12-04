<?php

declare(strict_types=1);

namespace Modules\Observability\Snapshots;

/**
 * Prometheus-style quantile of a cumulative histogram (the same linear interpolation as histogram_quantile()).
 */
final class HistogramQuantile
{
    /**
     * @param  array<string, int|float>  $buckets  upper bound (seconds) => cumulative count
     * @return float|null seconds, null when the histogram is empty
     */
    public static function estimate(array $buckets, int $count, float $quantile): ?float
    {
        if ($count <= 0 || $buckets === []) {
            return null;
        }

        $bounds = [];

        foreach ($buckets as $bound => $cumulative) {
            $bounds[] = ['le' => (float) $bound, 'count' => (float) $cumulative];
        }

        usort($bounds, static fn (array $a, array $b): int => $a['le'] <=> $b['le']);
        $rank = max(0.0, min(1.0, $quantile)) * $count;
        $previousBound = 0.0;
        $previousCount = 0.0;

        foreach ($bounds as $bucket) {
            if ($bucket['count'] >= $rank) {
                $span = $bucket['count'] - $previousCount;

                if ($span <= 0) {
                    return $bucket['le'];
                }

                return $previousBound + ($bucket['le'] - $previousBound) * (($rank - $previousCount) / $span);
            }

            $previousBound = $bucket['le'];
            $previousCount = $bucket['count'];
        }

        // Slower than the last bound: the best honest answer is that bound.
        return $previousBound;
    }

    /**
     * Share of the observations at or below a bound (the SLI "requests faster than X").
     *
     * @param  array<string, int|float>  $buckets
     */
    public static function shareAtOrBelow(array $buckets, int $count, float $seconds): ?float
    {
        if ($count <= 0 || $buckets === []) {
            return null;
        }

        $best = null;

        foreach ($buckets as $bound => $cumulative) {
            if ((float) $bound >= $seconds && ($best === null || (float) $bound < $best['le'])) {
                $best = ['le' => (float) $bound, 'count' => (float) $cumulative];
            }
        }

        // No bound covers the target: every bucket is below it, so all observations that fit a bucket comply.
        $compliant = $best['count'] ?? (float) $count;

        return max(0.0, min(1.0, $compliant / $count));
    }
}
