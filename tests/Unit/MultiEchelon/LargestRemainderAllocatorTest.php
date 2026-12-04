<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\ConsortiumPriceBreakResolver;
use Modules\MultiEchelonInventory\Domain\Services\LargestRemainderAllocator;

it('splits an amount so that the parts add up to it exactly', function (): void {
    $parts = LargestRemainderAllocator::allocate(10000, ['a' => 1.0, 'b' => 1.0, 'c' => 1.0]);

    expect(array_sum($parts))->toBe(10000)
        ->and($parts)->toBe(['a' => 3334, 'b' => 3333, 'c' => 3333]);
});

it('keeps the exact total for awkward weights and many amounts', function (): void {
    foreach ([1, 7, 99, 100, 101, 12345, 99999] as $total) {
        foreach ([[3.0, 5.0, 7.0], [0.1, 0.2, 0.7], [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0], [33.333, 33.333, 33.334]] as $weights) {
            $parts = LargestRemainderAllocator::allocate($total, array_combine(array_map(static fn (int $i): string => 'm'.$i, array_keys($weights)), $weights));

            expect(array_sum($parts))->toBe($total, 'total '.$total);
        }
    }
});

it('gives the largest remainders the extra cents and is stable on ties', function (): void {
    expect(LargestRemainderAllocator::allocate(100, ['x' => 2.0, 'y' => 1.0]))->toBe(['x' => 67, 'y' => 33])
        ->and(LargestRemainderAllocator::allocate(2, ['b' => 1.0, 'a' => 1.0, 'c' => 1.0]))->toBe(['b' => 1, 'a' => 1, 'c' => 0]);
});

it('gives nothing to zero or negative weights and nothing at all without positive weights', function (): void {
    expect(LargestRemainderAllocator::allocate(500, ['a' => 1.0, 'b' => 0.0, 'c' => -2.0]))->toBe(['a' => 500, 'b' => 0, 'c' => 0])
        ->and(LargestRemainderAllocator::allocate(500, ['a' => 0.0]))->toBe(['a' => 0])
        ->and(LargestRemainderAllocator::allocate(0, ['a' => 1.0]))->toBe(['a' => 0]);
});

it('refuses a negative amount', function (): void {
    LargestRemainderAllocator::allocate(-1, ['a' => 1.0]);
})->throws(InvalidArgumentException::class);

it('picks the price break with the largest minimum quantity reached', function (): void {
    $breaks = [
        ['item_sku' => null, 'min_quantity' => 10.0, 'unit_price' => 9.5],
        ['item_sku' => null, 'min_quantity' => 100.0, 'unit_price' => 9.0],
        ['item_sku' => null, 'min_quantity' => 1000.0, 'unit_price' => 8.0],
    ];

    expect(ConsortiumPriceBreakResolver::resolve('X', 5.0, $breaks))->toBeNull()
        ->and(ConsortiumPriceBreakResolver::resolve('X', 100.0, $breaks)['unit_price'])->toBe(9.0)
        ->and(ConsortiumPriceBreakResolver::resolve('X', 5000.0, $breaks)['unit_price'])->toBe(8.0);
});

it('prefers a break of the item over a break for every item', function (): void {
    $breaks = [
        ['item_sku' => null, 'min_quantity' => 10.0, 'unit_price' => 9.0],
        ['item_sku' => 'SPECIAL', 'min_quantity' => 50.0, 'unit_price' => 7.0],
    ];

    expect(ConsortiumPriceBreakResolver::resolve('SPECIAL', 60.0, $breaks)['unit_price'])->toBe(7.0)
        ->and(ConsortiumPriceBreakResolver::resolve('SPECIAL', 20.0, $breaks)['unit_price'])->toBe(9.0)
        ->and(ConsortiumPriceBreakResolver::resolve('OTHER', 60.0, $breaks)['unit_price'])->toBe(9.0);
});
