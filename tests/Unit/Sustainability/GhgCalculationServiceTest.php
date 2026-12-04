<?php

declare(strict_types=1);

use Modules\Sustainability\Services\GhgCalculationService;
use Modules\Sustainability\Support\GhgCategory;

beforeEach(function (): void {
    $this->engine = new GhgCalculationService;
});

it('computes Scope 1 fleet fuel as quantity times the factor with the formula breakdown', function (): void {
    $result = $this->engine->calculate('120.5', '2.62000000', 'l', 1);

    expect($result['co2e_kg'])->toBe('315.7100')
        ->and($result['market_based_co2e_kg'])->toBeNull()
        ->and($result['formula']['expression'])->toBe('120.5000 l x 2.62000000 kgCO2e/l = 315.7100 kgCO2e');
});

it('computes Scope 1 stationary heating from natural gas and heating oil', function (): void {
    expect($this->engine->calculate('1000', '1.97500000', 'm3', 1)['co2e_kg'])->toBe('1975.0000')
        ->and($this->engine->calculate('800', '2.65000000', 'l', 1)['co2e_kg'])->toBe('2120.0000');
});

it('reports Scope 2 location-based and market-based with the residual mix', function (): void {
    $result = $this->engine->calculate('10000', '0.25900000', 'kWh', 2, '0.46000000');

    expect($result['co2e_kg'])->toBe('2590.0000')
        ->and($result['market_based_co2e_kg'])->toBe('4600.0000');
});

it('reports zero market-based Scope 2 for a guarantee of origin while keeping the location-based result', function (): void {
    $result = $this->engine->calculate('10000', '0.12800000', 'kWh', 2, '0.41000000', true);

    expect($result['co2e_kg'])->toBe('1280.0000')
        ->and($result['market_based_co2e_kg'])->toBe('0.0000');
});

it('prefers the supplier factor over the residual mix and falls back to the location factor', function (): void {
    expect($this->engine->marketBased('1000', '0.25', '0.46', false, '0.10'))->toBe('100.0000')
        ->and($this->engine->marketBased('1000', '0.25', '0.46', false, null))->toBe('460.0000')
        ->and($this->engine->marketBased('1000', '0.25', null, false, null))->toBe('250.0000');
});

it('computes Scope 3 travel, procurement spend and freight', function (): void {
    expect($this->engine->calculate('1500', '0.15300000', 'km', 3)['co2e_kg'])->toBe('229.5000')
        ->and($this->engine->calculate('25000', '0.40000000', 'EUR', 3)['co2e_kg'])->toBe('10000.0000')
        ->and($this->engine->tonneKilometres('450', '12000'))->toBe('5400.0000')
        ->and($this->engine->calculate('5400', '0.09600000', 'tkm', 3)['co2e_kg'])->toBe('518.4000');
});

it('computes the intensity per million of revenue, per unit of revenue and per FTE', function (): void {
    $intensity = $this->engine->intensity('50000', '10000000', '25');

    expect($intensity['tco2e_per_million_revenue'])->toBe('5.000')
        ->and($intensity['tco2e_per_revenue'])->toBe('0.000005000')
        ->and($intensity['tco2e_per_fte'])->toBe('2.000');
});

it('returns no intensity without a revenue or an FTE', function (): void {
    $intensity = $this->engine->intensity('50000', null, '0');

    expect($intensity['tco2e_per_million_revenue'])->toBeNull()
        ->and($intensity['tco2e_per_revenue'])->toBeNull()
        ->and($intensity['tco2e_per_fte'])->toBeNull();
});

it('names the GHG categories and picks the default calculation method of an activity', function (): void {
    expect(GhgCategory::codeOf('mobile_combustion'))->toBe('MobileFleet')
        ->and(GhgCategory::codeOf('business_travel'))->toBe('BusinessTravelCat6')
        ->and(GhgCategory::codeOf('capital_goods'))->toBe('CapitalGoods')
        ->and(GhgCategory::scopeCodeOf(2))->toBe('Scope2_IndirectEnergy')
        ->and(GhgCategory::defaultMethod('electricity_grid', 'kWh'))->toBe(GhgCategory::MethodLocationBased)
        ->and(GhgCategory::defaultMethod('purchased_goods', 'EUR'))->toBe(GhgCategory::MethodSpendBased)
        ->and(GhgCategory::defaultMethod('freight_road', 'tkm'))->toBe(GhgCategory::MethodDistanceBased)
        ->and(GhgCategory::defaultMethod('fuel_diesel', 'l'))->toBe(GhgCategory::MethodActivityBased);
});
