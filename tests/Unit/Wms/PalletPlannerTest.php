<?php

declare(strict_types=1);

use Modules\Wms\Enterprise\Services\PalletPlanner;

/**
 * @param  array<string, string>  $overrides
 * @return array{length_cm: string, width_cm: string, tare_kg: string, max_weight_kg: string, max_height_cm: string, layer_fill_percent: string}
 */
function palletSpec(array $overrides = []): array
{
    return ['length_cm' => '120', 'width_cm' => '80', 'tare_kg' => '25.000', 'max_weight_kg' => '800', 'max_height_cm' => '150', 'layer_fill_percent' => '85', ...$overrides];
}

/**
 * @return array{id: string, order_id: string, weight_kg: string, length_cm: string|null, width_cm: string|null, height_cm: string|null, is_stackable: bool}
 */
function palletParcel(string $id, ?string $dims, string $weight = '10', bool $stackable = true, string $order = 'o1'): array
{
    [$length, $width, $height] = $dims === null ? [null, null, null] : explode('x', $dims);

    return ['id' => $id, 'order_id' => $order, 'weight_kg' => $weight, 'length_cm' => $length, 'width_cm' => $width, 'height_cm' => $height, 'is_stackable' => $stackable];
}

test('parcels of several orders are loaded in layers on one pallet', function (): void {
    $result = (new PalletPlanner)->plan([
        palletParcel('p1', '60x40x30', order: 'o1'),
        palletParcel('p2', '60x40x30', order: 'o2'),
        palletParcel('p3', '60x40x30', order: 'o3'),
        palletParcel('p4', '60x40x30', order: 'o1'),
    ], palletSpec());

    $pallet = $result['pallets'][0];

    expect($result['pallets'])->toHaveCount(1)
        ->and($pallet['parcels_count'])->toBe(4)
        ->and($pallet['orders_count'])->toBe(3)
        ->and($pallet['layers'])->toBe(2)
        ->and(array_column($pallet['parcels'], 'layer_number'))->toBe([1, 1, 1, 2])
        ->and($pallet['stack_height_cm'])->toBe('60.00')
        ->and($pallet['parcels_weight_kg'])->toBe('40.000')
        ->and($pallet['gross_weight_kg'])->toBe('65.000')
        ->and($pallet['volume_m3'])->toBe('0.28800')
        ->and($pallet['fill_percent'])->toBe('50.00')
        ->and($result['unplaced'])->toBe([]);
});

test('the heavy parcels sit in the bottom layer', function (): void {
    $result = (new PalletPlanner)->plan([
        palletParcel('light', '60x40x30', '2'),
        palletParcel('heavy', '60x40x30', '30'),
        palletParcel('mid', '60x40x30', '10'),
        palletParcel('light2', '60x40x30', '3'),
    ], palletSpec());

    $layers = array_column($result['pallets'][0]['parcels'], 'layer_number', 'shipment_parcel_id');

    expect($layers['heavy'])->toBe(1)->and($layers['mid'])->toBe(1)->and($layers['light2'])->toBe(1)->and($layers['light'])->toBe(2);
});

test('the weight limit opens another pallet', function (): void {
    $parcels = array_map(static fn (int $n): array => palletParcel("p{$n}", '20x20x20', '20'), range(1, 5));
    $result = (new PalletPlanner)->plan($parcels, palletSpec(['max_weight_kg' => '100']));

    expect(array_column($result['pallets'], 'parcels_count'))->toBe([3, 2])
        ->and($result['pallets'][0]['gross_weight_kg'])->toBe('85.000');
});

test('the height limit opens another pallet', function (): void {
    $parcels = array_map(static fn (int $n): array => palletParcel("p{$n}", '60x40x50', '1'), range(1, 7));
    $result = (new PalletPlanner)->plan($parcels, palletSpec(['max_height_cm' => '100']));

    expect(array_column($result['pallets'], 'parcels_count'))->toBe([6, 1])
        ->and($result['pallets'][0]['stack_height_cm'])->toBe('100.00');
});

test('parcels that must not be stacked on stay in the top layer, which closes the pallet', function (): void {
    $parcels = [
        palletParcel('s1', '60x40x30', '30'), palletParcel('s2', '60x40x30', '30'), palletParcel('s3', '60x40x30', '30'),
        palletParcel('n1', '60x40x30', '5', false), palletParcel('n2', '60x40x30', '5', false),
        palletParcel('n3', '60x40x30', '5', false), palletParcel('n4', '60x40x30', '5', false),
    ];
    $result = (new PalletPlanner)->plan($parcels, palletSpec());

    expect(array_column($result['pallets'], 'parcels_count'))->toBe([6, 1])
        ->and($result['pallets'][0]['is_capped'])->toBeTrue()
        ->and($result['pallets'][0]['layers'])->toBe(2)
        ->and($result['pallets'][1]['is_capped'])->toBeTrue();

    $layers = array_column($result['pallets'][0]['parcels'], 'layer_number', 'shipment_parcel_id');

    expect([$layers['s1'], $layers['s2'], $layers['s3']])->toBe([1, 1, 1])
        ->and([$layers['n1'], $layers['n2'], $layers['n3']])->toBe([2, 2, 2]);
});

test('a parcel that can never go on the pallet is reported with the reason', function (): void {
    $result = (new PalletPlanner)->plan([
        palletParcel('nodims', null),
        palletParcel('wide', '130x90x10'),
        palletParcel('tall', '20x20x120'),
        palletParcel('heavy', '20x20x20', '80'),
        palletParcel('ok', '20x20x20', '5'),
    ], palletSpec(['max_height_cm' => '100', 'max_weight_kg' => '100']));

    expect(array_column($result['unplaced'], 'reason', 'shipment_parcel_id'))->toBe(['nodims' => 'dimensions', 'wide' => 'footprint', 'tall' => 'height', 'heavy' => 'weight'])
        ->and($result['pallets'])->toHaveCount(1)
        ->and($result['pallets'][0]['parcels'][0]['shipment_parcel_id'])->toBe('ok');
});

test('a parcel is turned by 90 degrees to fit the footprint of the pallet', function (): void {
    $result = (new PalletPlanner)->plan([palletParcel('long', '100x70x20')], palletSpec());

    expect($result['pallets'])->toHaveCount(1)->and($result['unplaced'])->toBe([]);
});

test('no parcels, no pallets', function (): void {
    expect((new PalletPlanner)->plan([], palletSpec()))->toBe(['pallets' => [], 'unplaced' => []]);
});
