<?php

declare(strict_types=1);

use Modules\IntellectualProperty\Domain\Data\RoyaltyPeriod;
use Modules\IntellectualProperty\Domain\Data\RoyaltyTerms;
use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Enums\TierMode;
use Modules\IntellectualProperty\Domain\Enums\WithholdingRegime;
use Modules\IntellectualProperty\Domain\Services\RoyaltyCalculator;

const IP_TIERS = [
    ['min' => 0, 'max' => 100000, 'rate_percent' => 5.0, 'fixed_unit_amount' => null],
    ['min' => 100000, 'max' => 500000, 'rate_percent' => 4.0, 'fixed_unit_amount' => null],
    ['min' => 500000, 'max' => null, 'rate_percent' => 3.0, 'fixed_unit_amount' => null],
];

/**
 * @param  list<array<string, mixed>>  $tiers
 */
function ipTerms(RoyaltyBasis $basis = RoyaltyBasis::TIERED_VOLUME_REVENUE, array $tiers = IP_TIERS, TierMode $mode = TierMode::PROGRESSIVE, float $guarantee = 0.0, ?GuaranteePeriod $period = null, float $advance = 0.0, WithholdingRegime $regime = WithholdingRegime::NONE, float $rate = 0.0): RoyaltyTerms
{
    return new RoyaltyTerms($basis, $mode, $tiers, ['returns' => true, 'unconditional_discounts' => true, 'freight' => false], $guarantee, $period, $advance, $regime, $rate);
}

function ipPeriod(float $gross, float $returns = 0, float $discounts = 0, float $freight = 0, float $units = 0, int $months = 3, float $base = 0, float $unitsBefore = 0, float $earned = 0, bool $settlement = true): RoyaltyPeriod
{
    return new RoyaltyPeriod($gross, $returns, $discounts, $freight, $units, $months, $base, $unitsBefore, $earned, $settlement);
}

it('deducts only the items the agreement allows and charges a flat percentage', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];

    $result = RoyaltyCalculator::fromConfig()->calculate(ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat), ipPeriod(200000, returns: 10000, discounts: 5000, freight: 2000));

    expect($result->deductions)->toBe(15000.0)
        ->and($result->netBase)->toBe(185000.0)
        ->and($result->calculatedRoyalty)->toBe(9250.0)
        ->and($result->tierBreakdown)->toHaveCount(1);
});

it('splits a progressive tier royalty slice by slice and records the breakdown', function (): void {
    $result = RoyaltyCalculator::fromConfig()->calculate(ipTerms(), ipPeriod(250000));

    expect($result->calculatedRoyalty)->toBe(11000.0)
        ->and($result->tierBreakdown)->toHaveCount(2)
        ->and($result->tierBreakdown[0])->toMatchArray(['tier' => 1, 'base' => 100000.0, 'rate_percent' => 5.0, 'amount' => 5000.0])
        ->and($result->tierBreakdown[1])->toMatchArray(['tier' => 2, 'base' => 150000.0, 'rate_percent' => 4.0, 'amount' => 6000.0]);
});

it('evaluates the tiers on the cumulative volume of the year when a statement crosses a threshold', function (): void {
    $result = RoyaltyCalculator::fromConfig()->calculate(ipTerms(), ipPeriod(60000, base: 80000));

    expect($result->calculatedRoyalty)->toBe(2600.0)
        ->and(array_column($result->tierBreakdown, 'amount'))->toBe([1000.0, 1600.0]);
});

it('charges the whole volume at the rate of the bracket reached and trues up the difference', function (): void {
    $calculator = RoyaltyCalculator::fromConfig();

    expect($calculator->calculate(ipTerms(mode: TierMode::WHOLE_VOLUME), ipPeriod(250000))->calculatedRoyalty)->toBe(10000.0)
        ->and($calculator->calculate(ipTerms(mode: TierMode::WHOLE_VOLUME), ipPeriod(60000, base: 80000))->calculatedRoyalty)->toBe(1600.0);
});

it('multiplies the units sold by the fixed amount per unit', function (): void {
    $tiers = [['min' => 0, 'max' => null, 'rate_percent' => null, 'fixed_unit_amount' => 1.25]];

    $result = RoyaltyCalculator::fromConfig()->calculate(ipTerms(RoyaltyBasis::FIXED_PER_UNIT, $tiers), ipPeriod(0, units: 4000));

    expect($result->calculatedRoyalty)->toBe(5000.0)
        ->and($result->units)->toBe(4000.0);
});

