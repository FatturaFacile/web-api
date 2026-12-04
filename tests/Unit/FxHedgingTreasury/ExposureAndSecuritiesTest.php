<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Services\ExposureMatrixBuilder;
use Modules\FxHedgingTreasury\Domain\Services\SecuritiesMath;
use Modules\FxHedgingTreasury\Domain\Services\SensitivityCalculator;

function fxhMatrix(array $items, array $hedges, array $currencies = ['EUR', 'CHF']): array
{
    return (new ExposureMatrixBuilder)->build($items, $hedges, CarbonImmutable::parse('2027-01-15'), 2, 'CHF', $currencies);
}

test('the net exposure is bank + receivables + sales orders - payables - purchase orders per monthly bucket', function (): void {
    $matrix = fxhMatrix([
        ['currency' => 'EUR', 'date' => '2027-01-15', 'kind' => 'bank', 'amount' => '1000'],
        ['currency' => 'EUR', 'date' => '2027-01-20', 'kind' => 'receivable', 'amount' => '5000'],
        ['currency' => 'EUR', 'date' => '2027-02-10', 'kind' => 'sales_order', 'amount' => '2000'],
        ['currency' => 'EUR', 'date' => '2027-02-05', 'kind' => 'payable', 'amount' => '8000'],
        ['currency' => 'EUR', 'date' => '2027-04-30', 'kind' => 'purchase_order', 'amount' => '1000'],
    ], [['currency' => 'EUR', 'date' => '2027-02-20', 'amount' => '3000']]);

    $eur = $matrix['currencies']['EUR'];

    expect($matrix['months'])->toBe(['2027-01', '2027-02', '2027-03'])
        ->and($eur['rows'][0]['net_exposure'])->toBe('6000.00')
        ->and($eur['rows'][0]['bank_balance'])->toBe('1000.00')
        ->and($eur['rows'][0]['receivables'])->toBe('5000.00')
        ->and($eur['rows'][1]['sales_orders'])->toBe('2000.00')
        ->and($eur['rows'][1]['payables'])->toBe('8000.00')
        ->and($eur['rows'][1]['net_exposure'])->toBe('-6000.00')
        ->and($eur['rows'][1]['forward_coverage'])->toBe('3000.00')
        ->and($eur['rows'][1]['uncovered_exposure'])->toBe('-3000.00')
        ->and($eur['rows'][1]['hedge_ratio'])->toBe('50.00')
        ->and($eur['rows'][1]['status'])->toBe('under_hedged')
        // the purchase order beyond the horizon falls in the last bucket
        ->and($eur['rows'][2]['purchase_orders'])->toBe('1000.00')
        ->and($eur['rows'][0]['hedge_ratio'])->toBe('0.00')
        ->and($eur['totals']['net_exposure'])->toBe('-1000.00')
        ->and($eur['totals']['uncovered_exposure'])->toBe('2000.00');
});

test('items dated before the as-of month fall in the first bucket', function (): void {
    $matrix = fxhMatrix([['currency' => 'USD', 'date' => '2026-06-01', 'kind' => 'receivable', 'amount' => '700']], [], ['USD']);

    expect($matrix['currencies']['USD']['rows'][0]['receivables'])->toBe('700.00');
});

test('the hedge ratio classifies a bucket against the policy corridor of 60 to 100 percent', function (): void {
    $payable = [['currency' => 'EUR', 'date' => '2027-01-20', 'kind' => 'payable', 'amount' => '1000']];
    $row = static fn (string $hedge): array => fxhMatrix($payable, [['currency' => 'EUR', 'date' => '2027-01-25', 'amount' => $hedge]])['currencies']['EUR']['rows'][0];

    expect($row('800'))->toMatchArray(['hedge_ratio' => '80.00', 'status' => 'within_policy'])
        ->and($row('1500'))->toMatchArray(['hedge_ratio' => '150.00', 'status' => 'over_hedged'])
        ->and($row('300'))->toMatchArray(['hedge_ratio' => '30.00', 'status' => 'under_hedged'])
        // a position in the same direction as the exposure does not cover it
        ->and($row('-500'))->toMatchArray(['hedge_ratio' => '0.00', 'uncovered_exposure' => '-1500.00']);
});

test('the reporting currency has no hedge ratio and an empty currency has no exposure', function (): void {
    $matrix = fxhMatrix([['currency' => 'CHF', 'date' => '2027-01-20', 'kind' => 'bank', 'amount' => '900']], []);

    expect($matrix['currencies']['CHF']['is_reporting'])->toBeTrue()
        ->and($matrix['currencies']['CHF']['rows'][0]['status'])->toBe('reporting_currency')
        ->and($matrix['currencies']['CHF']['rows'][0]['hedge_ratio'])->toBeNull()
        ->and($matrix['currencies']['EUR']['rows'][0]['status'])->toBe('no_exposure');
});

test('a hedge without any exposure is over-hedged', function (): void {
    $matrix = fxhMatrix([], [['currency' => 'EUR', 'date' => '2027-01-25', 'amount' => '100']]);

    expect($matrix['currencies']['EUR']['rows'][0]['status'])->toBe('over_hedged');
});

test('the sensitivity shows the P&L of the open exposure with and without the hedge and the margin effect', function (): void {
    $result = (new SensitivityCalculator)->simulate([
        'EUR' => ['net_exposure' => '-100000', 'forward_position' => '60000', 'to_reporting_rate' => '0.95', 'operating_margin' => '200000', 'hedge_ratio' => '60.00'],
    ], ['EUR' => '5'], '1000000');

    expect($result['currencies']['EUR'])->toMatchArray([
        'shock_percent' => '5.00', 'unhedged_pnl' => '-4750.00', 'hedged_pnl' => '-1900.00', 'hedge_effect' => '2850.00',
        'margin_impact_unhedged' => '9500.00', 'margin_impact_hedged' => '3800.00',
    ])
        ->and($result['totals']['margin_percent_unhedged'])->toBe('0.95')
        ->and($result['totals']['margin_percent_hedged'])->toBe('0.38')
        ->and($result['totals']['variance_hedged_vs_unhedged'])->toBe('-5700.00')
        ->and($result['totals']['gross_margin_base'])->toBe('1000000.00');
});

