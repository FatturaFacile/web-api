<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Compliance\ChEstvSafeHarbourInterestFer27Strategy;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\EntryBuilder;
use Modules\FxHedgingTreasury\Domain\Compliance\ItOic32StrumentiFinanziariDerivatiStrategy;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\DerivativeTerms;
use Modules\FxHedgingTreasury\Domain\Services\ForwardPricer;
use Modules\FxHedgingTreasury\Domain\Services\HedgeEffectivenessCalculator;
use Modules\FxHedgingTreasury\Domain\Services\IsinValidator;
use Modules\FxHedgingTreasury\Domain\Services\MarketSnapshot;
use Modules\FxHedgingTreasury\Domain\Services\RateRuleCalculator;

/**
 * Helpers: the valuation date is 2027-01-01 and the maturity 73 days later, so with a 5% rate DF = 1 / (1 + 0.05 x 73 / 365) = 1 / 1.01.
 */
function fxhTerms(InstrumentType $type = InstrumentType::FxForwardOutright, string $strike = '0.95', ?string $spot = '0.94', string $points = '0.01', ?string $cap = null, ?string $floor = null, string $valueDate = '2027-01-01'): DerivativeTerms
{
    return new DerivativeTerms($type, 'EUR', 'CHF', '100000', $strike, $spot, $points, $cap, $floor, CarbonImmutable::parse($valueDate), CarbonImmutable::parse('2027-01-01')->addDays(73));
}

function fxhMarket(string $forward, string $spot = '0.945', string $toReporting = '1'): MarketSnapshot
{
    return new MarketSnapshot($spot, $forward, '5', $toReporting, true);
}

test('a forward in the money is valued with the discounted forward method', function (): void {
    $valuation = (new ForwardPricer)->value(fxhTerms(), fxhMarket('0.97'), CarbonImmutable::parse('2027-01-01'));

    expect($valuation->daysToMaturity)->toBe(73)
        ->and($valuation->discountFactor)->toBe('0.99009901')
        ->and($valuation->fairValueSellCurrency)->toBe('1980.20')
        ->and($valuation->fairValueReporting)->toBe('1980.20')
        // strike 0.95 equals the inception forward (0.94 + 0.01): the hypothetical derivative moves like the contract
        ->and($valuation->hypotheticalFairValueReporting)->toBe('1980.20');
});

test('a forward out of the money has a negative fair value', function (): void {
    $valuation = (new ForwardPricer)->value(fxhTerms(), fxhMarket('0.93'), CarbonImmutable::parse('2027-01-01'));

    expect($valuation->fairValueSellCurrency)->toBe('-2970.30');
});

test('the fair value is converted to the reporting currency at the rate of the sell currency', function (): void {
    $valuation = (new ForwardPricer)->value(fxhTerms(), fxhMarket('0.97', '0.945', '1.1'), CarbonImmutable::parse('2027-01-01'));

    expect($valuation->fairValueSellCurrency)->toBe('1980.20')->and($valuation->fairValueReporting)->toBe('2178.22');
});

test('the hypothetical derivative uses the inception forward, so an off-market strike shows as ineffectiveness', function (): void {
    // inception forward 0.94 + 0.01 = 0.95, contract strike 0.96: actual = 100000 x 0.01 / 1.01, hypothetical = 100000 x 0.02 / 1.01
    $valuation = (new ForwardPricer)->value(fxhTerms(strike: '0.96'), fxhMarket('0.97'), CarbonImmutable::parse('2027-01-01'));

    expect($valuation->fairValueReporting)->toBe('990.10')->and($valuation->hypotheticalFairValueReporting)->toBe('1980.20');
});

test('a swap adds the near leg with the opposite sign while the near value date lies ahead', function (): void {
    $before = (new ForwardPricer)->value(fxhTerms(InstrumentType::FxSwap, '0.96', '0.94', '0.02', valueDate: '2027-01-10'), fxhMarket('0.97', '0.945'), CarbonImmutable::parse('2027-01-01'));
    $after = (new ForwardPricer)->value(fxhTerms(InstrumentType::FxSwap, '0.96', '0.94', '0.02', valueDate: '2027-01-01'), fxhMarket('0.97', '0.945'), CarbonImmutable::parse('2027-01-01'));

    // far leg 100000 x (0.97 - 0.96) / 1.01 = 990.10; near leg 100000 x (0.945 - 0.94) = 500.00
    expect($after->fairValueReporting)->toBe('990.10')
        ->and($before->fairValueReporting)->toBe('490.10')
        ->and($before->hypotheticalFairValueReporting)->toBe('990.10');
});

test('a collar is valued at its intrinsic value above the cap and below the floor', function (): void {
    $terms = fxhTerms(InstrumentType::FxOptionCollar, '0.95', null, '0', '0.97', '0.93');
    $date = CarbonImmutable::parse('2027-01-01');

    $above = (new ForwardPricer)->value($terms, fxhMarket('0.99'), $date);
    $below = (new ForwardPricer)->value($terms, fxhMarket('0.91'), $date);
    $inside = (new ForwardPricer)->value($terms, fxhMarket('0.95'), $date);

    expect($above->fairValueReporting)->toBe('1980.20')
        ->and($above->hypotheticalFairValueReporting)->toBe('1980.20')
        ->and($below->fairValueReporting)->toBe('-1980.20')
        ->and($inside->fairValueReporting)->toBe('0.00');
});

test('the discount factor is one on the maturity day', function (): void {
    expect((new ForwardPricer)->discountFactor('5', 0))->toStartWith('1.0000');
});

