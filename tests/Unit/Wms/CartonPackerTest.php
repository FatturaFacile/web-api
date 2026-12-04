<?php

declare(strict_types=1);

use Modules\Wms\Picking\Support\CartonPacker;

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cartonOf(string $code, string $length, string $width, string $height, array $overrides = []): array
{
    return ['code' => $code, 'name' => $code, 'length_cm' => $length, 'width_cm' => $width, 'height_cm' => $height, 'tare_kg' => '0.300', 'max_weight_kg' => null, 'unit_cost' => null, ...$overrides];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function packItem(string $key, string $quantity, ?string $dims, string $weight = '1.000', array $overrides = []): array
{
    [$length, $width, $height] = $dims === null ? [null, null, null] : explode('x', $dims);

    return ['key' => $key, 'sku' => 'SKU-'.$key, 'quantity' => $quantity, 'unit_weight_kg' => $weight, 'length_cm' => $length, 'width_cm' => $width, 'height_cm' => $height, ...$overrides];
}

test('everything that fits goes into the smallest carton that holds it', function (): void {
    $result = (new CartonPacker)->pack(
        [packItem('a', '2', '10x10x10', '0.500')],
        [cartonOf('BOX-M', '40', '30', '20'), cartonOf('BOX-S', '25', '20', '10')],
    );

    expect($result['parcels'])->toHaveCount(1)
        ->and($result['parcels'][0]['carton_code'])->toBe('BOX-S')
        ->and($result['parcels'][0]['content_weight_kg'])->toBe('1.000')
        ->and($result['parcels'][0]['gross_weight_kg'])->toBe('1.300')
        ->and($result['parcels'][0]['items'])->toBe([['sales_order_line_id' => 'a', 'sku' => 'SKU-a', 'quantity' => '2.0000']])
        ->and($result['unpackable'])->toBe([])
        ->and($result['missing_dimensions'])->toBe([]);
});

test('the weight limit of a carton splits the goods over several cartons', function (): void {
    $result = (new CartonPacker)->pack(
        [packItem('a', '10', '10x10x10', '1.000')],
        [cartonOf('BOX', '40', '30', '20', ['max_weight_kg' => '5.300'])],
    );

    expect($result['parcels'])->toHaveCount(2)
        ->and($result['parcels'][0]['items'][0]['quantity'])->toBe('5.0000')
        ->and($result['parcels'][1]['items'][0]['quantity'])->toBe('5.0000')
        ->and($result['summary']['parcel_count'])->toBe(2)
        ->and($result['summary']['gross_weight_kg'])->toBe('10.600');
});

test('the volume of the carton is the other limit and a big item opens a bigger carton', function (): void {
    $result = (new CartonPacker)->pack(
        [packItem('big', '1', '30x20x10', '2.000'), packItem('small', '1', '5x5x5', '0.100')],
        [cartonOf('S', '25', '20', '10'), cartonOf('M', '40', '30', '20')],
    );

    expect($result['parcels'])->toHaveCount(1)
        ->and($result['parcels'][0]['carton_code'])->toBe('M')
        ->and($result['parcels'][0]['content_volume_cm3'])->toBe('6125.00')
        ->and($result['parcels'][0]['fill_percent'])->toBe('25.52')
        ->and($result['parcels'][0]['items'])->toHaveCount(2);
});

test('an item that fits no carton is reported with the reason and the rest is still packed', function (): void {
    $cartons = [cartonOf('BOX', '40', '30', '20', ['max_weight_kg' => '10.300'])];
    $result = (new CartonPacker)->pack(
        [packItem('long', '1', '100x10x10'), packItem('heavy', '1', '10x10x10', '50.000'), packItem('ok', '1', '10x10x10')],
        $cartons,
    );

    $reasons = array_column($result['unpackable'], 'reason', 'sales_order_line_id');

    expect($reasons)->toBe(['long' => 'dimensions', 'heavy' => 'weight'])
        ->and($result['parcels'])->toHaveCount(1)
        ->and($result['parcels'][0]['items'][0]['sales_order_line_id'])->toBe('ok')
        ->and($result['summary']['unpackable_count'])->toBe(2);
});

test('an item without dimensions is reported and packed by its weight alone', function (): void {
    $result = (new CartonPacker)->pack(
        [packItem('ghost', '3', null, '1.000')],
        [cartonOf('BOX', '40', '30', '20')],
    );

    expect($result['missing_dimensions'])->toBe(['SKU-ghost'])
        ->and($result['parcels'])->toHaveCount(1)
        ->and($result['parcels'][0]['content_weight_kg'])->toBe('3.000')
        ->and($result['parcels'][0]['fill_percent'])->toBe('0.00');
});

test('a fractional quantity is packed as one partial unit and adds up again', function (): void {
    $result = (new CartonPacker)->pack(
        [packItem('cable', '2.5', '10x10x10', '2.000')],
        [cartonOf('BOX', '40', '30', '20')],
    );

    expect($result['parcels'][0]['items'][0]['quantity'])->toBe('2.5000')
        ->and($result['parcels'][0]['content_weight_kg'])->toBe('5.000');
});

test('a carton that cannot be turned to fit is refused: the dimensions are compared in sorted order', function (): void {
    // 25 x 5 x 5 lies in a 10 x 20 x 30 carton, 35 x 5 x 5 does not.
    $fits = (new CartonPacker)->pack([packItem('a', '1', '5x25x5')], [cartonOf('BOX', '10', '20', '30')]);
    $tooLong = (new CartonPacker)->pack([packItem('a', '1', '35x5x5')], [cartonOf('BOX', '10', '20', '30')]);

    expect($fits['parcels'])->toHaveCount(1)->and($tooLong['parcels'])->toBe([])->and($tooLong['unpackable'][0]['reason'])->toBe('dimensions');
});

test('the result is the same however the items are listed', function (): void {
    $items = [packItem('a', '4', '12x8x6', '0.700'), packItem('b', '3', '20x15x5', '1.100'), packItem('c', '6', '7x7x7', '0.200')];
    $cartons = [cartonOf('S', '25', '20', '10'), cartonOf('M', '40', '30', '20'), cartonOf('L', '60', '40', '40')];

    expect((new CartonPacker)->pack(array_reverse($items), $cartons))->toBe((new CartonPacker)->pack($items, $cartons));
});
