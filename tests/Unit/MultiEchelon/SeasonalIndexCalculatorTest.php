<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\SeasonalIndexCalculator;

/**
 * @return array<int, int>
 */
function meioOneYear(): array
{
    return array_fill(1, 12, 1);
}

test('the indices are the monthly averages over their mean and add up to 12', function (): void {
    $totals = [];
    for ($month = 1; $month <= 12; $month++) {
        $totals[$month] = $month <= 6 ? 200.0 : 100.0;
    }

    $result = SeasonalIndexCalculator::calculate($totals, meioOneYear(), 12);

    expect($result['is_default'])->toBeFalse()
        ->and($result['months'][1]['seasonality_index'])->toBe(1.3333)
        ->and($result['months'][12]['seasonality_index'])->toBe(0.6667)
        ->and(array_sum(array_column($result['months'], 'seasonality_index')))->toEqualWithDelta(12.0, 1e-3)
        ->and($result['months'][1]['historical_avg_demand'])->toBe(200.0)
        ->and($result['months'][1]['de_seasonalized_demand'])->toEqualWithDelta(150.0, 1e-3);
});

test('with two years of history the monthly total is averaged over the years', function (): void {
    $totals = array_fill(1, 12, 200.0);
    $occurrences = array_fill(1, 12, 2);
    $totals[7] = 600.0;

    $result = SeasonalIndexCalculator::calculate($totals, $occurrences, 24);

    expect($result['months'][7]['historical_avg_demand'])->toBe(300.0)
        ->and($result['months'][7]['seasonality_index'])->toBeGreaterThan(1.0)
        ->and(array_sum(array_column($result['months'], 'seasonality_index')))->toEqualWithDelta(12.0, 1e-3);
});

test('less than a year of history, a month never seen or no demand means no seasonality', function (): void {
    $totals = array_fill(1, 12, 100.0);

    $short = SeasonalIndexCalculator::calculate($totals, meioOneYear(), 11);
    $partial = SeasonalIndexCalculator::calculate($totals, [1 => 1, 2 => 1, 3 => 1], 12);
    $none = SeasonalIndexCalculator::calculate(array_fill(1, 12, 0.0), meioOneYear(), 12);

    foreach ([$short, $partial, $none] as $result) {
        expect($result['is_default'])->toBeTrue()
            ->and(array_unique(array_column($result['months'], 'seasonality_index')))->toBe([1.0]);
    }
});

test('the factor of a month without an index is 1', function (): void {
    expect(SeasonalIndexCalculator::factor([3 => ['seasonality_index' => 1.5]], 3))->toBe(1.5)
        ->and(SeasonalIndexCalculator::factor([], 5))->toBe(1.0);
});

test('the factor over a horizon is the day weighted mean of the months it spans', function (): void {
    $months = array_fill(1, 12, ['seasonality_index' => 1.0]);
    $months[1] = ['seasonality_index' => 2.0];

    expect(SeasonalIndexCalculator::horizonFactor($months, new DateTimeImmutable('2026-01-30'), 2.0))->toBe(2.0)
        ->and(SeasonalIndexCalculator::horizonFactor($months, new DateTimeImmutable('2026-01-30'), 4.0))->toBe(1.5)
        ->and(SeasonalIndexCalculator::horizonFactor($months, new DateTimeImmutable('2026-03-01'), 0.0))->toBe(1.0);
});
