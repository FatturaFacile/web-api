<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Domain\Services\ProRataSplitCalculator;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RateInterval;

/**
 * @return list<RateInterval> the Swiss standard rate: 7.7 % until 2023-12-31 (cipher 302), 8.1 % from 2024-01-01 (cipher 303)
 */
function swissStandardRates(): array
{
    return [
        new RateInterval('a', 'CH-STD', CarbonImmutable::parse('2018-01-01'), CarbonImmutable::parse('2023-12-31'), '7.700', '302'),
        new RateInterval('b', 'CH-STD', CarbonImmutable::parse('2024-01-01'), null, '8.100', '303'),
    ];
}

test('an annual contract across the Swiss rate change is split in two lines at the legal cut-off date', function (): void {
    $result = (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2023-07-01'), CarbonImmutable::parse('2024-06-30'), '12000.00', 'CHF');

    expect($result->isSplit)->toBeTrue()
        ->and($result->boundaryDates)->toBe(['2024-01-01'])
        ->and($result->lines)->toHaveCount(2)
        ->and($result->lines[0]->periodStart->toDateString())->toBe('2023-07-01')
        ->and($result->lines[0]->periodEnd->toDateString())->toBe('2023-12-31')
        ->and($result->lines[0]->days)->toBe(184)
        ->and($result->lines[0]->ratePercent)->toBe('7.700')
        ->and($result->lines[0]->estvFormCode)->toBe('302')
        ->and($result->lines[1]->periodStart->toDateString())->toBe('2024-01-01')
        ->and($result->lines[1]->days)->toBe(182)
        ->and($result->lines[1]->ratePercent)->toBe('8.100')
        ->and($result->lines[1]->estvFormCode)->toBe('303');
});

test('the parts always add up to the document amount and the VAT lands on the 0.05 coin', function (): void {
    $result = (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2023-07-01'), CarbonImmutable::parse('2024-06-30'), '12000.00', 'CHF');

    $net = array_sum(array_map(static fn ($line): int => Money::toMinor($line->netAmount), $result->lines));

    expect($net)->toBe(1_200_000)
        ->and(Money::toMinor($result->totalNet))->toBe(1_200_000);

    foreach ($result->lines as $line) {
        expect(Money::toMinor($line->vatAmount) % 5)->toBe(0)
            ->and(Money::toMinor($line->grossAmount))->toBe(Money::toMinor($line->netAmount) + Money::toMinor($line->vatAmount));
    }
});

test('the 30/360 month method of AFC Info 19 shares a 12 month contract in two equal halves', function (): void {
    $result = (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2023-07-01'), CarbonImmutable::parse('2024-06-30'), '12000.00', 'CHF', AllocationMethod::Month30);

    expect($result->lines[0]->units)->toBe(180)
        ->and($result->lines[1]->units)->toBe(180)
        ->and($result->lines[0]->netAmount)->toBe('6000.00')
        ->and($result->lines[1]->netAmount)->toBe('6000.00')
        ->and($result->allocationMethod)->toBe('month_30');
});

test('a period inside one interval is a single line at the rate of the supply', function (): void {
    $result = (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2024-02-01'), CarbonImmutable::parse('2024-02-29'), '100.00', 'CHF');

    expect($result->isSplit)->toBeFalse()
        ->and($result->lines)->toHaveCount(1)
        ->and($result->lines[0]->vatAmount)->toBe('8.10')
        ->and($result->boundaryDates)->toBe([]);
});

test('a one-day supply takes the rate of that day, not the rate of the invoice date', function (): void {
    $result = (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2023-12-31'), CarbonImmutable::parse('2023-12-31'), '1000.00', 'CHF');

    expect($result->lines[0]->ratePercent)->toBe('7.700')
        ->and($result->lines[0]->vatAmount)->toBe('77.00');
});

test('euro amounts keep the cent and a credit note splits with the opposite sign', function (): void {
    $intervals = [
        new RateInterval('a', 'DE-STD', CarbonImmutable::parse('2020-01-01'), CarbonImmutable::parse('2020-06-30'), '19.000'),
        new RateInterval('b', 'DE-STD', CarbonImmutable::parse('2020-07-01'), CarbonImmutable::parse('2020-12-31'), '16.000'),
        new RateInterval('c', 'DE-STD', CarbonImmutable::parse('2021-01-01'), null, '19.000'),
    ];

    $result = (new ProRataSplitCalculator)->split($intervals, CarbonImmutable::parse('2020-06-01'), CarbonImmutable::parse('2021-01-31'), '-1000.00', 'EUR');

    expect($result->lines)->toHaveCount(3)
        ->and(Money::toMinor($result->totalNet))->toBe(-100_000)
        ->and(array_sum(array_map(static fn ($line): int => Money::toMinor($line->netAmount), $result->lines)))->toBe(-100_000)
        ->and($result->lines[1]->ratePercent)->toBe('16.000');
});

test('a gap in the rate history is refused instead of guessing a rate', function (): void {
    expect(fn () => (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2017-06-01'), CarbonImmutable::parse('2018-02-01'), '100.00', 'CHF'))
        ->toThrow(TaxEngineException::class, 'no_rate_for_date');
});

test('an inverted period is refused', function (): void {
    expect(fn () => (new ProRataSplitCalculator)->split(swissStandardRates(), CarbonImmutable::parse('2024-02-01'), CarbonImmutable::parse('2024-01-01'), '100.00', 'CHF'))
        ->toThrow(TaxEngineException::class, 'invalid_period');
});
