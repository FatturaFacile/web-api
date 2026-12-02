<?php

declare(strict_types=1);

use Modules\SupplierCatalog\Domain\Services\BestBuyEngine;

/**
 * @return array<string, mixed>
 */
function supcatOffer(string $supplier, string $line, float $net, array $extra = []): array
{
    return array_merge([
        'item_id' => $supplier.'-'.$line, 'supplier_id' => $supplier, 'supplier_name' => 'Supplier '.$supplier, 'net_unit' => $net,
        'list_unit' => round($net * 1.2, 4), 'moq' => 1, 'order_multiple' => 1, 'lead_time_days' => 7,
    ], $extra);
}

/**
 * Three materials, three suppliers: S2 is the cheapest per unit of L1 but asks 20 pieces, S3 is cheapest and fastest for L2, S2 alone sells L3 in boxes of 4.
 *
 * @return list<array<string, mixed>>
 */
function supcatLines(?int $maxLeadForFirst = null): array
{
    return [
        ['key' => 'L1', 'quantity' => 10.0, 'max_lead_time_days' => $maxLeadForFirst, 'description' => 'LED panel', 'offers' => [
            supcatOffer('S1', 'L1', 5.0, ['lead_time_days' => 7]),
            supcatOffer('S2', 'L1', 4.5, ['moq' => 20, 'lead_time_days' => 3]),
            supcatOffer('S3', 'L1', 4.8, ['lead_time_days' => 10]),
        ]],
        ['key' => 'L2', 'quantity' => 5.0, 'description' => 'Cable', 'offers' => [
            supcatOffer('S1', 'L2', 20.0, ['lead_time_days' => 7]),
            supcatOffer('S3', 'L2', 19.0, ['lead_time_days' => 2]),
        ]],
        ['key' => 'L3', 'quantity' => 3.0, 'description' => 'Switch', 'offers' => [
            supcatOffer('S2', 'L3', 8.0, ['order_multiple' => 4, 'lead_time_days' => 5]),
        ]],
    ];
}

it('raises the order quantity to the minimum order quantity and to the order multiple and flags the penalty', function (): void {
    $engine = new BestBuyEngine;

    $moq = $engine->evaluateOffer(supcatOffer('S2', 'L1', 4.5, ['moq' => 20]), 10.0, null);
    $multiple = $engine->evaluateOffer(supcatOffer('S2', 'L3', 8.0, ['order_multiple' => 4]), 3.0, null);
    $plain = $engine->evaluateOffer(supcatOffer('S1', 'L1', 5.0), 10.0, null);

    expect($moq['effective_quantity'])->toBe(20.0)
        ->and($moq['moq_penalty'])->toBeTrue()
        ->and($moq['total_net'])->toBe(90.0)
        ->and($multiple['effective_quantity'])->toBe(4.0)
        ->and($multiple['total_net'])->toBe(32.0)
        ->and($plain['moq_penalty'])->toBeFalse()
        ->and($plain['total_net'])->toBe(50.0)
        ->and($plain['total_list'])->toBe(60.0);
});

it('chooses the offer with the lowest total per line, accounting for the minimum order quantity', function (): void {
    $result = (new BestBuyEngine)->evaluate(supcatLines());
    $lowest = $result['strategies']['lowest_cost'];

    expect(array_column($lowest['allocations'], 'supplier_id', 'line_key'))->toBe(['L1' => 'S3', 'L2' => 'S3', 'L3' => 'S2'])
        ->and($lowest['total_net'])->toBe(175.0)
        ->and($lowest['total_list'])->toBe(210.0)
        ->and($lowest['savings_vs_list'])->toBe(35.0)
        ->and($lowest['uncovered_lines'])->toBe(0)
        ->and(collect($lowest['by_supplier'])->pluck('total_net', 'supplier_id')->all())->toBe(['S3' => 143.0, 'S2' => 32.0]);
});

