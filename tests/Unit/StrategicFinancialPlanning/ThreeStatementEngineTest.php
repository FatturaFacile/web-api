<?php

declare(strict_types=1);

use Modules\StrategicFinancialPlanning\Domain\Data\DebtFacility;
use Modules\StrategicFinancialPlanning\Domain\Data\DriverSet;
use Modules\StrategicFinancialPlanning\Domain\Data\EngineInput;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\Money;
use Modules\StrategicFinancialPlanning\Domain\Services\ThreeStatementEngine;

require_once __DIR__.'/PlanningFixtures.php';

dataset('regimes and scenarios', function (): array {
    $sets = [];

    foreach ([Jurisdiction::IT_OIC, Jurisdiction::CH_FER] as $jurisdiction) {
        foreach ([ScenarioKind::BASE, ScenarioKind::OPTIMISTIC, ScenarioKind::STRESS] as $kind) {
            $sets["{$jurisdiction->value} {$kind->value}"] = [$jurisdiction, $kind];
        }
    }

    return $sets;
});

test('assets equal liabilities plus equity to the cent in every month of every regime and scenario', function (Jurisdiction $jurisdiction, ScenarioKind $kind): void {
    $result = sfpProject(sfpInput($jurisdiction, $kind, 60));

    expect($result['months'])->toHaveCount(60)->and($result['meta']['all_balanced'])->toBeTrue();

    foreach ($result['months'] as $month) {
        $balance = $month['balance'];
        $assets = Money::cents($balance['cash'] + $balance['receivables'] + $balance['inventory'] + $balance['vat_credit'] + $balance['fixed_assets_net']);
        $liabilitiesAndEquity = Money::cents($balance['total_liabilities']) + Money::cents($balance['total_equity']);

        expect($balance['check'])->toBe(0.0)
            ->and(Money::cents($balance['total_assets']))->toBe($assets)
            ->and(Money::cents($balance['total_liabilities_equity']))->toBe($liabilitiesAndEquity)
            ->and($assets)->toBe($liabilitiesAndEquity);
    }
})->with('regimes and scenarios');

test('the closing net cash of the cash flow statement is the cash less the overdraft of the balance sheet', function (): void {
    foreach (sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::STRESS))['months'] as $month) {
        expect(round($month['balance']['cash'] - $month['balance']['overdraft'], 2))->toBe($month['cashflow']['closing_cash']);
    }
});

test('each month opens with the closing cash of the previous month and the first month opens with the opening balance sheet', function (): void {
    $months = sfpProject()['months'];

    expect($months[0]['cashflow']['opening_cash'])->toBe(sfpOpening()->toAmounts()['cash'] - sfpOpening()->toAmounts()['overdraft']);

    for ($i = 1; $i < count($months); $i++) {
        expect($months[$i]['cashflow']['opening_cash'])->toBe($months[$i - 1]['cashflow']['closing_cash']);
    }
});

test('the net cash flow is the sum of the operating, investing and financing cash flows', function (): void {
    foreach (sfpProject()['months'] as $month) {
        $flow = $month['cashflow'];

        expect(round($flow['operating'] + $flow['investing'] + $flow['financing'], 2))->toBe($flow['net_cash_flow'])
            ->and(round($flow['closing_cash'] - $flow['opening_cash'], 2))->toBe($flow['net_cash_flow']);
    }
});

test('the revolver interest circularity converges inside the tolerance and the overdraft interest follows the average overdraft', function (): void {
    $input = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::STRESS, 36, ['euribor_pct' => 3.0, 'interest_shock_bps' => 0.0, 'overdraft_spread_bps' => 400.0]);
    $result = sfpProject($input);
    $months = $result['months'];
    $rate = (3.0 + 4.0) / 100 / 12;

    expect($result['meta']['max_iterations'])->toBeGreaterThan(1)->toBeLessThanOrEqual(ThreeStatementEngine::MAX_ITERATIONS)
        ->and(ThreeStatementEngine::TOLERANCE_CENTS)->toBe(1.0);

    $previousOverdraft = sfpOpening()->toAmounts()['overdraft'];
    $checked = 0;

    foreach ($months as $month) {
        $overdraft = $month['balance']['overdraft'];

        if ($overdraft > 0 && $previousOverdraft > 0) {
            expect(abs($month['debt']['revolver_interest'] - $rate * ($previousOverdraft + $overdraft) / 2))->toBeLessThanOrEqual(0.02);
            $checked++;
        }

        $previousOverdraft = $overdraft;
    }

    expect($checked)->toBeGreaterThan(10);
});

test('a company with cash and no overdraft never pays revolver interest and a deposit rate produces interest income', function (): void {
    $months = sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 24, ['deposit_rate_pct' => 1.2]))['months'];

    expect(array_sum(sfpColumn($months, 'debt', 'revolver_interest')))->toBe(0.0)
        ->and(array_sum(sfpColumn($months, 'income', 'interest_income')))->toBeGreaterThan(0.0);
});

