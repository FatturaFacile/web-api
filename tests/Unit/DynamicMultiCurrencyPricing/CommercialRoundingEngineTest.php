<?php

declare(strict_types=1);

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\CommercialRoundingEngine;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingSpec;

function rounder(RoundingStrategy $strategy, RoundingDirection $direction = RoundingDirection::NEAREST, ?string $step = null, int $places = 2, array $tiers = []): Closure
{
    $spec = new RoundingSpec($strategy, $direction, $step, $places, $tiers);

    return static fn (string $raw): string => (new CommercialRoundingEngine)->round($raw, $spec);
}

it('rounds to the Swiss 5 Rappen grid, half up', function (string $raw, string $expected): void {
    expect(rounder(RoundingStrategy::SWISS_5_RAPPEN)($raw))->toBe($expected);
})->with([
    ['47.83', '47.85'],
    ['47.82', '47.80'],
    ['47.825', '47.85'],
    ['47.8249', '47.80'],
    ['0.02', '0.00'],
    ['0.025', '0.05'],
    ['19.975', '20.00'],
    ['100', '100.00'],
    ['0', '0.00'],
]);

it('keeps the Swiss grid when the price is always rounded up or down', function (): void {
    expect(rounder(RoundingStrategy::SWISS_5_RAPPEN, RoundingDirection::UP)('47.81'))->toBe('47.85')
        ->and(rounder(RoundingStrategy::SWISS_5_RAPPEN, RoundingDirection::UP)('47.80'))->toBe('47.80')
        ->and(rounder(RoundingStrategy::SWISS_5_RAPPEN, RoundingDirection::DOWN)('47.84'))->toBe('47.80')
        ->and(rounder(RoundingStrategy::SWISS_5_RAPPEN, RoundingDirection::DOWN)('47.85'))->toBe('47.85');
});

it('applies the psychological ending to the nearest whole amount', function (RoundingStrategy $strategy, string $raw, string $expected): void {
    expect(rounder($strategy)($raw))->toBe($expected);
})->with([
    'the issue example on .90' => [RoundingStrategy::PSYCHOLOGICAL_90, '47.83', '47.90'],
    'the issue example on .95' => [RoundingStrategy::PSYCHOLOGICAL_95, '47.83', '47.95'],
    'the issue example on .99' => [RoundingStrategy::PSYCHOLOGICAL_99, '47.83', '47.99'],
    'closer to the lower ending' => [RoundingStrategy::PSYCHOLOGICAL_90, '47.30', '46.90'],
    'a tie goes up' => [RoundingStrategy::PSYCHOLOGICAL_90, '47.40', '47.90'],
    'already on the ending' => [RoundingStrategy::PSYCHOLOGICAL_90, '47.90', '47.90'],
    'a large amount' => [RoundingStrategy::PSYCHOLOGICAL_99, '1234.12', '1233.99'],
    'a price under 1.00 keeps the cent' => [RoundingStrategy::PSYCHOLOGICAL_90, '0.456', '0.46'],
]);

it('moves a psychological price only up or only down on request', function (): void {
    expect(rounder(RoundingStrategy::PSYCHOLOGICAL_90, RoundingDirection::UP)('47.91'))->toBe('48.90')
        ->and(rounder(RoundingStrategy::PSYCHOLOGICAL_90, RoundingDirection::UP)('47.90'))->toBe('47.90')
        ->and(rounder(RoundingStrategy::PSYCHOLOGICAL_90, RoundingDirection::UP)('47.9004'))->toBe('48.90')
        ->and(rounder(RoundingStrategy::PSYCHOLOGICAL_90, RoundingDirection::DOWN)('47.89'))->toBe('46.90')
        ->and(rounder(RoundingStrategy::PSYCHOLOGICAL_95, RoundingDirection::DOWN)('1.00'))->toBe('0.95');
});

it('rounds to the cent half up', function (string $raw, string $expected): void {
    expect(rounder(RoundingStrategy::HALF_UP_2_DECIMALS)($raw))->toBe($expected);
})->with([['1.005', '1.01'], ['1.004', '1.00'], ['2.675', '2.68'], ['10', '10.00'], ['0.0049', '0.00']]);

it('keeps four decimals for industrial component prices', function (string $raw, string $expected): void {
    expect(rounder(RoundingStrategy::INDUSTRIAL_4_DECIMALS, places: 4)($raw))->toBe($expected);
})->with([['0.123456', '0.1235'], ['0.12344', '0.1234'], ['0.00005', '0.0001'], ['12', '12.0000'], ['0.00004', '0.0000']]);