test('the effective portion is the lesser of the derivative and the hypothetical derivative', function (): void {
    $calculator = new HedgeEffectivenessCalculator;

    $under = $calculator->split(HedgePurpose::CashFlowHedge, '100', '120');
    $over = $calculator->split(HedgePurpose::CashFlowHedge, '150', '100');
    $negative = $calculator->split(HedgePurpose::FairValueHedge, '-80', '-100');

    expect($under)->toBe(['effective' => '100.00', 'ineffective' => '0.00', 'offset_ratio' => '83.33', 'within_corridor' => true])
        ->and($over)->toBe(['effective' => '100.00', 'ineffective' => '50.00', 'offset_ratio' => '150.00', 'within_corridor' => false])
        ->and($negative)->toBe(['effective' => '-80.00', 'ineffective' => '0.00', 'offset_ratio' => '80.00', 'within_corridor' => true]);
});

test('opposite directions leave the whole result ineffective and a speculative derivative has no effective portion', function (): void {
    $calculator = new HedgeEffectivenessCalculator;

    expect($calculator->split(HedgePurpose::CashFlowHedge, '100', '-100'))->toBe(['effective' => '0.00', 'ineffective' => '100.00', 'offset_ratio' => '100.00', 'within_corridor' => false])
        ->and($calculator->split(HedgePurpose::SpeculativeNonHedge, '250', '250'))->toBe(['effective' => '0.00', 'ineffective' => '250.00', 'offset_ratio' => null, 'within_corridor' => null])
        ->and($calculator->split(HedgePurpose::CashFlowHedge, '100', '0')['offset_ratio'])->toBeNull();
});

test('a rate rule is the reference rate plus the spread with an optional floor', function (): void {
    expect(RateRuleCalculator::effective(['reference_rate_percent' => '1.5', 'spread_bps' => 125]))->toBe('2.7500')
        ->and(RateRuleCalculator::effective(['reference_rate_percent' => '1.5', 'spread_bps' => 125, 'floor_percent' => '3']))->toBe('3.0000')
        ->and(RateRuleCalculator::effective(['reference_rate_percent' => '-0.5', 'spread_bps' => 100]))->toBe('0.5000')
        ->and(RateRuleCalculator::effective([]))->toBe('0.0000');
});

test('the ISIN check digit is verified', function (): void {
    expect(IsinValidator::isValid('US0378331005'))->toBeTrue()
        ->and(IsinValidator::isValid('DE000BAY0017'))->toBeTrue()
        ->and(IsinValidator::isValid('us0378331005'))->toBeTrue()
        ->and(IsinValidator::isValid('US0378331006'))->toBeFalse()
        ->and(IsinValidator::isValid('US037833100'))->toBeFalse()
        ->and(IsinValidator::isValid('0S0378331005'))->toBeFalse();
});

test('the entry builder flips negative amounts, skips zeros and books the derivative position', function (): void {
    $builder = (new EntryBuilder)->debit(HedgingAccountRole::BankClearing, '-10', 'x')->debit(HedgingAccountRole::BankClearing, '0', 'x');
    $lines = $builder->lines();

    expect($lines)->toHaveCount(1)
        ->and($lines[0]->debit)->toBe('0.00')->and($lines[0]->credit)->toBe('10.00');

    $open = (new EntryBuilder)->position('0', '100', 'p')->lines();
    expect($open)->toHaveCount(1)->and($open[0]->role)->toBe(HedgingAccountRole::DerivativeAsset)->and($open[0]->debit)->toBe('100.00');

    $reduce = (new EntryBuilder)->position('100', '40', 'p')->lines();
    expect($reduce[0]->role)->toBe(HedgingAccountRole::DerivativeAsset)->and($reduce[0]->credit)->toBe('60.00');

    $flip = (new EntryBuilder)->position('100', '-50', 'p')->lines();
    expect($flip)->toHaveCount(2)
        ->and($flip[0]->role)->toBe(HedgingAccountRole::DerivativeAsset)->and($flip[0]->credit)->toBe('100.00')
        ->and($flip[1]->role)->toBe(HedgingAccountRole::DerivativeLiability)->and($flip[1]->credit)->toBe('50.00');

    $liability = (new EntryBuilder)->position('-30', '-80', 'p')->lines();
    expect($liability[0]->role)->toBe(HedgingAccountRole::DerivativeLiability)->and($liability[0]->credit)->toBe('50.00');

    $gain = (new EntryBuilder)->result('25', 'g')->lines();
    $loss = (new EntryBuilder)->result('-25', 'l')->lines();
    expect($gain[0]->role)->toBe(HedgingAccountRole::DerivativeGain)->and($gain[0]->credit)->toBe('25.00')
        ->and($loss[0]->role)->toBe(HedgingAccountRole::DerivativeLoss)->and($loss[0]->debit)->toBe('25.00');
});

test('the resolver picks the strategy of the jurisdiction and refuses any other', function (): void {
    $resolver = new ComplianceStrategyResolver(new ChEstvSafeHarbourInterestFer27Strategy, new ItOic32StrumentiFinanziariDerivatiStrategy);

    expect($resolver->forJurisdiction('ch'))->toBeInstanceOf(ChEstvSafeHarbourInterestFer27Strategy::class)
        ->and($resolver->forJurisdiction('IT'))->toBeInstanceOf(ItOic32StrumentiFinanziariDerivatiStrategy::class)
        ->and($resolver->supports('DE'))->toBeFalse()
        ->and($resolver->supports(' it '))->toBeTrue();

    try {
        $resolver->forJurisdiction('DE');
        $this->fail('Germany has no strategy.');
    } catch (FxHedgingException $exception) {
        expect($exception->errorCode())->toBe('unsupported_jurisdiction');
    }
});
