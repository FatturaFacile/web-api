<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use InvalidArgumentException;

/**
 * Pro rata allocation of an amount in cents between co-owners with the largest remainder method: the parts always add up to the amount.
 */
final class ExpenseSplitter
{
    /**
     * @param  array<string, int>  $weights  owner id => share in ten-thousandths (any positive integers)
     * @return array<string, int> owner id => cents
     */
    public function allocate(int $cents, array $weights): array
    {
        $total = array_sum($weights);

        if ($weights === [] || $total <= 0) {
            throw new InvalidArgumentException('At least one positive weight is required.');
        }

        $parts = [];
        $remainders = [];
        $assigned = 0;

        foreach ($weights as $owner => $weight) {
            $exact = $cents * $weight;
            $parts[$owner] = intdiv($exact, $total);
            $remainders[$owner] = $exact % $total;
            $assigned += $parts[$owner];
        }

        arsort($remainders);

        foreach (array_keys($remainders) as $owner) {
            if ($assigned >= $cents) {
                break;
            }

            $parts[$owner]++;
            $assigned++;
        }

        return $parts;
    }
}
