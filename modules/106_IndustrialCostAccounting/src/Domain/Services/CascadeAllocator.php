<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Services;

use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;

/**
 * Pure arithmetic of the BAB secondary allocation.
 *
 * Step-down: the service centers (auxiliary, then structure) cede their primary plus already received costs to the centers that come after them in
 * `allocation_order`, never circling back. Reciprocal: the mutual services between service centers are solved as the linear system X = P + Aᵀ·X
 * (X total cost of each service center, P its primary cost, A[i][j] the share of i supplied to j), then the totals are spread to every target.
 *
 * A center is {id, category, order, primary}; the weights are weights[source][target] (driver volumes or fixed percentages, normalised here over the
 * targets other than the source itself).
 */
final class CascadeAllocator
{
    /**
     * @param  list<array{id: string, category: CostCenterCategory, order: int, primary: float}>  $centers
     * @param  array<string, array<string, float>>  $weights
     * @return array{transfers: list<array{from: string, to: string, amount: float, share: float, step: int}>, received: array<string, float>, ceded: array<string, float>, gross: array<string, float>, net: array<string, float>, unallocated: float}
     */
    public static function stepDown(array $centers, array $weights): array
    {
        $byId = [];

        foreach ($centers as $center) {
            $byId[$center['id']] = $center;
        }

        $services = self::services($centers);
        $received = array_fill_keys(array_keys($byId), 0.0);
        $ceded = array_fill_keys(array_keys($byId), 0.0);
        $gross = [];
        $transfers = [];
        $processed = [];
        $unallocated = 0.0;

        foreach ($services as $step => $service) {
            $id = $service['id'];
            $pool = round($service['primary'] + $received[$id], 4);
            $gross[$id] = $pool;
            $targets = [];

            foreach ($weights[$id] ?? [] as $target => $weight) {
                if ($target !== $id && isset($byId[$target]) && ! isset($processed[$target]) && $weight > 0) {
                    $targets[$target] = $weight;
                }
            }

            $processed[$id] = true;

            if ($targets === [] || $pool === 0.0) {
                $unallocated += $targets === [] ? $pool : 0.0;

                continue;
            }

            foreach (self::spread($pool, $targets) as $target => [$amount, $share]) {
                $transfers[] = ['from' => $id, 'to' => $target, 'amount' => $amount, 'share' => $share, 'step' => $step + 1];
                $received[$target] = round($received[$target] + $amount, 4);
            }

            $ceded[$id] = $pool;
        }

        return self::result($centers, $transfers, $received, $ceded, $gross, round($unallocated, 4));
    }

    /**
     * @param  list<array{id: string, category: CostCenterCategory, order: int, primary: float}>  $centers
     * @param  array<string, array<string, float>>  $weights
     * @return array{transfers: list<array{from: string, to: string, amount: float, share: float, step: int}>, received: array<string, float>, ceded: array<string, float>, gross: array<string, float>, net: array<string, float>, unallocated: float}
     */
    public static function reciprocal(array $centers, array $weights): array
    {
        $byId = [];

        foreach ($centers as $center) {
            $byId[$center['id']] = $center;
        }

        $services = self::services($centers);
        $index = [];

        foreach ($services as $i => $service) {
            $index[$service['id']] = $i;
        }

        $n = count($services);
        $shares = [];

        foreach ($services as $service) {
            $targets = [];

            foreach ($weights[$service['id']] ?? [] as $target => $weight) {
                if ($target !== $service['id'] && isset($byId[$target]) && $weight > 0) {
                    $targets[$target] = $weight;
                }
            }

            $total = array_sum($targets);
            $shares[$service['id']] = $total > 0 ? array_map(static fn (float $w): float => $w / $total, $targets) : [];
        }

        // (I − Aᵀ)·x = p  →  row j: x_j − Σ_i A[i][j]·x_i = p_j
        $matrix = [];
        $primary = [];

        for ($j = 0; $j < $n; $j++) {
            $row = array_fill(0, $n, 0.0);
            $row[$j] = 1.0;

            foreach ($services as $i => $source) {
                $row[$i] -= $shares[$source['id']][$services[$j]['id']] ?? 0.0;
            }

            $matrix[] = $row;
            $primary[] = $services[$j]['primary'];
        }

        $totals = $n === 0 ? [] : LinearSystemSolver::solve($matrix, $primary);
        $received = array_fill_keys(array_keys($byId), 0.0);
        $ceded = array_fill_keys(array_keys($byId), 0.0);
        $gross = [];
        $transfers = [];
        $unallocated = 0.0;

        foreach ($services as $i => $service) {
            $id = $service['id'];
            $total = round($totals[$i], 4);
            $gross[$id] = $total;

            if ($shares[$id] === []) {
                $unallocated += $total;

                continue;
            }

            foreach (self::spread($total, $shares[$id]) as $target => [$amount, $share]) {
                $transfers[] = ['from' => $id, 'to' => $target, 'amount' => $amount, 'share' => $share, 'step' => 1];
                $received[$target] = round($received[$target] + $amount, 4);
            }

            $ceded[$id] = $total;
        }

        return self::result($centers, $transfers, $received, $ceded, $gross, round($unallocated, 4));
    }

    /**
     * Service centers (auxiliary first, then structure) in waterfall order.
     *
     * @param  list<array{id: string, category: CostCenterCategory, order: int, primary: float}>  $centers
     * @return list<array{id: string, category: CostCenterCategory, order: int, primary: float}>
     */
    private static function services(array $centers): array
    {
        $services = array_values(array_filter($centers, static fn (array $c): bool => $c['category'] !== CostCenterCategory::ProductionDirect));

        usort($services, static fn (array $a, array $b): int => [$a['order'], $a['id']] <=> [$b['order'], $b['id']]);

        return $services;
    }

    /**
     * Splits an amount by weight; the last target takes the rounding remainder so the parts always add up to the amount.
     *
     * @param  array<string, float>  $targets
     * @return array<string, array{0: float, 1: float}>
     */
    private static function spread(float $amount, array $targets): array
    {
        $total = array_sum($targets);
        $left = $amount;
        $last = array_key_last($targets);
        $out = [];

        foreach ($targets as $target => $weight) {
            $share = $weight / $total;
            $part = $target === $last ? round($left, 4) : round($amount * $share, 4);
            $left -= $part;
            $out[$target] = [$part, round($share, 6)];
        }

        return $out;
    }

    /**
     * @param  list<array{id: string, category: CostCenterCategory, order: int, primary: float}>  $centers
     * @param  list<array{from: string, to: string, amount: float, share: float, step: int}>  $transfers
     * @param  array<string, float>  $received
     * @param  array<string, float>  $ceded
     * @param  array<string, float>  $gross
     * @return array{transfers: list<array{from: string, to: string, amount: float, share: float, step: int}>, received: array<string, float>, ceded: array<string, float>, gross: array<string, float>, net: array<string, float>, unallocated: float}
     */
    private static function result(array $centers, array $transfers, array $received, array $ceded, array $gross, float $unallocated): array
    {
        $net = [];

        foreach ($centers as $center) {
            $id = $center['id'];
            $gross[$id] ??= round($center['primary'] + $received[$id], 4);
            $net[$id] = round($center['primary'] + $received[$id] - $ceded[$id], 4);
        }

        return ['transfers' => $transfers, 'received' => $received, 'ceded' => $ceded, 'gross' => $gross, 'net' => $net, 'unallocated' => $unallocated];
    }
}
