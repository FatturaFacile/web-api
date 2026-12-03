<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Services;

/**
 * Deterministic penny reconciliation: an amount in cents is split over weighted keys so that the parts add up to the amount exactly. The cents left by
 * the rounding go to the keys with the largest fractional remainder (ties: the order of the keys), so the same input always gives the same split.
 */
final class LargestRemainder
{
    /**
     * @param  array<string, float|int|string>  $weights  key => weight (a share, a headcount, a percentage...)
     * @return array<string, int> key => cents
     */
    public static function split(int $totalCents, array $weights): array
    {
        $sum = 0.0;

        foreach ($weights as $weight) {
            $sum += max(0.0, (float) $weight);
        }

        if ($sum <= 0.0 || $weights === []) {
            return array_map(static fn (): int => 0, $weights);
        }

        $sign = $totalCents < 0 ? -1 : 1;
        $absolute = abs($totalCents);
        $parts = [];
        $remainders = [];
        $assigned = 0;

        foreach ($weights as $key => $weight) {
            $exact = $absolute * max(0.0, (float) $weight) / $sum;
            $floor = (int) floor($exact + 1e-9);
            $parts[$key] = $floor;
            $remainders[$key] = $exact - $floor;
            $assigned += $floor;
        }

        $order = array_keys($weights);
        usort($order, static function (string|int $a, string|int $b) use ($remainders, $weights): int {
            $byRemainder = $remainders[$b] <=> $remainders[$a];

            return $byRemainder !== 0 ? $byRemainder : array_search($a, array_keys($weights), true) <=> array_search($b, array_keys($weights), true);
        });

        for ($left = $absolute - $assigned, $index = 0; $left > 0; $left--, $index++) {
            $parts[$order[$index % count($order)]]++;
        }

        return array_map(static fn (int $part): int => $part * $sign, $parts);
    }
}
