<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Services;

use Modules\SupplierCatalog\Domain\Enums\ComparisonStrategy;

/**
 * Multi-supplier best-buy matrix. Every line carries the offers of the suppliers that sell the same article (all prices already in one
 * currency). An offer is evaluated for the requested quantity: the order quantity rises to the minimum order quantity and to the next
 * multiple of the order step (a MOQ penalty), and an offer slower than the line's lead time limit is shown but cannot be chosen.
 *
 * Lines are independent (no supplier minimum order value or shipping cost is modelled), so a per-line choice is optimal for the lowest
 * cost and the fastest strategies; the single supplier strategy picks the supplier that covers the most lines at the lowest total.
 */
final class BestBuyEngine
{
    /**
     * @param  list<array{key: string, quantity: float, max_lead_time_days?: int|null, description?: string|null, offers: list<array<string, mixed>>}>  $lines
     * @param  array<string, string>  $overrides  line key => supplier id, for the manual strategy
     * @return array{suppliers: list<array{id: string, name: string}>, lines: list<array<string, mixed>>, strategies: array<string, array<string, mixed>>, unmatched: list<string>}
     */
    public function evaluate(array $lines, array $overrides = []): array
    {
        $matrix = [];
        $suppliers = [];
        $unmatched = [];

        foreach ($lines as $line) {
            $offers = [];

            foreach ($line['offers'] as $offer) {
                $evaluated = $this->evaluateOffer($offer, (float) $line['quantity'], $line['max_lead_time_days'] ?? null);
                $offers[] = $evaluated;
                $suppliers[(string) $evaluated['supplier_id']] = (string) ($evaluated['supplier_name'] ?? $evaluated['supplier_id']);
            }

            $selectable = array_values(array_filter($offers, static fn (array $offer): bool => ! $offer['excluded_by_lead_time']));

            if ($selectable === []) {
                $unmatched[] = $line['key'];
            }

            $bestPrice = $this->pick($selectable, ComparisonStrategy::LOWEST_COST);
            $fastest = $this->pick($selectable, ComparisonStrategy::FASTEST);
            $bestLanded = $this->pick($selectable, ComparisonStrategy::LOWEST_LANDED_COST);

            foreach ($offers as $index => $offer) {
                $offers[$index]['best_price'] = $bestPrice !== null && $offer['item_id'] === $bestPrice['item_id'];
                $offers[$index]['fastest'] = $fastest !== null && $fastest['lead_time_days'] !== null && $offer['item_id'] === $fastest['item_id'];
                $offers[$index]['best_landed'] = $bestLanded !== null && $offer['item_id'] === $bestLanded['item_id'];
            }

            $matrix[] = [
                'key' => $line['key'],
                'description' => $line['description'] ?? null,
                'quantity' => (float) $line['quantity'],
                'max_lead_time_days' => $line['max_lead_time_days'] ?? null,
                'offers' => $offers,
            ];
        }

        $supplierList = [];

        foreach ($suppliers as $id => $name) {
            $supplierList[] = ['id' => $id, 'name' => $name];
        }

        $strategies = [
            ComparisonStrategy::LOWEST_COST->value => $this->allocate($matrix, ComparisonStrategy::LOWEST_COST),
            ComparisonStrategy::LOWEST_LANDED_COST->value => $this->allocate($matrix, ComparisonStrategy::LOWEST_LANDED_COST),
            ComparisonStrategy::FASTEST->value => $this->allocate($matrix, ComparisonStrategy::FASTEST),
            ComparisonStrategy::SINGLE_SUPPLIER->value => $this->allocate($matrix, ComparisonStrategy::SINGLE_SUPPLIER),
        ];

        if ($overrides !== []) {
            $strategies[ComparisonStrategy::MANUAL->value] = $this->allocate($matrix, ComparisonStrategy::MANUAL, $overrides);
        }

        $baseline = (float) $strategies[ComparisonStrategy::SINGLE_SUPPLIER->value]['total_net'];

        foreach ($strategies as $name => $summary) {
            $strategies[$name]['savings_vs_single'] = round($baseline - (float) $summary['total_net'], 2);
        }

        return ['suppliers' => $supplierList, 'lines' => $matrix, 'strategies' => $strategies, 'unmatched' => $unmatched];
    }

