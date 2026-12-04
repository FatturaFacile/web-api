<?php

declare(strict_types=1);

use Modules\StrategicFinancialPlanning\Domain\Data\DriverSet;
use Modules\StrategicFinancialPlanning\Domain\Data\HeadcountLine;
use Modules\StrategicFinancialPlanning\Domain\Data\OpeningBalance;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\AnnualRollup;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;
use Modules\StrategicFinancialPlanning\Domain\Services\Money;
use Modules\StrategicFinancialPlanning\Domain\Services\ScenarioMetrics;

require_once __DIR__.'/PlanningFixtures.php';

test('money is handled in whole cents with half away from zero rounding', function (): void {
    expect(Money::cents(12.35))->toBe(1235)->and(Money::cents('10.00'))->toBe(1000)->and(Money::cents(null))->toBe(0)->and(Money::cents(-0.005))->toBe(-1)
        ->and(Money::decimal(1235))->toBe(12.35)->and(Money::round(1.5))->toBe(2)->and(Money::round(-1.5))->toBe(-2);
});

test('the opening balance sheet is rebalanced to the cent: retained earnings absorb any difference', function (): void {
    $opening = OpeningBalance::fromAmounts([
        'cash' => 1000, 'receivables' => 500.55, 'fixed_assets_net' => 2000, 'payables' => 300, 'term_debt' => 1000, 'share_capital' => 100, 'legal_reserves' => 20, 'current_result' => 50,
        'retained_earnings' => 99999,
    ]);
    $assets = 1000 + 500.55 + 2000;
    $expectedRetained = $assets - 300 - 1000 - 100 - 20 - 50;

    expect($opening->toAmounts()['retained_earnings'])->toBe(round($expectedRetained, 2))
        ->and($opening->equity())->toBe(Money::cents($assets - 300 - 1000))
        ->and($opening->get('cash'))->toBe(100000);
});

test('an opening balance that already balances keeps its retained earnings', function (): void {
    $opening = OpeningBalance::fromAmounts(['cash' => 1000, 'payables' => 400, 'share_capital' => 300, 'legal_reserves' => 0, 'current_result' => 100, 'retained_earnings' => 200]);

    expect($opening->toAmounts()['retained_earnings'])->toBe(200.0)->and($opening->equity())->toBe(60000);
});

test('the driver set resolves the global value and the narrowest month range override, the latest winning a tie', function (): void {
    $drivers = new DriverSet(['dso' => 60.0], ['dso' => [
        ['from' => 1, 'to' => 24, 'value' => 50.0],
        ['from' => 7, 'to' => 12, 'value' => 40.0],
        ['from' => 7, 'to' => 12, 'value' => 35.0],
        ['from' => 13, 'to' => null, 'value' => 45.0],
    ]]);

    expect($drivers->get('dso', 1))->toBe(50.0)->and($drivers->get('dso', 7))->toBe(35.0)->and($drivers->get('dso', 12))->toBe(35.0)
        ->and($drivers->get('dso', 13))->toBe(50.0)->and($drivers->get('dso', 30))->toBe(45.0)->and($drivers->get('unknown'))->toBe(0.0);
});

test('shifting a driver moves its global value and its overrides by the same delta and leaves the original untouched', function (): void {
    $drivers = new DriverSet(['dso' => 60.0, 'dpo' => 30.0], ['dso' => [['from' => 7, 'to' => 12, 'value' => 40.0]]]);
    $shifted = $drivers->shifted('dso', 10.0);

    expect($shifted->get('dso', 1))->toBe(70.0)->and($shifted->get('dso', 8))->toBe(50.0)->and($shifted->get('dpo'))->toBe(30.0)
        ->and($drivers->get('dso', 1))->toBe(60.0)->and($drivers->with(['dpo' => 1.0])->get('dpo'))->toBe(1.0);
});

