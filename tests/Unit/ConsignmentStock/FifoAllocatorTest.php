<?php

declare(strict_types=1);

use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Services\FifoAllocator;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Domain\ValueObjects\LotBalance;

function csLot(string $id, string $date, float $remaining, ?string $ddt = null, float $price = 10.0): LotBalance
{
    return new LotBalance($id, 'product-1', $date, $remaining, $price, 22.0, $ddt ?? 'DDT-'.$id, $date, null);
}

test('the consumption is allocated against the oldest delivery first', function (): void {
    $lots = [csLot('b', '2027-03-01', 10), csLot('a', '2027-01-01', 4), csLot('c', '2027-05-01', 10)];

    $allocations = (new FifoAllocator)->allocate($lots, 9);

    expect($allocations)->toHaveCount(2)
        ->and($allocations[0]->lotId)->toBe('a')
        ->and($allocations[0]->quantity)->toBe(4.0)
        ->and($allocations[1]->lotId)->toBe('b')
        ->and($allocations[1]->quantity)->toBe(5.0);
});

test('every allocation keeps the original DDT number and date and the agreed price', function (): void {
    $allocations = (new FifoAllocator)->allocate([csLot('a', '2027-01-01', 5, 'DDT-CD-2027-001', 12.5)], 3);

    expect($allocations[0])->toBeInstanceOf(Allocation::class)
        ->and($allocations[0]->ddtNumber)->toBe('DDT-CD-2027-001')
        ->and($allocations[0]->ddtDate)->toBe('2027-01-01')
        ->and($allocations[0]->unitPrice)->toBe(12.5)
        ->and($allocations[0]->netAmount())->toBe(37.5);
});

test('lots delivered on the same day keep the order they were given', function (): void {
    $allocations = (new FifoAllocator)->allocate([csLot('x', '2027-02-01', 2), csLot('y', '2027-02-01', 2)], 3);

    expect(array_map(static fn (Allocation $a): string => $a->lotId, $allocations))->toBe(['x', 'y'])
        ->and($allocations[1]->quantity)->toBe(1.0);
});

test('a quantity above what is open is refused', function (): void {
    expect(fn () => (new FifoAllocator)->allocate([csLot('a', '2027-01-01', 4)], 5))
        ->toThrow(ConsignmentRuleViolation::class);

    try {
        (new FifoAllocator)->allocate([csLot('a', '2027-01-01', 4)], 5);
    } catch (ConsignmentRuleViolation $violation) {
        expect($violation->errorCode())->toBe('INSUFFICIENT_OPEN_QUANTITY')
            ->and($violation->context())->toBe(['requested' => 5.0, 'available' => 4.0]);
    }
});

test('a quantity that is not positive is refused', function (): void {
    expect(fn () => (new FifoAllocator)->allocate([csLot('a', '2027-01-01', 4)], 0))->toThrow(ConsignmentRuleViolation::class);
});

test('the whole open quantity of several lots can be consumed', function (): void {
    $allocations = (new FifoAllocator)->allocate([csLot('a', '2027-01-01', 4), csLot('b', '2027-02-01', 6)], 10);

    expect(array_sum(array_map(static fn (Allocation $a): float => $a->quantity, $allocations)))->toBe(10.0);
});