test('the straight line depreciation of a machine adds up to its cost over its useful life', function (): void {
    $input = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 60, ['existing_ppe_remaining_months' => 60.0]);
    $months = sfpProject($input)['months'];
    $existing = sfpOpening()->toAmounts()['fixed_assets_net'];

    // Capex of month 6, depreciated from month 7 over 60 months: 54 of its 60 instalments fall inside the 60 month horizon.
    $totalDepreciation = array_sum(sfpColumn($months, 'income', 'depreciation'));
    $machineDepreciation = round(600000 / 60 * 54, 2);

    expect($totalDepreciation)->toBe(round($existing + $machineDepreciation, 2))
        ->and(-array_sum(sfpColumn($months, 'cashflow', 'capex')))->toBe(600000.0)
        ->and($months[5]['cashflow']['capex'])->toBe(-600000.0)
        ->and($months[5]['income']['depreciation'])->toBe(round($existing / 60, 2));
});

test('the net fixed assets follow the capex and the depreciation', function (): void {
    $months = sfpProject()['months'];
    $previous = sfpOpening()->toAmounts()['fixed_assets_net'];

    foreach ($months as $month) {
        expect($month['balance']['fixed_assets_net'])->toBe(round($previous - $month['cashflow']['capex'] - $month['income']['depreciation'], 2));
        $previous = $month['balance']['fixed_assets_net'];
    }
});

test('a french amortized loan is repaid in full at its maturity and the interest follows the opening balance', function (): void {
    $input = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 60, ['existing_debt_remaining_months' => 12.0, 'existing_debt_rate_pct' => 6.0], false);
    $months = sfpProject($input)['months'];
    $debtAfterMaturity = $months[12]['balance']['term_debt'];

    expect($months[11]['balance']['term_debt'])->toBe(0.0)->and($debtAfterMaturity)->toBe(0.0)
        ->and(array_sum(sfpColumn($months, 'debt', 'principal')))->toEqualWithDelta(800000.0, 0.01)
        ->and($months[0]['debt']['interest'])->toBe(round(800000 * 0.06 / 12, 2));
});

test('a new facility is drawn in its start month, repaid over its duration and its principal repayments equal what was drawn', function (): void {
    $input = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 60, ['existing_debt_remaining_months' => 1.0]);
    $months = sfpProject($input)['months'];

    expect(array_sum(sfpColumn($months, 'cashflow', 'drawdowns')))->toEqualWithDelta(700000.0, 0.01)
        ->and($months[5]['cashflow']['drawdowns'])->toBe(500000.0)
        ->and($months[2]['cashflow']['drawdowns'])->toBe(200000.0)
        ->and($months[59]['balance']['term_debt'])->toBe(0.0)
        ->and(-array_sum(sfpColumn($months, 'cashflow', 'principal_repayments')))->toEqualWithDelta(800000.0 + 700000.0, 0.01);
});

test('an italian amortization repays a constant principal and a bullet repays everything at maturity', function (): void {
    $base = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, [], false);
    $italian = new DebtFacility('Italian', 120000, 2, 12, AmortizationType::ITALIAN, RateBenchmark::FIXED, 5.0, 0);
    $bullet = new DebtFacility('Bullet', 60000, 2, 12, AmortizationType::BULLET, RateBenchmark::FIXED, 5.0, 0);
    $input = new EngineInput($base->jurisdiction, 24, $base->startMonth, $base->opening, $base->drivers->with(['existing_debt_remaining_months' => 1.0]), [], [], [], [$italian, $bullet]);
    $months = sfpProject($input)['months'];

    // Months 3..13 repay 10 000 of the italian loan; the bullet repays 60 000 in month 14 together with the last instalment.
    expect($months[2]['debt']['principal'])->toBe(10000.0)->and($months[10]['debt']['principal'])->toBe(10000.0)
        ->and($months[13]['debt']['principal'])->toBe(10000.0 + 60000.0)
        ->and($months[23]['balance']['term_debt'])->toBe(0.0);
});

test('a variable rate facility pays benchmark plus spread and reprices with the rate shock', function (): void {
    $facility = new DebtFacility('Floating', 1200000, 1, 24, AmortizationType::BULLET, RateBenchmark::EURIBOR, 0, 200);
    $base = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['existing_debt_remaining_months' => 1.0], false);
    $make = static fn (float $shock): EngineInput => new EngineInput(
        $base->jurisdiction, 12, $base->startMonth, $base->opening, $base->drivers->with(['interest_shock_bps' => $shock, 'euribor_pct' => 2.0]), [], [], [], [$facility],
    );

    $plain = sfpProject($make(0.0))['months'][5]['debt']['interest'];
    $shocked = sfpProject($make(300.0))['months'][5]['debt']['interest'];

    expect($plain)->toBe(round(1200000 * 0.04 / 12, 2))->and($shocked)->toBe(round(1200000 * 0.07 / 12, 2));
});

