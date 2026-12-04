<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

use InvalidArgumentException;

/**
 * Splits an amount in cents between weighted parties so that the parts add up to the amount exactly (largest remainder method): every party gets the
 * floor of its exact share, the cents left over go one each to the parties with the largest fractional remainders (ties by key, so the result is stable).
 */
final class LargestRemainderAllocator
{
    /**
     * @param  array<string, float>  $weights  weight of each party (zero or negative weights get nothing)
     * @return array<string, int> cents of each party, in the order of the weights
     */
    public static function allocate(int $totalCents, array $weights): array
    {
        if ($totalCents < 0) {
            throw new InvalidArgumentException('The amount to allocate cannot be negative.');
        }

        $positive = array_filter($weights, static fn (float $weight): bool => $weight > 0.0);
        $sum = array_sum($positive);
        $result = array_fill_keys(array_keys($weights), 0);

        if ($positive === [] || $sum <= 0.0 || $totalCents === 0) {
            return $result;
        }

        $remainders = [];
        $assigned = 0;
        foreach ($positive as $key => $weight) {
            $exact = $totalCents * $weight / $sum;
            $floor = (int) floor($exact + 1e-9);
            $result[$key] = $floor;
            $remainders[$key] = $exact - $floor;
            $assigned += $floor;
        }

        $left = $totalCents - $assigned;
        $keys = array_keys($remainders);
        usort($keys, static fn (string|int $a, string|int $b): int => $remainders[$b] <=> $remainders[$a] ?: strcmp((string) $a, (string) $b));

        foreach (array_slice($keys, 0, max(0, $left)) as $key) {
            $result[$key]++;
        }

        return $result;
    }
}
