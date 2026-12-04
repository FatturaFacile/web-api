<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\EchelonBalancer;

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function meioNeed(string $item, string $warehouse, array $overrides = []): array
{
    return array_merge([
        'key' => $item.'|'.$warehouse,
        'stock_item_id' => $item,
        'warehouse_id' => $warehouse,
        'projected_available' => 5.0,
        'rop' => 20.0,
        'safety_stock' => 8.0,
        'eoq' => 30.0,
        'ordering_cost' => 50.0,
        'unit_cost' => 10.0,
        'unit_holding_cost' => 2.0,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function meioDonor(string $item, string $warehouse, float $available, array $overrides = []): array
{
    return array_merge(['stock_item_id' => $item, 'warehouse_id' => $warehouse, 'is_hub' => false, 'available' => $available, 'rop' => 10.0, 'seasonal_daily_demand' => 1.0], $overrides);
}

test('the excess stock is the available stock above the larger of the reorder point and the demand of the excess window', function (): void {
    expect(EchelonBalancer::excess(100, 10, 1, 60))->toBe(40.0)
        ->and(EchelonBalancer::excess(100, 70, 1, 60))->toBe(30.0)
        ->and(EchelonBalancer::excess(50, 10, 1, 60))->toBe(0.0)
        ->and(EchelonBalancer::excess(0, 0, 0, 60))->toBe(0.0);
});

test('a warehouse at or below its reorder point is served from the excess of the hub instead of a purchase', function (): void {
    $result = EchelonBalancer::balance(
        [meioNeed('I', 'W2')],
        [meioDonor('I', 'W1', 100.0, ['is_hub' => true]), meioDonor('I', 'W2', 5.0)],
        60,
    );

    // needed = max(EOQ 30, ROP 20 + SS 8 - 5) = 30; the hub has 100 - max(10, 60) = 40 of excess.
    expect($result['I|W2']['needed_qty'])->toBe(30.0)
        ->and($result['I|W2']['transferred_qty'])->toBe(30.0)
        ->and($result['I|W2']['po_qty'])->toBe(0.0)
        ->and($result['I|W2']['transfers'])->toHaveCount(1)
        ->and($result['I|W2']['transfers'][0]['source_warehouse_id'])->toBe('W1')
        ->and($result['I|W2']['transfers'][0]['qty'])->toBe(30.0)
        ->and($result['I|W2']['transfers'][0]['source_excess_qty'])->toBe(40.0)
        ->and($result['I|W2']['transfers'][0]['estimated_transfer_cost'])->toBe(15.5)
        ->and($result['I|W2']['transfers'][0]['estimated_po_savings'])->toBeGreaterThan(50.0);
});

test('the need is the larger of the EOQ and the gap to the reorder point plus the safety stock', function (): void {
    $result = EchelonBalancer::balance([meioNeed('I', 'W2', ['projected_available' => 0.0, 'rop' => 80.0, 'safety_stock' => 20.0, 'eoq' => 30.0])], [], 60);

    expect($result['I|W2']['needed_qty'])->toBe(100.0)
        ->and($result['I|W2']['po_qty'])->toBe(100.0)
        ->and($result['I|W2']['transfers'])->toBe([]);
});

test('several donors share one need, the hub first, and the rest is bought', function (): void {
    $result = EchelonBalancer::balance(
        [meioNeed('I', 'W4', ['projected_available' => 0.0, 'eoq' => 100.0])],
        [meioDonor('I', 'W1', 100.0, ['is_hub' => true]), meioDonor('I', 'W3', 50.0, ['rop' => 5.0, 'seasonal_daily_demand' => 0.0]), meioDonor('I', 'W2', 70.0, ['rop' => 5.0, 'seasonal_daily_demand' => 0.0])],
        60,
    );

    // Hub: 40. Then the largest excess: W2 (65) gives the remaining 60? No: 100 - 40 = 60 needed, W2 has 65 -> 60. W3 is not needed.
    expect($result['I|W4']['transfers'])->toHaveCount(2)
        ->and($result['I|W4']['transfers'][0]['source_warehouse_id'])->toBe('W1')
        ->and($result['I|W4']['transfers'][0]['qty'])->toBe(40.0)
        ->and($result['I|W4']['transfers'][1]['source_warehouse_id'])->toBe('W2')
        ->and($result['I|W4']['transfers'][1]['qty'])->toBe(60.0)
        ->and($result['I|W4']['transferred_qty'])->toBe(100.0)
        ->and($result['I|W4']['po_qty'])->toBe(0.0);
});

test('what the donors cannot give stays on the purchase order suggestion', function (): void {
    $result = EchelonBalancer::balance(
        [meioNeed('I', 'W4', ['projected_available' => 0.0, 'eoq' => 100.0])],
        [meioDonor('I', 'W1', 100.0, ['is_hub' => true]), meioDonor('I', 'W3', 50.0, ['rop' => 5.0, 'seasonal_daily_demand' => 0.0])],
        60,
    );

    expect($result['I|W4']['transferred_qty'])->toBe(85.0)
        ->and($result['I|W4']['po_qty'])->toBe(15.0);
});

test('the excess of a donor is shared by the needs, the largest deficit first', function (): void {
    $result = EchelonBalancer::balance(
        [
            meioNeed('I', 'W2', ['projected_available' => 15.0, 'eoq' => 30.0]),
            meioNeed('I', 'W3', ['projected_available' => 0.0, 'eoq' => 30.0]),
        ],
        [meioDonor('I', 'W1', 100.0, ['is_hub' => true])],
        60,
    );

    // W1 has 40 of excess: W3 (deficit 20) is served first with 30, W2 gets the 10 left and buys the rest.
    expect($result['I|W3']['transferred_qty'])->toBe(30.0)
        ->and($result['I|W2']['transferred_qty'])->toBe(10.0)
        ->and($result['I|W2']['po_qty'])->toBe(20.0);
});

test('a warehouse never lends to itself and a donor without excess lends nothing', function (): void {
    $result = EchelonBalancer::balance(
        [meioNeed('I', 'W2')],
        [meioDonor('I', 'W2', 500.0), meioDonor('I', 'W1', 40.0)],
        60,
    );

    expect($result['I|W2']['transfers'])->toBe([])
        ->and($result['I|W2']['po_qty'])->toBe(30.0);
});

test('only the same item is moved between warehouses', function (): void {
    $result = EchelonBalancer::balance([meioNeed('I', 'W2')], [meioDonor('OTHER', 'W1', 500.0, ['is_hub' => true])], 60);

    expect($result['I|W2']['transfers'])->toBe([]);
});

test('a warehouse above its reorder point, or without one, is not in need', function (): void {
    $result = EchelonBalancer::balance(
        [meioNeed('I', 'W2', ['projected_available' => 50.0]), meioNeed('J', 'W2', ['rop' => 0.0, 'projected_available' => 0.0])],
        [meioDonor('I', 'W1', 500.0, ['is_hub' => true])],
        60,
    );

    expect($result)->toBe([]);
});

test('the reorder point itself is in need', function (): void {
    $result = EchelonBalancer::balance([meioNeed('I', 'W2', ['projected_available' => 20.0])], [], 60);

    expect($result)->toHaveKey('I|W2');
});

test('a transfer dearer than the purchase it saves is not suggested', function (): void {
    $result = EchelonBalancer::balance(
        [meioNeed('I', 'W2', ['ordering_cost' => 10.0, 'unit_cost' => 1000.0, 'unit_holding_cost' => 0.0])],
        [meioDonor('I', 'W1', 100.0, ['is_hub' => true])],
        60,
    );

    expect($result['I|W2']['transfers'])->toBe([])
        ->and($result['I|W2']['po_qty'])->toBe(30.0);
});

test('the donor warehouse policy sets its own excess window', function (): void {
    $short = EchelonBalancer::balance([meioNeed('I', 'W2')], [meioDonor('I', 'W1', 100.0, ['is_hub' => true, 'excess_days' => 10])], 60);
    $long = EchelonBalancer::balance([meioNeed('I', 'W2')], [meioDonor('I', 'W1', 100.0, ['is_hub' => true, 'excess_days' => 70])], 60);
    $tooLong = EchelonBalancer::balance([meioNeed('I', 'W2')], [meioDonor('I', 'W1', 100.0, ['is_hub' => true, 'excess_days' => 95])], 60);

    // 100 - max(10, 1*10) = 90 of excess, 100 - max(10, 70) = 30, and 100 - max(10, 95) = 5 (a 5 unit transfer saves less than it costs).
    expect($short['I|W2']['transfers'][0]['source_excess_qty'])->toBe(90.0)
        ->and($long['I|W2']['transfers'][0]['source_excess_qty'])->toBe(30.0)
        ->and($long['I|W2']['transfers'][0]['qty'])->toBe(30.0)
        ->and($tooLong['I|W2']['transfers'])->toBe([])
        ->and($tooLong['I|W2']['po_qty'])->toBe(30.0);
});
