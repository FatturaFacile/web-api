<?php

declare(strict_types=1);

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\BreachDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\FxCorridorEvaluator;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\MarginCalculator;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\PriceCalculator;

it('rounds half up away from zero on exact decimals', function (): void {
    expect(Decimal::round('1.005', 2))->toBe('1.01')
        ->and(Decimal::round('-1.005', 2))->toBe('-1.01')
        ->and(Decimal::round('2.5', 0))->toBe('3')
        ->and(Decimal::round('2.4999', 0))->toBe('2')
        ->and(Decimal::of('0.1', 4))->toBe('0.1000')
        ->and(Decimal::of(null, 2))->toBe('0.00')
        ->and(Decimal::of('1.0E-6', 6))->toBe('0.000001');
});

it('finds the grid points around a value', function (): void {
    expect(Decimal::floorToStep('47.83', '0.05', 2))->toBe('47.80')
        ->and(Decimal::ceilToStep('47.81', '0.05', 2))->toBe('47.85')
        ->and(Decimal::ceilToStep('47.80', '0.05', 2))->toBe('47.80')
        ->and(Decimal::ceilToStep('47.0004', '1', 2))->toBe('48.00');
});

it('treats text that is not a number as zero instead of failing', function (): void {
    expect(Decimal::plain('abc'))->toBe('0')->and(Decimal::plain(''))->toBe('0')->and(Decimal::plain('+3.5'))->toBe('3.5');
});

it('computes the raw price from the base, the pegged rate and the markup', function (): void {
    $calculator = new PriceCalculator;

    expect($calculator->rawPrice('100', '0.95', '5'))->toBe('99.75000000')
        ->and($calculator->rawPrice('100', '0.9500', '0'))->toBe('95.00000000')
        ->and($calculator->rawPrice('80.5', '1.0789', '12.5'))->toBe('97.70788125');
});

it('computes the net price after the line discount and the price for a margin', function (): void {
    $calculator = new PriceCalculator;

    expect($calculator->netUnitPrice('200', '10'))->toBe('180.00000000')
        ->and($calculator->netUnitPrice('200', '0'))->toBe('200.00000000')
        ->and($calculator->priceForMargin('80', '20'))->toBe('100.00000000')
        ->and($calculator->priceForMargin('80', '100'))->toBeNull();
});

it('computes the margin of a line against its converted cost', function (): void {
    $margins = new MarginCalculator;

    expect($margins->marginPercent('100', '80'))->toBe('20.0000')
        ->and($margins->marginPercent('100', '100'))->toBe('0.0000')
        ->and($margins->marginPercent('100', '120'))->toBe('-20.0000')
        ->and($margins->marginPercent('0', '10'))->toBeNull()
        ->and($margins->marginPercent('3', '1'))->toBe('66.6667');
});

it('tells when the margin is below the required minimum', function (): void {
    $margins = new MarginCalculator;

    expect($margins->isBelow('19.9999', '20', '80'))->toBeTrue()
        ->and($margins->isBelow('20.0000', '20', '80'))->toBeFalse()
        ->and($margins->isBelow(null, '20', '80'))->toBeTrue()
        ->and($margins->isBelow(null, '20', '0'))->toBeFalse();
});

it('builds the corridor around the reference rate', function (): void {
    $bounds = (new FxCorridorEvaluator)->bounds('0.95', '2.5', '2.5');

    expect($bounds)->toBe(['lower' => '0.926250', 'upper' => '0.973750']);
});

it('detects the side of the corridor the spot rate left, the bounds being inside', function (string $spot, ?BreachDirection $expected): void {
    expect((new FxCorridorEvaluator)->breach($spot, '0.95', '2.5', '2.5'))->toBe($expected);
})->with([
    'inside' => ['0.9500', null],
    'on the upper bound' => ['0.97375', null],
    'just above the upper bound' => ['0.973751', BreachDirection::ABOVE_UPPER],
    'on the lower bound' => ['0.92625', null],
    'just below the lower bound' => ['0.926249', BreachDirection::BELOW_LOWER],
    'far above' => ['1.10', BreachDirection::ABOVE_UPPER],
]);

it('supports different tolerances on the two sides', function (): void {
    $evaluator = new FxCorridorEvaluator;

    expect($evaluator->breach('0.9600', '0.95', '1', '5'))->toBeNull()
        ->and($evaluator->breach('0.9400', '0.95', '1', '5'))->toBe(BreachDirection::BELOW_LOWER);
});

it('measures the deviation of the spot rate from the reference in percent', function (): void {
    $evaluator = new FxCorridorEvaluator;

    expect($evaluator->deviationPercent('0.9737', '0.95'))->toBe('2.4947')
        ->and($evaluator->deviationPercent('0.9025', '0.95'))->toBe('-5.0000')
        ->and($evaluator->deviationPercent('1', '0'))->toBe('0.0000');
});

it('counts a day outside the corridor and resets on a day inside', function (): void {
    $evaluator = new FxCorridorEvaluator;

    expect($evaluator->nextStreak(0, BreachDirection::ABOVE_UPPER))->toBe(['streak' => 1, 'direction' => BreachDirection::ABOVE_UPPER])
        ->and($evaluator->nextStreak(2, BreachDirection::ABOVE_UPPER))->toBe(['streak' => 3, 'direction' => BreachDirection::ABOVE_UPPER])
        ->and($evaluator->nextStreak(2, BreachDirection::BELOW_LOWER))->toBe(['streak' => 3, 'direction' => BreachDirection::BELOW_LOWER])
        ->and($evaluator->nextStreak(5, null))->toBe(['streak' => 0, 'direction' => null]);
});
