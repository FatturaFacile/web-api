<?php

declare(strict_types=1);

use Modules\SupplierCatalog\Domain\Services\BestBuyEngine;

/**
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function landedOffer(string $supplier, float $net, float $duty, array $extra = []): array
{
    return array_merge([
        'item_id' => $supplier.'-1', 'supplier_id' => $supplier, 'supplier_name' => 'Supplier '.$supplier, 'net_unit' => $net,
        'list_unit' => $net, 'moq' => 1, 'order_multiple' => 1, 'lead_time_days' => 5, 'duty_rate_percent' => $duty,
    ], $extra);
}

it('adds the duty to the offer: landed unit and landed total follow the effective quantity', function (): void {
    $offer = (new BestBuyEngine)->evaluateOffer(landedOffer('S1', 10.0, 12.5, ['moq' => 20]), 5.0, null);

    expect($offer['effective_quantity'])->toBe(20.0)
        ->and($offer['duty_rate_percent'])->toBe(12.5)
        ->and($offer['landed_unit'])->toBe(11.25)
        ->and($offer['total_landed'])->toBe(225.0);
});

it('has no duty on an offer that carries none', function (): void {
    $offer = (new BestBuyEngine)->evaluateOffer(['item_id' => 'x', 'supplier_id' => 'S', 'net_unit' => 4.0], 3.0, null);

    expect($offer['duty_rate_percent'])->toBe(0.0)
        ->and($offer['total_landed'])->toBe(12.0)
        ->and($offer['total_net'])->toBe(12.0);
});

it('picks the lowest landed cost where the lowest net price carries the heavier duty', function (): void {
    $result = (new BestBuyEngine)->evaluate([
        ['key' => 'L1', 'quantity' => 10.0, 'offers' => [landedOffer('S1', 46.0, 10.0), landedOffer('S2', 50.0, 0.0)]],
    ]);

    $cheapest = $result['strategies']['lowest_cost'];
    $landed = $result['strategies']['lowest_landed_cost'];

    expect($cheapest['allocations'][0]['supplier_id'])->toBe('S1')
        ->and($cheapest['total_landed'])->toBe(506.0)
        ->and($landed['allocations'][0]['supplier_id'])->toBe('S2')
        ->and($landed['total_landed'])->toBe(500.0)
        ->and($landed['total_net'])->toBe(500.0)
        ->and($result['lines'][0]['offers'][0]['best_landed'])->toBeFalse()
        ->and($result['lines'][0]['offers'][1]['best_landed'])->toBeTrue()
        ->and($result['lines'][0]['offers'][0]['best_price'])->toBeTrue();
});

it('follows the lowest net price when no offer carries a duty, and breaks a landed tie by lead time', function (): void {
    $plain = (new BestBuyEngine)->evaluate([
        ['key' => 'L1', 'quantity' => 1.0, 'offers' => [landedOffer('S1', 5.0, 0.0), landedOffer('S2', 4.0, 0.0)]],
    ]);
    $tie = (new BestBuyEngine)->evaluate([
        ['key' => 'L1', 'quantity' => 1.0, 'offers' => [landedOffer('S1', 10.0, 0.0, ['lead_time_days' => 9]), landedOffer('S2', 10.0, 0.0, ['lead_time_days' => 2])]],
    ]);

    expect($plain['strategies']['lowest_landed_cost']['allocations'][0]['supplier_id'])->toBe('S2')
        ->and($tie['strategies']['lowest_landed_cost']['allocations'][0]['supplier_id'])->toBe('S2');
});
