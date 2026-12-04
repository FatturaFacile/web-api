<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Services\InventoryPeriodClosingService;
use Modules\Inventory\Support\JournalLegs;
use Modules\Inventory\Support\PassThroughKitExplosionResolver;

test('a period is a calendar month from its first to its last day', function (): void {
    [$start, $end] = InventoryPeriodClosingService::bounds('2028-02');
    expect($start->toDateString())->toBe('2028-02-01')->and($end->toDateString())->toBe('2028-02-29');

    [$start, $end] = InventoryPeriodClosingService::bounds('2026-12');
    expect($start->toDateString())->toBe('2026-12-01')->and($end->toDateString())->toBe('2026-12-31');
});

test('a period that is not YYYY-MM is refused', function (string $period): void {
    expect(fn () => InventoryPeriodClosingService::bounds($period))->toThrow(StockRuleViolation::class);
})->with(['2026-13', '2026-00', '26-01', '2026-1', '2026/01', 'december', '']);

test('the scheduled closing takes the month before the current one, across the year end', function (): void {
    expect(InventoryPeriodClosingService::previousPeriod(CarbonImmutable::parse('2026-12-04')))->toBe('2026-11')
        ->and(InventoryPeriodClosingService::previousPeriod(CarbonImmutable::parse('2027-01-01')))->toBe('2026-12')
        ->and(InventoryPeriodClosingService::previousPeriod(CarbonImmutable::parse('2028-03-31')))->toBe('2028-02');
});

test('without a catalog every product resolves to itself', function (): void {
    $resolved = (new PassThroughKitExplosionResolver)->explode('11111111-1111-4111-8111-111111111111', '3.0000');

    expect($resolved)->toBe([['product_id' => '11111111-1111-4111-8111-111111111111', 'quantity' => '3.0000', 'via_kits' => []]]);
});

test('the closing journal legs are balanced in both directions of the difference', function (): void {
    foreach (['50.00', '-50.00'] as $delta) {
        $legs = (new JournalLegs)
            ->debit(JournalLegs::ROLE_INVENTORY, 'inventory-account', $delta, 'closing')
            ->credit(JournalLegs::ROLE_VARIANCE, 'variation-account', $delta, 'closing')
            ->toArray();

        expect(JournalLegs::isBalanced($legs))->toBeTrue()->and($legs)->toHaveCount(2);
    }
});
