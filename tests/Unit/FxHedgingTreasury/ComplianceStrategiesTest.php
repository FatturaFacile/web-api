<?php

declare(strict_types=1);

use Modules\FxHedgingTreasury\Domain\Compliance\ChEstvSafeHarbourInterestFer27Strategy;
use Modules\FxHedgingTreasury\Domain\Compliance\DerivativeAccountingContext;
use Modules\FxHedgingTreasury\Domain\Compliance\ItOic32StrumentiFinanziariDerivatiStrategy;
use Modules\FxHedgingTreasury\Domain\Compliance\ProposedEntryLine;
use Modules\FxHedgingTreasury\Domain\Compliance\RateCheckInput;
use Modules\FxHedgingTreasury\Domain\Compliance\SettlementAccountingContext;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;

/**
 * @param  list<ProposedEntryLine>  $lines
 * @return array<string, string> role => debit - credit
 */
function fxhNet(array $lines): array
{
    $net = [];

    foreach ($lines as $line) {
        $net[$line->role->value] = bcadd($net[$line->role->value] ?? '0', bcsub($line->debit, $line->credit, 2), 2);
    }

    return $net;
}

/**
 * @param  list<ProposedEntryLine>  $lines
 */
function fxhBalanced(array $lines): bool
{
    $debit = '0';
    $credit = '0';

    foreach ($lines as $line) {
        $debit = bcadd($debit, $line->debit, 2);
        $credit = bcadd($credit, $line->credit, 2);
    }

    return $lines !== [] && bccomp($debit, $credit, 2) === 0;
}

function fxhCheck(string $applied, SafeHarbourDirection $direction, ?string $min, ?string $max, string $currency = 'CHF', bool $known = true): RateCheckInput
{
    return new RateCheckInput($applied, $direction, $currency, 2027, '1000000', '1', $min, $max, 'Circular 2027', $known);
}

test('IT: a cash flow hedge books the effective portion to the reserve net of deferred tax and the rest to the income statement', function (): void {
    $lines = (new ItOic32StrumentiFinanziariDerivatiStrategy)->valuationEntries(new DerivativeAccountingContext(HedgePurpose::CashFlowHedge, '0', '1000', '800', '200', 'MtM'));

    // tax 24% of 800 = 192, reserve net 608, ineffective 200 = revaluation of derivatives (D.18.d)
    expect(fxhNet($lines))->toBe([
        'derivative_asset' => '1000.00', 'cash_flow_hedge_reserve' => '-608.00', 'deferred_tax_liability' => '-192.00', 'derivative_gain' => '-200.00',
    ])->and(fxhBalanced($lines))->toBeTrue();
});

test('IT: a falling cash flow hedge reduces the reserve and writes the ineffective loss to D.19.d', function (): void {
    $lines = (new ItOic32StrumentiFinanziariDerivatiStrategy)->valuationEntries(new DerivativeAccountingContext(HedgePurpose::CashFlowHedge, '1000', '400', '-500', '-100', 'MtM'));

    expect(fxhNet($lines))->toBe([
        'derivative_asset' => '-600.00', 'cash_flow_hedge_reserve' => '380.00', 'deferred_tax_liability' => '120.00', 'derivative_loss' => '100.00',
    ])->and(fxhBalanced($lines))->toBeTrue();
});

test('IT: a fair value hedge and a speculative derivative go to the income statement', function (): void {
    $strategy = new ItOic32StrumentiFinanziariDerivatiStrategy;
    $fairValue = $strategy->valuationEntries(new DerivativeAccountingContext(HedgePurpose::FairValueHedge, '0', '500', '400', '100', 'MtM'));
    $speculative = $strategy->valuationEntries(new DerivativeAccountingContext(HedgePurpose::SpeculativeNonHedge, '0', '-300', '0', '-300', 'MtM'));

    // derivative +500, gain 500, hedged item adjustment 400 against a loss of 400: net result 100 = the ineffective portion
    expect(fxhNet($fairValue))->toBe(['derivative_asset' => '500.00', 'derivative_gain' => '-500.00', 'hedged_item_adjustment' => '-400.00', 'derivative_loss' => '400.00'])
        ->and(fxhBalanced($fairValue))->toBeTrue()
        ->and(fxhNet($speculative))->toBe(['derivative_liability' => '-300.00', 'derivative_loss' => '300.00'])
        ->and(fxhBalanced($speculative))->toBeTrue()
        ->and($strategy->valuationEntries(new DerivativeAccountingContext(HedgePurpose::CashFlowHedge, '100', '100', '0', '0', 'none')))->toBe([]);
});

