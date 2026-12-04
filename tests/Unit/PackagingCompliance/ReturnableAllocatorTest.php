<?php

declare(strict_types=1);

use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Services\ReturnableAllocator;
use Modules\PackagingCompliance\Domain\Support\Dec;

test('a return settles the oldest batch first', function (): void {
    $plan = (new ReturnableAllocator)->allocate([
        ['id' => 'old', 'open' => '10'], ['id' => 'new', 'open' => '20'],
    ], '15');

    expect(array_keys($plan['allocations']))->toBe(['old', 'new'])
        ->and(Dec::cmp($plan['allocations']['old'], '10'))->toBe(0)
        ->and(Dec::cmp($plan['allocations']['new'], '5'))->toBe(0)
        ->and(Dec::isZero($plan['remainder']))->toBeTrue();
});

test('a quantity above the open batches leaves a remainder', function (): void {
    $plan = (new ReturnableAllocator)->allocate([['id' => 'a', 'open' => '4']], '10');

    expect($plan['allocations'])->toBe(['a' => '4'])
        ->and(Dec::cmp($plan['remainder'], '6'))->toBe(0);
});

test('batches without open containers are skipped and nothing is allocated for a zero quantity', function (): void {
    $allocator = new ReturnableAllocator;

    expect($allocator->allocate([['id' => 'a', 'open' => '0'], ['id' => 'b', 'open' => '3']], '2')['allocations'])->toBe(['b' => '2'])
        ->and($allocator->allocate([['id' => 'a', 'open' => '3']], '0')['allocations'])->toBe([]);
});

test('the status of a batch follows its quantities', function (): void {
    $allocator = new ReturnableAllocator;

    expect($allocator->statusOf('10', '0', '0'))->toBe(BillingStatus::Open)
        ->and($allocator->statusOf('10', '4', '0'))->toBe(BillingStatus::PartiallyReturned)
        ->and($allocator->statusOf('10', '10', '0'))->toBe(BillingStatus::FullyReturned)
        ->and($allocator->statusOf('10', '4', '6'))->toBe(BillingStatus::OverdueBilled)
        ->and($allocator->statusOf('10', '0', '10'))->toBe(BillingStatus::OverdueBilled);
});