test('italy accrues the TFR provision and its revaluation, switzerland books the LPP contribution and no provision', function (): void {
    $italy = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12))['months'];
    $switzerland = sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 12))['months'];

    $gross = $italy[0]['income']['personnel_gross'];

    expect($italy[0]['income']['personnel_tfr'])->toBeGreaterThan(round($gross * 0.0691 - 1, 2))
        ->and($italy[11]['balance']['provision'])->toBeGreaterThan($italy[0]['balance']['provision'])
        ->and($switzerland[0]['income']['personnel_tfr'])->toBe(0.0)
        ->and($switzerland[0]['income']['personnel_pension'])->toBeGreaterThan(0.0)
        ->and($italy[0]['income']['personnel_pension'])->toBe(0.0)
        ->and($switzerland[11]['balance']['provision'])->toBe($switzerland[0]['balance']['provision']);
});

test('the personnel cost adds the planned hires and exits to the existing staff', function (): void {
    $without = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, [], false))['months'];
    $with = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12))['months'];

    expect($with[2]['income']['personnel'])->toBe($without[2]['income']['personnel'])
        ->and($with[3]['income']['personnel_gross'])->toBeGreaterThan($without[3]['income']['personnel_gross'] + 14000.0);
});

test('taxes: IRES plus IRAP in Italy, a single effective rate in Switzerland, nothing on losses and the losses offset later profits', function (): void {
    $italy = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['nol_limit_pct' => 100.0], false))['months'];
    $profit = $italy[0]['income'];
    $expected = round($profit['ebt'] * 0.24 + max(0, $profit['ebit'] + $profit['personnel']) * 0.039, 2);

    expect($profit['ebt'])->toBeGreaterThan(0.0)->and($profit['taxes'])->toEqualWithDelta($expected, 0.011);

    $loss = sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::STRESS, 12))['months'];

    foreach ($loss as $month) {
        if ($month['income']['ebt'] <= 0) {
            expect($month['income']['taxes'])->toBe(0.0);
        }
    }

    $switzerland = sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 12, ['ch_tax_pct' => 20.0], false))['months'][0]['income'];

    expect($switzerland['ebt'])->toBeGreaterThan(0.0)->and($switzerland['taxes'])->toEqualWithDelta(round($switzerland['ebt'] * 0.20, 2), 0.011);
});

test('taxes are accrued every month and paid quarterly through the tax payable', function (): void {
    $months = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12))['months'];

    // Calendar 2027: payments in March, June, September and December settle the payable that was open at the start of the month.
    foreach ([2, 5, 8, 11] as $index) {
        expect($months[$index]['cashflow']['taxes_paid'])->toBeGreaterThan(0.0);
    }

    foreach ([0, 1, 3, 4, 6, 7, 9, 10] as $index) {
        expect($months[$index]['cashflow']['taxes_paid'])->toBe(0.0);
    }
});

test('monthly VAT settlement pays every month while quarterly settlement pays in January, April, July and October', function (): void {
    $monthly = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['vat_quarterly' => 0.0]))['months'];
    $quarterly = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['vat_quarterly' => 1.0]))['months'];

    $monthlyBalance = array_map(static fn (array $m): float => $m['balance']['vat_payable'], $monthly);
    $quarterlyBalance = array_map(static fn (array $m): float => $m['balance']['vat_payable'], $quarterly);

    expect(max($quarterlyBalance))->toBeGreaterThan(max($monthlyBalance) * 1.5)
        ->and($quarterly[3]['balance']['vat_payable'])->toBeLessThan($quarterly[2]['balance']['vat_payable']);
});

test('working capital follows the days of sales, purchases and inventory', function (): void {
    $slow = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['dso' => 120.0], false))['months'];
    $fast = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['dso' => 20.0], false))['months'];

    expect($slow[11]['balance']['receivables'])->toBeGreaterThan($fast[11]['balance']['receivables'] * 4)
        ->and($slow[11]['cashflow']['closing_cash'])->toBeLessThan($fast[11]['cashflow']['closing_cash']);

    $payables = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['dpo' => 90.0], false))['months'];
    $inventory = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 12, ['dio' => 90.0], false))['months'];

    expect($payables[11]['balance']['payables'])->toBeGreaterThan($fast[11]['balance']['payables'])
        ->and($inventory[11]['balance']['inventory'])->toBeGreaterThan($fast[11]['balance']['inventory']);
});