test('IT: the settlement releases the carrying amount of the share and the recycling empties the reserve of the share', function (): void {
    $strategy = new ItOic32StrumentiFinanziariDerivatiStrategy;
    $context = new SettlementAccountingContext(HedgePurpose::CashFlowHedge, '0.5', '1000', '800', '450', 'Settle');

    $settlement = $strategy->settlementEntries($context);
    $recycling = $strategy->recyclingEntries($context);

    // carrying share 500 released, cash 450, difference -50 is a realised loss
    expect(fxhNet($settlement))->toBe(['derivative_asset' => '-500.00', 'bank_clearing' => '450.00', 'realized_fx_result' => '50.00'])
        ->and(fxhBalanced($settlement))->toBeTrue()
        // reserve share 400: tax 96, reserve net 304
        ->and(fxhNet($recycling))->toBe(['cash_flow_hedge_reserve' => '304.00', 'deferred_tax_liability' => '96.00', 'realized_fx_result' => '-400.00'])
        ->and(fxhBalanced($recycling))->toBeTrue()
        ->and($strategy->recyclingEntries(new SettlementAccountingContext(HedgePurpose::SpeculativeNonHedge, '1', '10', '0', '5', 'x')))->toBe([]);
});

test('IT: the notes report the derivatives, the hierarchy and the movement of the reserve', function (): void {
    $disclosure = (new ItOic32StrumentiFinanziariDerivatiStrategy)->disclosure([
        ['contract_code' => 'A', 'fair_value' => '1000.00', 'buy_currency' => 'EUR', 'sell_currency' => 'CHF', 'notional_amount' => '50000.00', 'hierarchy_level' => 'level_2', 'hedge_purpose' => 'cash_flow_hedge', 'reserve_opening' => '100', 'reserve_movement' => '200', 'reserve_closing' => '300'],
        ['contract_code' => 'B', 'fair_value' => '-400.00', 'buy_currency' => 'EUR', 'sell_currency' => 'CHF', 'notional_amount' => '20000.00', 'hierarchy_level' => 'level_3', 'hedge_purpose' => 'speculative_non_hedge'],
    ], 2027);

    expect($disclosure['standard'])->toBe('OIC 32')
        ->and($disclosure['positive_fair_value_total'])->toBe('1000.00')
        ->and($disclosure['negative_fair_value_total'])->toBe('-400.00')
        ->and($disclosure['net_fair_value_total'])->toBe('600.00')
        ->and($disclosure['notional_by_pair'])->toBe(['EUR/CHF' => '70000.00'])
        ->and($disclosure['fair_value_hierarchy'])->toBe(['level_1' => 0, 'level_2' => 1, 'level_3' => 1])
        ->and($disclosure['cash_flow_hedge_reserve'])->toMatchArray(['balance_sheet_reference' => 'SP A.VII', 'opening' => '100.00', 'increase' => '200.00', 'release' => '0.00', 'closing' => '300.00', 'deferred_tax_on_closing' => '72.00'])
        ->and($disclosure['income_statement_references'])->toBe(['revaluations' => 'CE D.18.d', 'write_downs' => 'CE D.19.d']);
});

test('IT: withholding on intercompany interest depends on the residence and the association of the payee', function (): void {
    $strategy = new ItOic32StrumentiFinanziariDerivatiStrategy;

    expect($strategy->withholdingOnIntercompanyInterest('1000', 'IT', true)->toArray())->toBe(['rate_percent' => '0.00', 'amount' => '0.00', 'basis_code' => 'it_interest_resident_no_withholding'])
        ->and($strategy->withholdingOnIntercompanyInterest('1000', 'CH', false)->toArray())->toBe(['rate_percent' => '26.00', 'amount' => '260.00', 'basis_code' => 'it_interest_non_resident_26'])
        ->and($strategy->withholdingOnIntercompanyInterest('1000', 'CH', true)->toArray())->toBe(['rate_percent' => '0.00', 'amount' => '0.00', 'basis_code' => 'it_interest_associated_directive']);
});