    /**
     * @param  array<string, mixed>  $offer
     * @return array<string, mixed>
     */
    public function evaluateOffer(array $offer, float $requested, ?int $maxLeadTimeDays): array
    {
        $moq = max(0.0, (float) ($offer['moq'] ?? 1));
        $multiple = max(0.0, (float) ($offer['order_multiple'] ?? 1));
        $effective = max($requested, $moq);

        if ($multiple > 1) {
            $effective = ceil(round($effective / $multiple, 6)) * $multiple;
        }

        $net = (float) $offer['net_unit'];
        $list = (float) ($offer['list_unit'] ?? $net);
        $lead = isset($offer['lead_time_days']) ? (int) $offer['lead_time_days'] : null;
        $duty = max(0.0, (float) ($offer['duty_rate_percent'] ?? 0));
        $landedUnit = $net * (1 + $duty / 100);

        return array_merge(['supplier_name' => null], $offer, [
            'duty_rate_percent' => $duty,
            'landed_unit' => round($landedUnit, 4),
            'total_landed' => round($effective * $landedUnit, 2),
            'requested_quantity' => $requested,
            'effective_quantity' => $effective,
            'moq_penalty' => $effective > $requested,
            'total_net' => round($effective * $net, 2),
            'total_list' => round($effective * $list, 2),
            'excluded_by_lead_time' => $maxLeadTimeDays !== null && $lead !== null && $lead > $maxLeadTimeDays,
            'lead_time_days' => $lead,
        ]);
    }

    /**
     * @param  list<array<string, mixed>>  $matrix
     * @param  array<string, string>  $overrides
     * @return array<string, mixed>
     */
    private function allocate(array $matrix, ComparisonStrategy $strategy, array $overrides = []): array
    {
        $singleSupplier = $strategy === ComparisonStrategy::SINGLE_SUPPLIER ? $this->bestSingleSupplier($matrix) : null;
        $allocations = [];
        $totalNet = 0.0;
        $totalList = 0.0;
        $totalLanded = 0.0;
        $bySupplier = [];
        $uncovered = 0;

        foreach ($matrix as $line) {
            $selectable = array_values(array_filter($line['offers'], static fn (array $offer): bool => ! $offer['excluded_by_lead_time']));
            $fallback = false;

            $chosen = match ($strategy) {
                ComparisonStrategy::SINGLE_SUPPLIER => $this->forSupplier($selectable, $singleSupplier),
                ComparisonStrategy::MANUAL => isset($overrides[$line['key']])
                    ? $this->forSupplier($selectable, $overrides[$line['key']])
                    : $this->pick($selectable, ComparisonStrategy::LOWEST_COST),
                default => $this->pick($selectable, $strategy),
            };

            if ($chosen === null && $selectable !== [] && in_array($strategy, [ComparisonStrategy::SINGLE_SUPPLIER, ComparisonStrategy::MANUAL], true)) {
                $chosen = $this->pick($selectable, ComparisonStrategy::LOWEST_COST);
                $fallback = true;
            }

            if ($chosen === null) {
                $uncovered++;

                continue;
            }

            if ($fallback) {
                $uncovered++;
            }

            $totalNet += (float) $chosen['total_net'];
            $totalList += (float) $chosen['total_list'];
            $totalLanded += (float) $chosen['total_landed'];
            $supplierId = (string) $chosen['supplier_id'];
            $bySupplier[$supplierId] ??= ['supplier_id' => $supplierId, 'supplier_name' => $chosen['supplier_name'] ?? $supplierId, 'total_net' => 0.0, 'lines_count' => 0];
            $bySupplier[$supplierId]['total_net'] = round($bySupplier[$supplierId]['total_net'] + (float) $chosen['total_net'], 2);
            $bySupplier[$supplierId]['lines_count']++;

            $allocations[] = [
                'line_key' => $line['key'],
                'item_id' => $chosen['item_id'],
                'supplier_id' => $supplierId,
                'supplier_name' => $chosen['supplier_name'] ?? null,
                'requested_quantity' => $chosen['requested_quantity'],
                'effective_quantity' => $chosen['effective_quantity'],
                'net_unit' => $chosen['net_unit'],
                'total_net' => $chosen['total_net'],
                'total_list' => $chosen['total_list'],
                'duty_rate_percent' => $chosen['duty_rate_percent'],
                'total_landed' => $chosen['total_landed'],
                'lead_time_days' => $chosen['lead_time_days'],
                'moq_penalty' => $chosen['moq_penalty'],
                'fallback' => $fallback,
            ];
        }

        return [
            'strategy' => $strategy->value,
            'supplier_id' => $singleSupplier,
            'total_net' => round($totalNet, 2),
            'total_list' => round($totalList, 2),
            'total_landed' => round($totalLanded, 2),
            'savings_vs_list' => round($totalList - $totalNet, 2),
            'covered_lines' => count($allocations),
            'uncovered_lines' => $uncovered,
            'longest_lead_time_days' => $allocations === [] ? null : max(array_map(static fn (array $a): int => (int) ($a['lead_time_days'] ?? 0), $allocations)),
            'allocations' => $allocations,
            'by_supplier' => array_values($bySupplier),
        ];
    }