test('growth drivers raise revenue, a month range override replaces the global driver only inside its range', function (): void {
    $flat = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['volume_growth_pct' => 0.0, 'price_index_pct' => 0.0], false))['months'];
    $growing = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['volume_growth_pct' => 12.0, 'price_index_pct' => 0.0], false))['months'];

    expect($flat[0]['income']['revenue'])->toBe(round(sfpOpening()->get('ltm_revenue') / 100 / 12, 2))
        ->and($growing[11]['income']['revenue'])->toBeGreaterThan($flat[11]['income']['revenue'] * 1.09);

    $base = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['volume_growth_pct' => 0.0, 'price_index_pct' => 0.0], false);
    $overridden = $base->withDrivers(new DriverSet($base->drivers->values, ['volume_growth_pct' => [['from' => 7, 'to' => 12, 'value' => 24.0]]]));
    $months = sfpProject($overridden)['months'];

    expect($months[5]['income']['revenue'])->toBe($flat[5]['income']['revenue'])
        ->and($months[11]['income']['revenue'])->toBeGreaterThan($flat[11]['income']['revenue'])
        ->and($months[23]['income']['revenue'])->toBeGreaterThan($flat[23]['income']['revenue']);
});

test('raw material inflation squeezes the gross margin when it is not passed on to prices', function (): void {
    $calm = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['cogs_inflation_pct' => 0.0, 'price_index_pct' => 0.0], false))['months'];
    $inflation = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['cogs_inflation_pct' => 15.0, 'price_index_pct' => 0.0], false))['months'];

    expect($inflation[23]['income']['gross_margin'])->toBeLessThan($calm[23]['income']['gross_margin'])
        ->and($inflation[23]['income']['revenue'])->toBe($calm[23]['income']['revenue']);
});

test('a foreign currency share exposes the result to the exchange rate, phased in over twelve months', function (): void {
    $input = sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 24, ['foreign_revenue_share_pct' => 40.0, 'fx_delta_pct' => -10.0]);
    $months = sfpProject($input)['months'];

    expect($months[0]['income']['fx_result'])->toBeLessThan(0.0)
        ->and(abs($months[11]['income']['fx_result']))->toBeGreaterThan(abs($months[0]['income']['fx_result']) * 6)
        ->and(abs($months[23]['income']['fx_result']))->toBeGreaterThanOrEqual(abs($months[11]['income']['fx_result']));

    $flat = sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE, 12, ['foreign_revenue_share_pct' => 0.0, 'fx_delta_pct' => -10.0]))['months'];

    expect(array_sum(sfpColumn($flat, 'income', 'fx_result')))->toBe(0.0);
});

test('dividends are paid in June out of the previous year result and reduce the retained earnings and the cash', function (): void {
    $none = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['dividend_payout_pct' => 0.0]))['months'];
    $paying = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['dividend_payout_pct' => 50.0]))['months'];

    expect($paying[5]['cashflow']['dividends'])->toBeLessThan(0.0)
        ->and($none[5]['cashflow']['dividends'])->toBe(0.0)
        ->and($paying[5]['cashflow']['closing_cash'])->toBeLessThan($none[5]['cashflow']['closing_cash'])
        ->and($paying[5]['balance']['check'])->toBe(0.0);
});

test('the stress scenario burns cash and ends worse than the base case and the optimistic scenario ends better', function (): void {
    $end = static fn (ScenarioKind $kind): float => sfpProject(sfpInput(Jurisdiction::CH_FER, $kind))['months'][35]['cashflow']['closing_cash'];

    expect($end(ScenarioKind::STRESS))->toBeLessThan($end(ScenarioKind::BASE))->and($end(ScenarioKind::OPTIMISTIC))->toBeGreaterThan($end(ScenarioKind::BASE));
});

test('the projection is deterministic', function (): void {
    expect(sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::STRESS)))->toEqual(sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::STRESS)));
});

test('the periods run month by month from the first plan month', function (): void {
    $months = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 14))['months'];

    expect($months[0]['period'])->toBe('2027-01')->and($months[0]['index'])->toBe(1)->and($months[12]['period'])->toBe('2028-01')->and($months[13]['index'])->toBe(14);
});

test('a revenue mix with different category growth weights the total revenue', function (): void {
    $base = sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 24, ['volume_growth_pct' => 0.0, 'price_index_pct' => 0.0], false);
    $mixed = new EngineInput($base->jurisdiction, 24, $base->startMonth, $base->opening, $base->drivers, [
        ['category' => 'Growth', 'share_pct' => 50.0, 'volume_growth_delta_pct' => 20.0, 'price_index_delta_pct' => 0.0],
        ['category' => 'Mature', 'share_pct' => 50.0, 'volume_growth_delta_pct' => 0.0, 'price_index_delta_pct' => 0.0],
    ]);

    expect(sfpProject($mixed)['months'][23]['income']['revenue'])->toBeGreaterThan(sfpProject($base)['months'][23]['income']['revenue'] * 1.08);
});