it('rounds to the multiples of a custom step', function (string $raw, string $step, string $expected): void {
    expect(rounder(RoundingStrategy::CUSTOM_STEP, step: $step)($raw))->toBe($expected);
})->with([
    ['10.12', '0.25', '10.00'],
    ['10.13', '0.25', '10.25'],
    ['102.4', '5.0000', '100.00'],
    ['102.5', '5.0000', '105.00'],
    ['7.3', '0.5', '7.50'],
    ['0.0123', '0.005', '0.010'],
]);

it('refuses a custom step profile without a positive step', function (): void {
    expect(fn () => rounder(RoundingStrategy::CUSTOM_STEP)('10.00'))->toThrow(FxPricingException::class)
        ->and(fn () => rounder(RoundingStrategy::CUSTOM_STEP, step: '0')('10.00'))->toThrow(FxPricingException::class);
});

it('applies the rounding rule of the price tier the amount falls in', function (string $raw, string $expected, string $applied): void {
    $tiers = [
        ['from' => '0', 'to' => '10', 'strategy' => 'HALF_UP_2_DECIMALS'],
        ['from' => '10', 'to' => '100', 'strategy' => 'PSYCHOLOGICAL_90'],
        ['from' => '100', 'to' => null, 'strategy' => 'CUSTOM_STEP', 'step_value' => '5.0000'],
    ];
    $spec = new RoundingSpec(RoundingStrategy::SWISS_5_RAPPEN, tiers: $tiers);
    $result = (new CommercialRoundingEngine)->explain($raw, $spec);

    expect($result->rounded)->toBe($expected)->and($result->appliedStrategy)->toBe($applied)->and($result->tierApplied)->toBeTrue();
})->with([
    'below 10 the cent' => ['9.996', '10.00', 'HALF_UP_2_DECIMALS'],
    'in the lower tier' => ['4.234', '4.23', 'HALF_UP_2_DECIMALS'],
    'from 10 the .90 ending (lower bound inclusive)' => ['10', '9.90', 'PSYCHOLOGICAL_90'],
    'in the middle tier' => ['47.83', '47.90', 'PSYCHOLOGICAL_90'],
    'from 100 steps of five (lower bound inclusive)' => ['100', '100.00', 'CUSTOM_STEP'],
    'in the upper tier' => ['102.6', '105.00', 'CUSTOM_STEP'],
    'in the open ended tier' => ['100000.4', '100000.00', 'CUSTOM_STEP'],
]);

it('falls back to the strategy of the profile when no tier matches', function (): void {
    $spec = new RoundingSpec(RoundingStrategy::SWISS_5_RAPPEN, tiers: [['from' => '10', 'to' => '20', 'strategy' => 'HALF_UP_2_DECIMALS']]);
    $result = (new CommercialRoundingEngine)->explain('5.03', $spec);

    expect($result->rounded)->toBe('5.05')->and($result->appliedStrategy)->toBe('SWISS_5_RAPPEN')->and($result->tierApplied)->toBeFalse();
});

it('refuses a tier with an unknown strategy', function (): void {
    $spec = new RoundingSpec(RoundingStrategy::SWISS_5_RAPPEN, tiers: [['from' => '0', 'to' => null, 'strategy' => 'NOPE']]);

    expect(fn () => (new CommercialRoundingEngine)->round('5.03', $spec))->toThrow(FxPricingException::class);
});

it('explains the distance between the raw and the commercial price', function (): void {
    $result = (new CommercialRoundingEngine)->explain('47.83', new RoundingSpec(RoundingStrategy::SWISS_5_RAPPEN));

    expect($result->toArray())->toBe([
        'raw' => '47.8300',
        'rounded' => '47.85',
        'delta' => '0.0200',
        'delta_percent' => '0.0418',
        'applied_strategy' => 'SWISS_5_RAPPEN',
        'tier_applied' => false,
    ]);
});

it('keeps the sign of a negative amount (credit lines)', function (): void {
    expect(rounder(RoundingStrategy::SWISS_5_RAPPEN)('-47.83'))->toBe('-47.85')
        ->and(rounder(RoundingStrategy::PSYCHOLOGICAL_90)('-47.83'))->toBe('-47.90');
});