    /**
     * The supplier that sells the most lines of the matrix, the lowest total for those lines breaking the tie.
     *
     * @param  list<array<string, mixed>>  $matrix
     */
    private function bestSingleSupplier(array $matrix): ?string
    {
        $stats = [];

        foreach ($matrix as $line) {
            $cheapest = [];

            foreach ($line['offers'] as $offer) {
                if ($offer['excluded_by_lead_time']) {
                    continue;
                }

                $supplierId = (string) $offer['supplier_id'];
                $cheapest[$supplierId] = isset($cheapest[$supplierId]) ? min($cheapest[$supplierId], (float) $offer['total_net']) : (float) $offer['total_net'];
            }

            foreach ($cheapest as $supplierId => $total) {
                $stats[$supplierId]['lines'] = ($stats[$supplierId]['lines'] ?? 0) + 1;
                $stats[$supplierId]['total'] = ($stats[$supplierId]['total'] ?? 0.0) + $total;
            }
        }

        $best = null;

        foreach ($stats as $supplierId => $stat) {
            if ($best === null || $stat['lines'] > $stats[$best]['lines'] || ($stat['lines'] === $stats[$best]['lines'] && $stat['total'] < $stats[$best]['total'])) {
                $best = (string) $supplierId;
            }
        }

        return $best;
    }

    /**
     * @param  list<array<string, mixed>>  $offers
     * @return array<string, mixed>|null
     */
    private function forSupplier(array $offers, ?string $supplierId): ?array
    {
        if ($supplierId === null) {
            return null;
        }

        return $this->pick(array_values(array_filter($offers, static fn (array $offer): bool => (string) $offer['supplier_id'] === $supplierId)), ComparisonStrategy::LOWEST_COST);
    }

    /**
     * @param  list<array<string, mixed>>  $offers
     * @return array<string, mixed>|null
     */
    private function pick(array $offers, ComparisonStrategy $strategy): ?array
    {
        if ($offers === []) {
            return null;
        }

        usort($offers, static function (array $a, array $b) use ($strategy): int {
            $leadA = $a['lead_time_days'] ?? PHP_INT_MAX;
            $leadB = $b['lead_time_days'] ?? PHP_INT_MAX;

            $order = match ($strategy) {
                ComparisonStrategy::FASTEST => [$leadA <=> $leadB, $a['total_net'] <=> $b['total_net']],
                ComparisonStrategy::LOWEST_LANDED_COST => [$a['total_landed'] <=> $b['total_landed'], $leadA <=> $leadB],
                default => [$a['total_net'] <=> $b['total_net'], $leadA <=> $leadB],
            };

            return $order[0] !== 0 ? $order[0] : ($order[1] !== 0 ? $order[1] : strcmp((string) $a['item_id'], (string) $b['item_id']));
        });

        return $offers[0];
    }
}