test('a headcount line is active between its start and end month, open ended without an end', function (): void {
    $line = new HeadcountLine('Sales', 2, 50000, 4, 9);
    $open = new HeadcountLine('Ops', 1, 40000, 6);

    expect($line->activeIn(3))->toBeFalse()->and($line->activeIn(4))->toBeTrue()->and($line->activeIn(9))->toBeTrue()->and($line->activeIn(10))->toBeFalse()
        ->and($open->activeIn(5))->toBeFalse()->and($open->activeIn(60))->toBeTrue();
});

test('the driver defaults follow the opening balance and the regime', function (): void {
    $opening = sfpOpening();
    $italy = DriverCatalog::defaults(Jurisdiction::IT_OIC, $opening);
    $switzerland = DriverCatalog::defaults(Jurisdiction::CH_FER, $opening);

    expect($italy['base_monthly_revenue'])->toBe(1000000.0)
        ->and($italy['gross_margin_pct'])->toBe(35.0)
        ->and($italy['opex_monthly'])->toBe(100000.0)
        ->and($italy['base_monthly_personnel_cost'])->toBe(200000.0)
        ->and($italy['vat_rate_pct'])->toBe(22.0)
        ->and($switzerland['vat_rate_pct'])->toBe(8.1)
        ->and($italy['tfr_rate_pct'])->toBe(6.91)
        ->and($switzerland['tfr_rate_pct'])->toBe(0.0)
        ->and($italy['pension_lpp_pct'])->toBe(0.0)
        ->and($switzerland['pension_lpp_pct'])->toBeGreaterThan(0.0)
        ->and($italy['overdraft_limit'])->toBe(500000.0)
        ->and($italy['min_cash_buffer'])->toBe(300000.0)
        ->and($italy['dso'])->toBe(round(900000 / (1000000 * 1.22) * 30, 1));
});

test('every driver of the catalog has a default inside its own bounds', function (): void {
    $definitions = DriverCatalog::definitions();
    $defaults = DriverCatalog::defaults(Jurisdiction::IT_OIC, sfpOpening());

    expect(array_keys($defaults))->toEqualCanonicalizing(DriverCatalog::keys());

    foreach ($definitions as $key => $definition) {
        expect($defaults[$key])->toBeGreaterThanOrEqual($definition['min'])->and($defaults[$key])->toBeLessThanOrEqual($definition['max'])
            ->and($definition['step'])->toBeGreaterThan(0.0)->and(DriverCatalog::isKnown($key))->toBeTrue();
    }

    expect(DriverCatalog::isKnown('nope'))->toBeFalse();
});

test('the defaults of a company without a run rate stay finite', function (): void {
    $defaults = DriverCatalog::defaults(Jurisdiction::CH_FER, OpeningBalance::fromAmounts(['cash' => 1000, 'share_capital' => 1000]));

    expect($defaults['base_monthly_revenue'])->toBe(0.0)->and($defaults['dso'])->toBe(30.0)->and($defaults['gross_margin_pct'])->toBe(35.0);
});

test('the presets move the drivers against the base case and the base case has no delta', function (): void {
    $optimistic = DriverCatalog::presetDeltas(ScenarioKind::OPTIMISTIC);
    $stress = DriverCatalog::presetDeltas(ScenarioKind::STRESS);

    expect(DriverCatalog::presetDeltas(ScenarioKind::BASE))->toBe([])->and(DriverCatalog::presetDeltas(ScenarioKind::CUSTOM))->toBe([])
        ->and($optimistic['volume_growth_pct'])->toBeGreaterThan(0.0)->and($optimistic['dso'])->toBeLessThan(0.0)
        ->and($stress['volume_growth_pct'])->toBeLessThan(0.0)->and($stress['dso'])->toBeGreaterThan(0.0)->and($stress['interest_shock_bps'])->toBeGreaterThan(0.0)
        ->and(array_diff(array_keys($stress + $optimistic), DriverCatalog::keys()))->toBe([]);
});

