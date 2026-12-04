<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Services\InverseNormal;

test('the inverse normal reproduces the textbook quantiles', function (float $probability, float $expected): void {
    expect(InverseNormal::quantile($probability))->toEqualWithDelta($expected, 1e-6);
})->with([
    'median' => [0.5, 0.0],
    '84.13 %' => [0.8413447460685429, 1.0],
    '90 %' => [0.90, 1.2815516],
    '95 %' => [0.95, 1.6448536],
    '97.5 %' => [0.975, 1.9599640],
    '99 %' => [0.99, 2.3263479],
    '99.9 %' => [0.999, 3.0902323],
    'lower tail 1 %' => [0.01, -2.3263479],
    'lower tail 0.1 %' => [0.001, -3.0902323],
]);

test('the inverse normal is symmetric around the median and increasing', function (): void {
    $previous = -INF;

    foreach ([0.001, 0.02, 0.1, 0.3, 0.5, 0.7, 0.9, 0.98, 0.999] as $probability) {
        $z = InverseNormal::quantile($probability);

        expect($z)->toBeGreaterThan($previous)
            ->and(InverseNormal::quantile(1.0 - $probability))->toEqualWithDelta(-$z, 1e-7);
        $previous = $z;
    }
});

test('the probability must be strictly between 0 and 1', function (float $probability): void {
    expect(fn () => InverseNormal::quantile($probability))->toThrow(InvalidArgumentException::class);
})->with([0.0, 1.0, -0.1, 1.5]);

test('a service level in percent becomes its z-score and the extremes stay finite', function (): void {
    expect(InverseNormal::zScoreForServiceLevel(95.0))->toEqualWithDelta(1.6448536, 1e-6)
        ->and(InverseNormal::zScoreForServiceLevel(99.9999))->toBeFinite()
        ->and(InverseNormal::zScoreForServiceLevel(100.0))->toBeFinite()
        ->and(InverseNormal::zScoreForServiceLevel(0.0))->toBeFinite();
});