test('IT: securities income bears 12.5% on government bonds and 26% on the other classes', function (): void {
    $strategy = new ItOic32StrumentiFinanziariDerivatiStrategy;

    expect($strategy->withholdingOnSecurityIncome(AssetClass::GovernmentBond, '1000')->toArray())->toMatchArray(['rate_percent' => '12.50', 'amount' => '125.00'])
        ->and($strategy->withholdingOnSecurityIncome(AssetClass::CorporateBond, '1000')->toArray())->toMatchArray(['rate_percent' => '26.00', 'amount' => '260.00'])
        ->and($strategy->withholdingOnSecurityIncome(AssetClass::Equity, '1000')->amount)->toBe('260.00')
        ->and($strategy->carryingAmount(HedgePurpose::SpeculativeNonHedge, '500', false))->toBe('500.00');
});

test('IT: the Italian strategy has no safe harbour', function (): void {
    $verdict = (new ItOic32StrumentiFinanziariDerivatiStrategy)->validateIntercompanyRate(fxhCheck('1.0', SafeHarbourDirection::AdvanceToRelated, null, null));

    expect($verdict->status)->toBe(SafeHarbourStatus::NotApplicable)->and($verdict->messageCode)->toBe('it_no_safe_harbour');
});

test('CH: an advance to a related party below the minimum rate is a breach with the 35% withholding tax at risk', function (): void {
    $verdict = (new ChEstvSafeHarbourInterestFer27Strategy)->validateIntercompanyRate(fxhCheck('1.0', SafeHarbourDirection::AdvanceToRelated, '1.5', null));

    // gap 0.5% of 1,000,000 for one year = 5,000; 35% = 1,750; grossed up 5,000 x 35 / 65 = 2,692.31
    expect($verdict->status)->toBe(SafeHarbourStatus::Breach)
        ->and($verdict->delta)->toBe('-0.5000')
        ->and($verdict->referenceRate)->toBe('1.5000')
        ->and($verdict->hiddenDistributionBase)->toBe('5000.00')
        ->and($verdict->withholdingTaxRate)->toBe('35.00')
        ->and($verdict->withholdingTaxAmount)->toBe('1750.00')
        ->and($verdict->withholdingTaxGrossedUp)->toBe('2692.31')
        ->and($verdict->messageCode)->toBe('safe_harbour_breach_min_lending')
        ->and($verdict->toArray()['circular_reference'])->toBe('Circular 2027');
});

test('CH: a rate on or above the minimum passes', function (): void {
    $verdict = (new ChEstvSafeHarbourInterestFer27Strategy)->validateIntercompanyRate(fxhCheck('2.0', SafeHarbourDirection::AdvanceToRelated, '1.5', null));

    expect($verdict->status)->toBe(SafeHarbourStatus::Compliant)->and($verdict->delta)->toBe('0.5000')->and($verdict->hiddenDistributionBase)->toBe('0.00')->and($verdict->withholdingTaxAmount)->toBe('0.00');
});

test('CH: a loan from a related party above the maximum deductible rate is a breach, in CHF and in EUR', function (): void {
    $strategy = new ChEstvSafeHarbourInterestFer27Strategy;

    $chf = $strategy->validateIntercompanyRate(fxhCheck('3.0', SafeHarbourDirection::LoanFromRelated, null, '2.5'));
    $eur = $strategy->validateIntercompanyRate(fxhCheck('2.0', SafeHarbourDirection::LoanFromRelated, null, '2.5', 'EUR'));
    $eurBreach = $strategy->validateIntercompanyRate(fxhCheck('4.0', SafeHarbourDirection::LoanFromRelated, null, '3.0', 'EUR'));

    expect($chf->status)->toBe(SafeHarbourStatus::Breach)->and($chf->delta)->toBe('-0.5000')->and($chf->messageCode)->toBe('safe_harbour_breach_max_borrowing')->and($chf->hiddenDistributionBase)->toBe('5000.00')
        ->and($eur->status)->toBe(SafeHarbourStatus::Compliant)->and($eur->delta)->toBe('0.5000')
        ->and($eurBreach->status)->toBe(SafeHarbourStatus::Breach)->and($eurBreach->hiddenDistributionBase)->toBe('10000.00')->and($eurBreach->withholdingTaxAmount)->toBe('3500.00');
});

test('CH: the tolerance accepts a small deviation', function (): void {
    config(['fx_hedging.ch.safe_harbour_tolerance' => '0.10']);
    $strategy = new ChEstvSafeHarbourInterestFer27Strategy;

    expect($strategy->validateIntercompanyRate(fxhCheck('1.45', SafeHarbourDirection::AdvanceToRelated, '1.5', null))->status)->toBe(SafeHarbourStatus::Compliant)
        ->and($strategy->validateIntercompanyRate(fxhCheck('1.35', SafeHarbourDirection::AdvanceToRelated, '1.5', null))->status)->toBe(SafeHarbourStatus::Breach);
});