test('the tornado shocks name known drivers', function (): void {
    expect(array_diff(array_keys(DriverCatalog::sensitivityShocks()), DriverCatalog::keys()))->toBe([])
        ->and(array_keys(DriverCatalog::sensitivityShocks()))->toContain('volume_growth_pct', 'dso', 'dpo', 'dio', 'interest_shock_bps', 'fx_delta_pct');
});

test('the annual roll-up sums the flows, keeps the year end balances and handles a last partial year', function (): void {
    $months = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::BASE, 18))['months'];
    $years = (new AnnualRollup)->rollup($months);

    expect($years)->toHaveCount(2)
        ->and($years[0])->toMatchArray(['index' => 1, 'label' => '2027', 'from' => '2027-01', 'to' => '2027-12', 'months' => 12])
        ->and($years[1])->toMatchArray(['label' => '2028', 'from' => '2028-01', 'to' => '2028-06', 'months' => 6])
        ->and($years[0]['income']['revenue'])->toEqualWithDelta(array_sum(sfpColumn(array_slice($months, 0, 12), 'income', 'revenue')), 0.01)
        ->and($years[0]['cashflow']['operating'])->toEqualWithDelta(array_sum(sfpColumn(array_slice($months, 0, 12), 'cashflow', 'operating')), 0.01)
        ->and($years[0]['balance'])->toBe($months[11]['balance'])
        ->and($years[0]['cashflow']['opening_cash'])->toBe($months[0]['cashflow']['opening_cash'])
        ->and($years[0]['cashflow']['closing_cash'])->toBe($months[11]['cashflow']['closing_cash'])
        ->and($years[1]['debt']['net_financial_position'])->toBe($months[17]['debt']['net_financial_position'])
        ->and($years[0]['debt']['debt_service'])->toEqualWithDelta(array_sum(sfpColumn(array_slice($months, 0, 12), 'debt', 'debt_service')), 0.01);
});

test('the annual cash flow ties out: the opening cash plus the net cash flow of the year is the closing cash', function (): void {
    foreach ((new AnnualRollup)->rollup(sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::STRESS, 36))['months']) as $year) {
        expect($year['cashflow']['opening_cash'] + $year['cashflow']['net_cash_flow'])->toEqualWithDelta($year['cashflow']['closing_cash'], 0.01);
    }
});

test('the scenario metrics summarise cash, liquidity, EBITDA and the DSCR minimums', function (): void {
    $months = sfpProject(sfpInput(Jurisdiction::IT_OIC, ScenarioKind::STRESS))['months'];
    $metrics = ScenarioMetrics::summarize($months, ['dscr_6m' => [null, 2.0, 0.5], 'dscr_12m' => [1.5, null], 'pfn_ebitda' => [null, 3.0, 4.5]]);

    expect($metrics['ending_cash'])->toBe($months[35]['cashflow']['closing_cash'])
        ->and($metrics['min_cash'])->toBe(min(sfpColumn($months, 'cashflow', 'closing_cash')))
        ->and($metrics['peak_overdraft'])->toBe(max(sfpColumn($months, 'balance', 'overdraft')))
        ->and($metrics['first_negative_cash_month'])->toBe(1)
        ->and($metrics['months_in_overdraft'])->toBeGreaterThan(30)
        ->and($metrics['min_dscr_6m'])->toBe(0.5)->and($metrics['min_dscr_12m'])->toBe(1.5)->and($metrics['max_pfn_ebitda'])->toBe(4.5)
        ->and($metrics['total_revenue'])->toEqualWithDelta(array_sum(sfpColumn($months, 'income', 'revenue')), 0.01)
        ->and($metrics['total_capex'])->toBe(600000.0);

    $base = ScenarioMetrics::summarize(sfpProject(sfpInput(Jurisdiction::CH_FER, ScenarioKind::BASE))['months'], ['dscr_6m' => [], 'dscr_12m' => []]);

    expect($base['first_negative_cash_month'])->toBeNull()->and($base['months_in_overdraft'])->toBe(0)->and($base['min_dscr_6m'])->toBeNull()->and($base['max_pfn_ebitda'])->toBeNull();
});