test('a currency without a shock is not moved and a zero margin base has no percentage', function (): void {
    $result = (new SensitivityCalculator)->simulate([
        'USD' => ['net_exposure' => '1000', 'forward_position' => '0', 'to_reporting_rate' => '0.9', 'operating_margin' => '0', 'hedge_ratio' => null],
    ], [], '0');

    expect($result['currencies']['USD']['unhedged_pnl'])->toBe('0.00')->and($result['totals']['margin_percent_unhedged'])->toBeNull();
});

test('amounts are in percent of the nominal for bonds and per unit for equities', function (): void {
    expect(SecuritiesMath::amount(AssetClass::GovernmentBond, '100000', '101.5'))->toBe('101500.00')
        ->and(SecuritiesMath::amount(AssetClass::Equity, '10', '50.25'))->toBe('502.50')
        ->and(SecuritiesMath::unrealizedPnl(AssetClass::GovernmentBond, '100000', '100', '101.5'))->toBe('1500.00')
        ->and(SecuritiesMath::unrealizedPnl(AssetClass::Equity, '10', '50', '45'))->toBe('-50.00')
        ->and(SecuritiesMath::averagePrice('100', '10', '100', '12'))->toBe('11.000000')
        ->and(SecuritiesMath::averagePrice('0', '0', '50', '7.5'))->toBe('7.500000');
});

test('the accrued coupon (rateo) of an annual bond runs from the last coupon date', function (): void {
    // coupon period 2027-06-30 .. 2028-06-30 = 366 days, 92 elapsed: 3000 x 92 / 366
    $rateo = SecuritiesMath::accruedInterest(AssetClass::GovernmentBond, '100000', '3', 'annual', CarbonImmutable::parse('2025-01-10'), CarbonImmutable::parse('2030-06-30'), CarbonImmutable::parse('2027-09-30'));

    expect($rateo)->toBe('754.10');
});

test('the accrued coupon of a semiannual bond uses the half-year period', function (): void {
    // period 2027-06-30 .. 2027-12-30 = 183 days, 92 elapsed: 2000 x 92 / 183
    $rateo = SecuritiesMath::accruedInterest(AssetClass::CorporateBond, '100000', '4', 'semiannual', null, CarbonImmutable::parse('2030-06-30'), CarbonImmutable::parse('2027-09-30'));

    expect($rateo)->toBe('1005.46');
});

test('a time deposit accrues simple interest ACT/365 and stops at the maturity', function (): void {
    $purchase = CarbonImmutable::parse('2027-01-01');

    expect(SecuritiesMath::accruedInterest(AssetClass::TimeDeposit, '100000', '3.65', 'at_maturity', $purchase, CarbonImmutable::parse('2027-12-31'), CarbonImmutable::parse('2027-04-11')))->toBe('1000.00')
        ->and(SecuritiesMath::accruedInterest(AssetClass::TimeDeposit, '100000', '3.65', 'at_maturity', $purchase, CarbonImmutable::parse('2027-02-10'), CarbonImmutable::parse('2027-04-11')))->toBe('400.00')
        ->and(SecuritiesMath::accruedInterest(AssetClass::TimeDeposit, '100000', '3.65', 'at_maturity', $purchase, null, $purchase))->toBe('0.00');
});

test('no coupon, no frequency, an equity or a matured bond accrue nothing', function (): void {
    $maturity = CarbonImmutable::parse('2030-06-30');
    $asOf = CarbonImmutable::parse('2027-09-30');

    expect(SecuritiesMath::accruedInterest(AssetClass::GovernmentBond, '1000', null, 'annual', null, $maturity, $asOf))->toBe('0.00')
        ->and(SecuritiesMath::accruedInterest(AssetClass::GovernmentBond, '1000', '3', 'none', null, $maturity, $asOf))->toBe('0.00')
        ->and(SecuritiesMath::accruedInterest(AssetClass::Equity, '1000', '3', 'annual', null, $maturity, $asOf))->toBe('0.00')
        ->and(SecuritiesMath::accruedInterest(AssetClass::GovernmentBond, '1000', '3', 'annual', null, $maturity, CarbonImmutable::parse('2030-06-30')))->toBe('0.00');
});

test('the annual income is the nominal times the coupon and the yield to maturity is approximated on the price', function (): void {
    expect(SecuritiesMath::annualIncome(AssetClass::GovernmentBond, '100000', '3'))->toBe('3000.00')
        ->and(SecuritiesMath::annualIncome(AssetClass::Equity, '100000', '3'))->toBe('0.00')
        ->and(SecuritiesMath::annualIncome(AssetClass::GovernmentBond, '100000', null))->toBe('0.00');

    $ytm = SecuritiesMath::approximateYieldToMaturity('3', '98', CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2029-01-01'));

    expect((float) $ytm)->toBeGreaterThan(4.03)->toBeLessThan(4.05)
        ->and(SecuritiesMath::approximateYieldToMaturity('3', '98', CarbonImmutable::parse('2029-01-01'), CarbonImmutable::parse('2029-01-01')))->toBeNull()
        ->and(SecuritiesMath::approximateYieldToMaturity('3', '98', CarbonImmutable::parse('2027-01-01'), null))->toBeNull();
});
