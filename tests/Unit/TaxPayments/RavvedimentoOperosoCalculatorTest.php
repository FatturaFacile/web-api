<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Database\Seeders\Data\TaxPaymentReferenceData;
use Modules\TaxPaymentCompliance\Domain\Enums\RavvedimentoTier;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Services\DayCountInterestCalculator;
use Modules\TaxPaymentCompliance\Domain\Services\RavvedimentoOperosoCalculator;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\InterestRatePeriod;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\SanctionTierRule;

/**
 * @return list<SanctionTierRule>
 */
function tpTierRules(string $regime): array
{
    $rows = array_filter(TaxPaymentReferenceData::ravvedimentoTiers(), static fn (array $row): bool => $row['regime'] === $regime);

    return array_values(array_map(static fn (array $row): SanctionTierRule => new SanctionTierRule($row['code'], RavvedimentoTier::from($row['tier']), $row['min'], $row['max'], $row['per_day'], $row['fixed']), $rows));
}

/**
 * @return list<InterestRatePeriod>
 */
function tpLegalRates(): array
{
    return array_map(static fn (array $row): InterestRatePeriod => new InterestRatePeriod(CarbonImmutable::parse($row['from']), $row['to'] === null ? null : CarbonImmutable::parse($row['to']), $row['percent']), TaxPaymentReferenceData::legalInterestRates());
}

function tpCalculator(): RavvedimentoOperosoCalculator
{
    return new RavvedimentoOperosoCalculator(new DayCountInterestCalculator);
}

test('a payment within 14 days uses the daily sprint percentage of the 2024 reform', function (): void {
    $result = tpCalculator()->calculate(100_000, CarbonImmutable::parse('2025-03-17'), CarbonImmutable::parse('2025-03-20'), tpTierRules('dlgs_87_2024'), tpLegalRates());

    expect($result->delayDays)->toBe(3)
        ->and($result->tier)->toBe(RavvedimentoTier::Sprint)
        ->and($result->reducedPenaltyPercent)->toBe(0.2499)
        ->and($result->penaltyCents)->toBe(250)
        ->and($result->interestSegments)->toHaveCount(1)
        // 1,000.00 x 2.00% x 3 / 365
        ->and($result->interestCents)->toBe(16)
        ->and($result->totalCents())->toBe(266);
});

test('the interest is split at the calendar year boundary with the 365 / 366 day year and the rate of each year', function (): void {
    $result = tpCalculator()->calculate(100_000, CarbonImmutable::parse('2024-12-16'), CarbonImmutable::parse('2025-01-16'), tpTierRules('dlgs_87_2024'), tpLegalRates());

    expect($result->delayDays)->toBe(31)
        ->and($result->tier)->toBe(RavvedimentoTier::Intermedio)
        ->and($result->penaltyCents)->toBe(1389)
        ->and($result->interestSegments)->toHaveCount(2);

    [$first, $second] = $result->interestSegments;

    expect($first->year)->toBe(2024)->and($first->days)->toBe(15)->and($first->daysInYear)->toBe(366)->and($first->annualPercent)->toBe(2.5)
        ->and($second->year)->toBe(2025)->and($second->days)->toBe(16)->and($second->daysInYear)->toBe(365)->and($second->annualPercent)->toBe(2.0)
        // 102.46 + 87.67
        ->and($result->interestCents)->toBe(190);
});

test('violations before 1 September 2024 keep the 30 percent regime', function (): void {
    $result = tpCalculator()->calculate(100_000, CarbonImmutable::parse('2024-06-17'), CarbonImmutable::parse('2024-07-17'), tpTierRules('legacy_472_1997'), tpLegalRates());

    expect($result->delayDays)->toBe(30)
        ->and($result->tier)->toBe(RavvedimentoTier::Breve)
        ->and($result->reducedPenaltyPercent)->toBe(1.5)
        ->and($result->penaltyCents)->toBe(1500)
        ->and($result->interestCents)->toBe(205);
});

test('a delay of more than two years falls in the last band and crosses three rates', function (): void {
    $result = tpCalculator()->calculate(250_000, CarbonImmutable::parse('2021-01-16'), CarbonImmutable::parse('2023-02-01'), tpTierRules('legacy_472_1997'), tpLegalRates());

    expect($result->tier)->toBe(RavvedimentoTier::Lunghissimo)
        ->and($result->tierRuleCode)->toBe('lunghissimo_over_2y')
        ->and($result->reducedPenaltyPercent)->toBe(5.0)
        ->and($result->penaltyCents)->toBe(12_500)
        ->and(array_values(array_unique(array_map(static fn ($segment): int => $segment->year, $result->interestSegments))))->toBe([2021, 2022, 2023]);
});

test('every band of both regimes is reachable and the bands are contiguous', function (string $regime): void {
    $rules = tpTierRules($regime);

    expect($rules[0]->minDays)->toBe(1);

    foreach ($rules as $index => $rule) {
        if ($index > 0) {
            expect($rule->minDays)->toBe($rules[$index - 1]->maxDays + 1);
        }
    }

    expect(end($rules)->maxDays)->toBeNull();
})->with(['legacy_472_1997', 'dlgs_87_2024']);

test('a payment that is not late or an amount of zero is refused', function (): void {
    expect(fn () => tpCalculator()->calculate(100_000, CarbonImmutable::parse('2025-03-17'), CarbonImmutable::parse('2025-03-17'), tpTierRules('dlgs_87_2024'), tpLegalRates()))
        ->toThrow(TaxPaymentRuleViolation::class);
    expect(fn () => tpCalculator()->calculate(0, CarbonImmutable::parse('2025-03-17'), CarbonImmutable::parse('2025-04-17'), tpTierRules('dlgs_87_2024'), tpLegalRates()))
        ->toThrow(TaxPaymentRuleViolation::class);
});

test('the interest follows a rate that changes during the year', function (): void {
    $rates = [
        new InterestRatePeriod(CarbonImmutable::parse('2025-01-01'), CarbonImmutable::parse('2025-06-30'), 2.0),
        new InterestRatePeriod(CarbonImmutable::parse('2025-07-01'), null, 3.0),
    ];

    $segments = (new DayCountInterestCalculator)->segments(100_000, CarbonImmutable::parse('2025-06-29'), CarbonImmutable::parse('2025-07-02'), $rates);

    expect($segments)->toHaveCount(2)
        ->and($segments[0]->days)->toBe(1)->and($segments[0]->annualPercent)->toBe(2.0)
        ->and($segments[1]->days)->toBe(2)->and($segments[1]->annualPercent)->toBe(3.0);
});

test('a day without a legal rate is refused instead of guessed', function (): void {
    expect(fn () => (new DayCountInterestCalculator)->segments(100_000, CarbonImmutable::parse('2010-01-01'), CarbonImmutable::parse('2010-02-01'), tpLegalRates()))
        ->toThrow(TaxPaymentRuleViolation::class);
});
