<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\CrostonForecaster;
use Modules\MultiEchelonInventory\Domain\Services\DemandStatistics;

test('the profile gives mean, sample deviation, coefficient of variation and the share of empty periods', function (): void {
    $profile = DemandStatistics::profile([10, 20, 30, 40]);

    expect($profile->mean)->toBe(25.0)
        ->and($profile->stdDev)->toEqualWithDelta(12.9099, 1e-4)
        ->and($profile->coefficientOfVariation)->toEqualWithDelta(0.5164, 1e-4)
        ->and($profile->zeroRatio)->toBe(0.0)
        ->and($profile->periods)->toBe(4)
        ->and($profile->nonZeroPeriods)->toBe(4);
});

test('an empty or zero series has no deviation and no coefficient of variation', function (): void {
    expect(DemandStatistics::profile([])->mean)->toBe(0.0)
        ->and(DemandStatistics::profile([])->zeroRatio)->toBe(1.0)
        ->and(DemandStatistics::profile([0, 0, 0])->coefficientOfVariation)->toBe(0.0)
        ->and(DemandStatistics::profile([7])->stdDev)->toBe(0.0);
});

test('the sparse profile equals the dense one', function (): void {
    $dense = DemandStatistics::profile([0, 5, 0, 0, 12, 0, 0, 0, 3, 0]);
    $sparse = DemandStatistics::profileFromSparse([5, 12, 3], 10);

    expect($sparse->mean)->toEqualWithDelta($dense->mean, 1e-12)
        ->and($sparse->stdDev)->toEqualWithDelta($dense->stdDev, 1e-9)
        ->and($sparse->coefficientOfVariation)->toEqualWithDelta($dense->coefficientOfVariation, 1e-9)
        ->and($sparse->zeroRatio)->toBe($dense->zeroRatio)
        ->and($sparse->nonZeroPeriods)->toBe(3);
});

test('Croston smooths the demand size and the interval apart', function (): void {
    // Demands of 5 (after 3 periods) and 10 (4 periods later), alpha 0.2: z = 0.2*10 + 0.8*5 = 6, p = 0.2*4 + 0.8*3 = 3.2.
    $forecast = CrostonForecaster::forecast([0, 0, 5, 0, 0, 0, 10, 0], 0.2);

    expect($forecast['size'])->toEqualWithDelta(6.0, 1e-12)
        ->and($forecast['interval'])->toEqualWithDelta(3.2, 1e-12)
        ->and($forecast['rate'])->toEqualWithDelta(1.875, 1e-12);
});

test('Croston with a single demand starts from it, and with none the rate is zero', function (): void {
    expect(CrostonForecaster::forecast([0, 0, 0, 8], 0.1)['rate'])->toEqualWithDelta(2.0, 1e-12)
        ->and(CrostonForecaster::forecast([0, 0, 0], 0.1))->toBe(['size' => 0.0, 'interval' => 0.0, 'rate' => 0.0]);
});

test('Croston on a steady daily demand returns that demand', function (): void {
    expect(CrostonForecaster::forecast(array_fill(0, 30, 4), 0.3)['rate'])->toEqualWithDelta(4.0, 1e-12);
});

test('the Croston smoothing factor stays between 0.1 and 0.3', function (float $alpha): void {
    expect(fn () => CrostonForecaster::forecast([1, 0, 1], $alpha))->toThrow(InvalidArgumentException::class);
})->with([0.05, 0.31, 0.9]);
