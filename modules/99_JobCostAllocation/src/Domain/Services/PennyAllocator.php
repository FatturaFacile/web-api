<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Services;

use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;

/**
 * Splits an amount over weighted targets with the largest remainder (Hamilton) method, in bcmath, so that the parts always add up to exactly the total:
 * no penny is lost or invented. Ties on the remainder are broken by the order of the keys, which makes the result deterministic and repeatable.
 */
final class PennyAllocator
{
    /**
     * @param  array<string, numeric-string>  $weights  non-negative weights keyed by target
     * @return array<string, numeric-string> amount per target (same keys, same order), scaled to $scale decimals
     */
    public function allocate(string $total, array $weights, int $scale = 2): array
    {
        if ($weights === []) {
            throw JobCostAllocationRuleViolation::because('no_allocation_targets');
        }

        $weightSum = '0';

        foreach ($weights as $weight) {
            if (bccomp($weight, '0', 8) < 0) {
                throw JobCostAllocationRuleViolation::because('negative_driver_base');
            }

            $weightSum = bcadd($weightSum, $weight, 8);
        }

        if (bccomp($weightSum, '0', 8) === 0) {
            throw JobCostAllocationRuleViolation::because('driver_bases_all_zero');
        }

        $negative = bccomp($total, '0', $scale + 4) < 0;
        $magnitude = $negative ? bcmul($total, '-1', $scale + 4) : $total;
        $factor = bcpow('10', (string) $scale);
        $unit = bcdiv('1', $factor, $scale);
        $units = bcadd(bcmul($magnitude, $factor, $scale + 4), '0', 0);

        $floors = [];
        $remainders = [];
        $assigned = '0';

        foreach ($weights as $key => $weight) {
            $exact = bcdiv(bcmul($units, $weight, 8), $weightSum, 8);
            $floor = bcadd($exact, '0', 0);
            $floors[$key] = $floor;
            $remainders[$key] = bcsub($exact, $floor, 8);
            $assigned = bcadd($assigned, $floor, 0);
        }

        $missing = (int) bcsub($units, $assigned, 0);
        $order = array_keys($weights);
        $position = array_flip($order);

        usort($order, static fn (string|int $a, string|int $b): int => bccomp($remainders[$b], $remainders[$a], 8) ?: $position[$a] <=> $position[$b]);

        foreach (array_slice($order, 0, $missing) as $key) {
            $floors[$key] = bcadd($floors[$key], '1', 0);
        }

        $result = [];

        foreach (array_keys($weights) as $key) {
            $amount = bcmul($floors[$key], $unit, $scale);
            $result[$key] = $negative && bccomp($amount, '0', $scale) !== 0 ? bcmul($amount, '-1', $scale) : $amount;
        }

        return $result;
    }
}