test('CH: an unknown or missing limit is reported as a missing rate', function (): void {
    $strategy = new ChEstvSafeHarbourInterestFer27Strategy;

    expect($strategy->validateIntercompanyRate(fxhCheck('2', SafeHarbourDirection::AdvanceToRelated, '1.5', null, known: false))->status)->toBe(SafeHarbourStatus::MissingRate)
        ->and($strategy->validateIntercompanyRate(fxhCheck('2', SafeHarbourDirection::LoanFromRelated, '1.5', null))->messageCode)->toBe('safe_harbour_rate_missing');
});

test('CH: Art. 960b CO carries a speculative derivative without observable market at no more than zero', function (): void {
    $strategy = new ChEstvSafeHarbourInterestFer27Strategy;

    expect($strategy->carryingAmount(HedgePurpose::SpeculativeNonHedge, '500', false))->toBe('0.00')
        ->and($strategy->carryingAmount(HedgePurpose::SpeculativeNonHedge, '-300', false))->toBe('-300.00')
        ->and($strategy->carryingAmount(HedgePurpose::SpeculativeNonHedge, '500', true))->toBe('500.00')
        ->and($strategy->carryingAmount(HedgePurpose::CashFlowHedge, '500', false))->toBe('500.00');
});

test('CH: FER 27 defers the effective portion of a cash flow hedge in a balance sheet account', function (): void {
    $strategy = new ChEstvSafeHarbourInterestFer27Strategy;
    $lines = $strategy->valuationEntries(new DerivativeAccountingContext(HedgePurpose::CashFlowHedge, '0', '1000', '800', '200', 'MtM'));
    $recycling = $strategy->recyclingEntries(new SettlementAccountingContext(HedgePurpose::CashFlowHedge, '0.5', '1000', '800', '450', 'x'));

    expect(fxhNet($lines))->toBe(['derivative_asset' => '1000.00', 'deferred_hedge_result' => '-800.00', 'derivative_gain' => '-200.00'])
        ->and(fxhBalanced($lines))->toBeTrue()
        ->and(fxhNet($recycling))->toBe(['deferred_hedge_result' => '400.00', 'realized_fx_result' => '-400.00']);
});

test('CH: the FER 27 disclosure shows the replacement values, the volume and the gains not recognised', function (): void {
    $disclosure = (new ChEstvSafeHarbourInterestFer27Strategy)->disclosure([
        ['fair_value' => '400.00', 'carrying_amount' => '0.00', 'buy_currency' => 'EUR', 'sell_currency' => 'CHF', 'notional_amount' => '10000.00', 'hedge_purpose' => 'speculative_non_hedge'],
        ['fair_value' => '-100.00', 'carrying_amount' => '-100.00', 'buy_currency' => 'USD', 'sell_currency' => 'CHF', 'notional_amount' => '5000.00', 'hedge_purpose' => 'cash_flow_hedge', 'reserve_closing' => '300'],
    ], 2027);

    expect($disclosure['standard'])->toBe('Swiss GAAP FER 27')
        ->and($disclosure['positive_replacement_value_total'])->toBe('400.00')
        ->and($disclosure['negative_replacement_value_total'])->toBe('-100.00')
        ->and($disclosure['net_replacement_value_total'])->toBe('300.00')
        ->and($disclosure['contract_volume_by_pair'])->toBe(['EUR/CHF' => '10000.00', 'USD/CHF' => '5000.00'])
        ->and($disclosure['unrecognised_gains'])->toBe('400.00')
        ->and($disclosure['deferred_hedge_result'])->toBe('300.00');
});

test('CH: securities income bears the 35% withholding tax and arm\'s length intercompany interest none', function (): void {
    $strategy = new ChEstvSafeHarbourInterestFer27Strategy;

    expect($strategy->withholdingOnSecurityIncome(AssetClass::GovernmentBond, '1000')->toArray())->toMatchArray(['rate_percent' => '35.00', 'amount' => '350.00'])
        ->and($strategy->withholdingOnSecurityIncome(AssetClass::Equity, '1000')->amount)->toBe('350.00')
        ->and($strategy->withholdingOnIntercompanyInterest('1000', 'IT', true)->amount)->toBe('0.00');
});