it('recoups the advance first, bills the minimum guarantee shortfall and withholds the CDI 5 percent', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];
    $terms = ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, guarantee: 10000, period: GuaranteePeriod::ANNUAL, advance: 20000, regime: WithholdingRegime::CDI_CH_IT_5_PERCENT);

    $result = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(200000, returns: 10000, discounts: 5000));

    expect($result->calculatedRoyalty)->toBe(9250.0)
        ->and($result->advanceRecouped)->toBe(9250.0)
        ->and($result->netAfterRecoupment)->toBe(0.0)
        ->and($result->guaranteeTarget)->toBe(10000.0)
        ->and($result->guaranteeShortfall)->toBe(750.0)
        ->and($result->totalGross)->toBe(750.0)
        ->and($result->withholdingRate)->toBe(5.0)
        ->and($result->withholdingAmount)->toBe(37.5)
        ->and($result->netSettlement)->toBe(712.5);
});

it('recoups only what is left of the advance', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];
    $terms = ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, advance: 3000, regime: WithholdingRegime::CDI_CH_IT_5_PERCENT);

    $result = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(185000));

    expect($result->advanceRecouped)->toBe(3000.0)
        ->and($result->netAfterRecoupment)->toBe(6250.0)
        ->and($result->withholdingAmount)->toBe(312.5)
        ->and($result->netSettlement)->toBe(5937.5);
});

it('checks an annual guarantee only on the statement that closes the year and counts the royalties earned before', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];
    $terms = ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, guarantee: 10000, period: GuaranteePeriod::ANNUAL);

    $open = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(40000, earned: 7000, settlement: false));
    $closing = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(40000, earned: 7000, settlement: true));

    expect($open->guaranteeShortfall)->toBe(0.0)
        ->and($closing->guaranteeShortfall)->toBe(1000.0)
        ->and($closing->totalGross)->toBe(3000.0);
});

it('prorates a quarterly guarantee for shorter statement periods', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];
    $terms = ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, guarantee: 3000, period: GuaranteePeriod::QUARTERLY);

    $monthly = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(10000, months: 1));
    $quarterly = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(10000, months: 3));

    expect($monthly->guaranteeTarget)->toBe(1000.0)
        ->and($monthly->guaranteeShortfall)->toBe(500.0)
        ->and($quarterly->guaranteeTarget)->toBe(3000.0)
        ->and($quarterly->guaranteeShortfall)->toBe(2500.0);
});

it('scales a quarterly guarantee up for statements covering more than one quarter', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];
    $terms = ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, guarantee: 3000, period: GuaranteePeriod::QUARTERLY);

    $semester = RoyaltyCalculator::fromConfig()->calculate($terms, ipPeriod(20000, months: 6));

    expect($semester->guaranteeTarget)->toBe(6000.0)
        ->and($semester->guaranteeShortfall)->toBe(5000.0);
});

it('applies no withholding under the EU directive and the agreement rate for a custom regime', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 10.0, 'fixed_unit_amount' => null]];
    $calculator = RoyaltyCalculator::fromConfig();

    $eu = $calculator->calculate(ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, regime: WithholdingRegime::EU_INTEREST_ROYALTIES_DIRECTIVE, rate: 15), ipPeriod(1000));
    $custom = $calculator->calculate(ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat, regime: WithholdingRegime::CUSTOM, rate: 12.5), ipPeriod(1000));

    expect($eu->withholdingAmount)->toBe(0.0)
        ->and($eu->netSettlement)->toBe(100.0)
        ->and($custom->withholdingRate)->toBe(12.5)
        ->and($custom->withholdingAmount)->toBe(12.5);
});

it('never lets a period with returns above the sales produce a negative base', function (): void {
    $flat = [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]];

    $result = RoyaltyCalculator::fromConfig()->calculate(ipTerms(RoyaltyBasis::NET_SALES_PERCENTAGE, $flat), ipPeriod(1000, returns: 5000));

    expect($result->netBase)->toBe(0.0)
        ->and($result->calculatedRoyalty)->toBe(0.0);
});
