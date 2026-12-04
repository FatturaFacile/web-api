<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\SafetyStockCalculator;

test('the safety stock combines the demand and the lead time uncertainty', function (): void {
    // LT 9 days, sigma_D 4/day, seasonal demand 10/day, sigma_LT 2 days: sqrt(9*16 + 100*4) = sqrt(544).
    expect(SafetyStockCalculator::uncertainty(9, 4, 10, 2))->toEqualWithDelta(23.3238076, 1e-6)
        ->and(SafetyStockCalculator::safetyStock(2.0, 9, 4, 10, 2))->toEqualWithDelta(46.647615, 1e-5);
});

test('without lead time variability the safety stock is z * sigma_D * sqrt(LT)', function (): void {
    expect(SafetyStockCalculator::safetyStock(1.645, 16, 5, 20, 0))->toEqualWithDelta(1.645 * 5 * 4, 1e-9);
});

test('the safety stock grows with the service level and is never negative', function (): void {
    expect(SafetyStockCalculator::safetyStock(2.326, 9, 4, 10, 2))->toBeGreaterThan(SafetyStockCalculator::safetyStock(1.645, 9, 4, 10, 2))
        ->and(SafetyStockCalculator::safetyStock(-1.0, 9, 4, 10, 2))->toBe(0.0)
        ->and(SafetyStockCalculator::safetyStock(1.645, 0, 0, 0, 0))->toBe(0.0);
});

test('the reorder point is the seasonal demand over the lead time plus the safety stock', function (): void {
    expect(SafetyStockCalculator::reorderPoint(10, 9, 46.647615))->toEqualWithDelta(136.647615, 1e-6)
        ->and(SafetyStockCalculator::reorderPoint(0, 9, 0))->toBe(0.0);
});

test('the unit holding cost is the unit cost times the holding rate', function (): void {
    expect(SafetyStockCalculator::unitHoldingCost(12.0, 20.0))->toBe(2.4)
        ->and(SafetyStockCalculator::unitHoldingCost(-3.0, 20.0))->toBe(0.0);
});

test('Wilson EOQ is the square root of 2 D S / H, rounded up', function (): void {
    // sqrt(2 * 1200 * 50 / 2.4) = sqrt(50000) = 223.6 -> 224
    expect(SafetyStockCalculator::economicOrderQuantity(1200, 50, 2.4))->toBe(224.0);
});

test('the EOQ respects the minimum order quantity and the pack multiple', function (): void {
    expect(SafetyStockCalculator::economicOrderQuantity(1200, 50, 2.4, 250))->toBe(250.0)
        ->and(SafetyStockCalculator::economicOrderQuantity(1200, 50, 2.4, 0, 24))->toBe(240.0)
        ->and(SafetyStockCalculator::economicOrderQuantity(1200, 50, 2.4, 250, 24))->toBe(264.0);
});

test('there is no economic quantity without annual demand or with a holding cost that is not positive', function (): void {
    expect(SafetyStockCalculator::economicOrderQuantity(0, 50, 2.4))->toBe(0.0)
        ->and(SafetyStockCalculator::economicOrderQuantity(-10, 50, 2.4))->toBe(0.0)
        ->and(SafetyStockCalculator::economicOrderQuantity(1200, 50, 0.0))->toBe(0.0)
        ->and(SafetyStockCalculator::economicOrderQuantity(1200, 50, -1.0))->toBe(0.0);
});