it('chooses the shortest lead time per line and the lowest price among equally fast offers', function (): void {
    $fastest = (new BestBuyEngine)->evaluate(supcatLines())['strategies']['fastest'];

    expect(array_column($fastest['allocations'], 'supplier_id', 'line_key'))->toBe(['L1' => 'S2', 'L2' => 'S3', 'L3' => 'S2'])
        ->and($fastest['total_net'])->toBe(217.0)
        ->and($fastest['longest_lead_time_days'])->toBe(5);
});

it('consolidates on the supplier that sells the most lines at the lowest total and falls back for the rest', function (): void {
    $result = (new BestBuyEngine)->evaluate(supcatLines());
    $single = $result['strategies']['single_supplier'];

    expect($single['supplier_id'])->toBe('S2')
        ->and($single['covered_lines'])->toBe(3)
        ->and($single['uncovered_lines'])->toBe(1)
        ->and(collect($single['allocations'])->firstWhere('line_key', 'L2')['fallback'])->toBeTrue()
        ->and(collect($single['allocations'])->firstWhere('line_key', 'L1')['fallback'])->toBeFalse()
        ->and($single['total_net'])->toBe(217.0)
        ->and($result['strategies']['lowest_cost']['savings_vs_single'])->toBe(42.0)
        ->and($single['savings_vs_single'])->toBe(0.0);
});

it('shows the offers of every supplier per line and marks the best price and the fastest offer', function (): void {
    $matrix = (new BestBuyEngine)->evaluate(supcatLines());
    $first = collect($matrix['lines'][0]['offers'])->keyBy('supplier_id');

    expect(array_column($matrix['suppliers'], 'id'))->toBe(['S1', 'S2', 'S3'])
        ->and($first['S3']['best_price'])->toBeTrue()
        ->and($first['S2']['best_price'])->toBeFalse()
        ->and($first['S2']['fastest'])->toBeTrue()
        ->and($first['S1']['fastest'])->toBeFalse()
        ->and($first['S2']['moq_penalty'])->toBeTrue();
});

it('shows but never chooses an offer slower than the lead time limit of the line', function (): void {
    $result = (new BestBuyEngine)->evaluate(supcatLines(5));
    $allocation = collect($result['strategies']['lowest_cost']['allocations'])->firstWhere('line_key', 'L1');
    $slow = collect($result['lines'][0]['offers'])->keyBy('supplier_id');

    expect($allocation['supplier_id'])->toBe('S2')
        ->and($slow['S1']['excluded_by_lead_time'])->toBeTrue()
        ->and($slow['S3']['excluded_by_lead_time'])->toBeTrue()
        ->and($result['unmatched'])->toBe([]);
});

it('reports a line without a usable offer as unmatched and prices the rest', function (): void {
    $lines = supcatLines();
    $lines[] = ['key' => 'L4', 'quantity' => 1.0, 'description' => 'Unknown part', 'offers' => []];
    $lines[1]['max_lead_time_days'] = 1;

    $result = (new BestBuyEngine)->evaluate($lines);

    expect($result['unmatched'])->toBe(['L2', 'L4'])
        ->and($result['strategies']['lowest_cost']['covered_lines'])->toBe(2)
        ->and($result['strategies']['lowest_cost']['uncovered_lines'])->toBe(2);
});

it('prices a manual choice per line and leaves the other lines at the lowest cost', function (): void {
    $result = (new BestBuyEngine)->evaluate(supcatLines(), ['L1' => 'S1']);
    $manual = $result['strategies']['manual'];

    expect(array_column($manual['allocations'], 'supplier_id', 'line_key'))->toBe(['L1' => 'S1', 'L2' => 'S3', 'L3' => 'S2'])
        ->and($manual['total_net'])->toBe(177.0)
        ->and($manual['uncovered_lines'])->toBe(0)
        ->and(array_key_exists('manual', (new BestBuyEngine)->evaluate(supcatLines())['strategies']))->toBeFalse();
});
