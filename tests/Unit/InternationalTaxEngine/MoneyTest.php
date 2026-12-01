<?php

declare(strict_types=1);

use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\Money;

test('amounts convert to minor units and back without floating point', function (): void {
    expect(Money::toMinor('1234.5'))->toBe(123450)
        ->and(Money::toMinor('-0.05'))->toBe(-5)
        ->and(Money::toMinor('12.345'))->toBe(1235)
        ->and(Money::fromMinor(-5))->toBe('-0.05')
        ->and(Money::fromMinor(123450))->toBe('1234.50');
});

test('a malformed amount or rate is refused', function (): void {
    expect(fn () => Money::toMinor('12,50'))->toThrow(TaxEngineException::class)
        ->and(fn () => Money::rateMilli('abc'))->toThrow(TaxEngineException::class);
});

test('rates are thousandths of a percent', function (): void {
    expect(Money::rateMilli('7.700'))->toBe(7700)
        ->and(Money::rateMilli('25.5'))->toBe(25500)
        ->and(Money::rateString(8100))->toBe('8.100');
});

test('VAT is rounded half up to the cent and to the 0.05 coin for Swiss francs', function (): void {
    expect(Money::vatOf(100000, 8100))->toBe(8100)
        ->and(Money::vatOf(-100000, 8100))->toBe(-8100)
        ->and(Money::roundVat(8123, 'CHF'))->toBe(8125)
        ->and(Money::roundVat(8122, 'CHF'))->toBe(8120)
        ->and(Money::roundVat(8123, 'EUR'))->toBe(8123);
});

test('the net of a VAT inclusive amount is found with the rate', function (): void {
    expect(Money::netOfGross(10810, 8100))->toBe(10000);
});
