<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\InverseNormal;
use Modules\MultiEchelonInventory\Domain\Services\WorkingCapitalCalculator;

/**
 * @return array<string, mixed>
 */
function meioStockRow(string $quadrant = 'AX', float $z = 1.6448536, float $unitCost = 10.0): array
{
    return ['quadrant' => $quadrant, 'z_score' => $z, 'lead_time_days' => 9.0, 'demand_std_dev' => 4.0, 'seasonal_daily_demand' => 10.0, 'lead_time_std_dev_days' => 2.0, 'unit_cost' => $unitCost];
}

test('the inventory turnover is the annual COGS over the average inventory value, and the days of inventory are 365 over it', function (): void {
    expect(WorkingCapitalCalculator::inventoryTurnover(1200, 300))->toBe(4.0)
        ->and(WorkingCapitalCalculator::daysSalesOfInventory(1200, 300))->toBe(91.25);
});

test('an empty inventory or a year without sales has no turnover and no days of inventory', function (): void {
    expect(WorkingCapitalCalculator::inventoryTurnover(1200, 0))->toBe(0.0)
        ->and(WorkingCapitalCalculator::daysSalesOfInventory(1200, 0))->toBe(0.0)
        ->and(WorkingCapitalCalculator::inventoryTurnover(0, 500))->toBe(0.0)
        ->and(WorkingCapitalCalculator::daysSalesOfInventory(0, 500))->toBe(0.0);
});

test('stock is slow moving from 90 days without a movement, in three ageing buckets', function (int $idleDays, ?string $bucket): void {
    expect(WorkingCapitalCalculator::slobBucket($idleDays))->toBe($bucket);
})->with([
    'moving' => [0, null],
    'just under 90' => [89, null],
    '90' => [90, '90'],
    '179' => [179, '90'],
    '180' => [180, '180'],
    '364' => [364, '180'],
    '365' => [365, '365'],
    'years' => [2000, '365'],
]);

test('the SLOB breakdown values each bucket, the share of the stock and the dead stock of class Z', function (): void {
    $slob = WorkingCapitalCalculator::slob([
        ['value' => 1000.0, 'idle_days' => 30, 'is_class_z' => false],
        ['value' => 500.0, 'idle_days' => 100, 'is_class_z' => true],
        ['value' => 200.0, 'idle_days' => 200, 'is_class_z' => false],
        ['value' => 300.0, 'idle_days' => 400, 'is_class_z' => true],
    ]);

    expect($slob['total_value'])->toBe(1000.0)
        ->and($slob['share_pct'])->toBe(50.0)
        ->and($slob['dead_stock_z_value'])->toBe(800.0)
        ->and(array_column($slob['buckets'], 'key'))->toBe(['90', '180', '365'])
        ->and(array_column($slob['buckets'], 'value'))->toBe([500.0, 200.0, 300.0])
        ->and(array_column($slob['buckets'], 'item_count'))->toBe([1, 1, 1])
        ->and(array_column($slob['buckets'], 'min_days'))->toBe([90, 180, 365]);
});

test('no stock gives an empty SLOB breakdown', function (): void {
    $slob = WorkingCapitalCalculator::slob([]);

    expect($slob['total_value'])->toBe(0.0)
        ->and($slob['share_pct'])->toBe(0.0)
        ->and($slob['buckets'])->toHaveCount(3);
});

test('raising a quadrant service level adds the safety stock value of its items to the working capital', function (): void {
    $result = WorkingCapitalCalculator::whatIf([meioStockRow()], ['AX' => 99.0], ['AX' => 95.0]);

    // sqrt(9*16 + 100*4) = 23.3238 units per z, at 10.00 each: (2.3263479 - 1.6448536) * 233.238
    expect($result['current_safety_stock_value'])->toEqualWithDelta(383.64, 0.02)
        ->and($result['projected_safety_stock_value'])->toEqualWithDelta(542.59, 0.02)
        ->and($result['delta'])->toEqualWithDelta(158.95, 0.02)
        ->and($result['quadrants'][0]['quadrant'])->toBe('AX')
        ->and($result['quadrants'][0]['current_service_level_pct'])->toBe(95.0)
        ->and($result['quadrants'][0]['new_service_level_pct'])->toBe(99.0)
        ->and($result['quadrants'][0]['delta'])->toEqualWithDelta(158.95, 0.02);
});

test('lowering the service level frees working capital and an unchanged one changes nothing', function (): void {
    $lower = WorkingCapitalCalculator::whatIf([meioStockRow()], ['AX' => 90.0]);
    $same = WorkingCapitalCalculator::whatIf([meioStockRow()], []);

    expect($lower['delta'])->toBeLessThan(0.0)
        ->and($same['delta'])->toBe(0.0)
        ->and($same['current_safety_stock_value'])->toBe($same['projected_safety_stock_value']);
});

test('only the items of the changed quadrant move and the deltas add up to the total', function (): void {
    $rows = [meioStockRow('AX'), meioStockRow('CZ', InverseNormal::zScoreForServiceLevel(85.0), 4.0), meioStockRow('BY')];
    $result = WorkingCapitalCalculator::whatIf($rows, ['AX' => 99.5, 'CZ' => 80.0]);
    $byQuadrant = array_column($result['quadrants'], 'delta', 'quadrant');

    expect($byQuadrant['AX'])->toBeGreaterThan(0.0)
        ->and($byQuadrant['CZ'])->toBeLessThan(0.0)
        ->and($byQuadrant['BY'])->toBe(0.0)
        ->and(array_sum($byQuadrant))->toEqualWithDelta($result['delta'], 0.02);
});

test('the safety stock is linear in the z-score so the delta scales with the unit cost', function (): void {
    $cheap = WorkingCapitalCalculator::whatIf([meioStockRow('AX', 1.6448536, 5.0)], ['AX' => 99.0]);
    $dear = WorkingCapitalCalculator::whatIf([meioStockRow('AX', 1.6448536, 20.0)], ['AX' => 99.0]);

    expect($dear['delta'])->toEqualWithDelta($cheap['delta'] * 4, 0.05);
});
