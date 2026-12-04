<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/FxHedgingSupport.php';

uses(RefreshDatabase::class);

test('the Italian report is the OIC 32 disclosure with the movement of the cash flow hedge reserve', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhActiveContract($this);
    $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk();

    $response = $this->getJson(FXH_API.'/compliance/report?year=2027')->assertOk()
        ->assertJsonPath('data.standard', 'OIC32')
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.reporting_currency', 'EUR')
        ->assertJsonPath('data.disclosure.standard', 'OIC 32')
        ->assertJsonPath('data.disclosure.cash_flow_hedge_reserve.balance_sheet_reference', 'SP A.VII')
        ->assertJsonPath('data.disclosure.cash_flow_hedge_reserve.opening', '0.00')
        ->assertJsonPath('data.disclosure.fair_value_hierarchy.level_2', 1)
        ->assertJsonPath('data.disclosure.notional_by_pair.EUR/CHF', '100000.00')
        ->assertJsonCount(1, 'data.disclosure.derivatives')
        ->assertJsonPath('data.disclosure.derivatives.0.contract_code', DB::table('fxh_derivative_contracts')->value('contract_code'));

    // the reserve is the effective portion of the valuation (about 2,100 EUR) and is shown with its deferred tax
    expect((float) $response->json('data.disclosure.cash_flow_hedge_reserve.closing'))->toEqualWithDelta(2100.08, 0.05)
        ->and((float) $response->json('data.disclosure.cash_flow_hedge_reserve.increase'))->toEqualWithDelta(2100.08, 0.05)
        ->and((float) $response->json('data.disclosure.cash_flow_hedge_reserve.deferred_tax_on_closing'))->toEqualWithDelta(504.02, 0.05);
});

test('the Swiss report is the Swiss GAAP FER 27 disclosure with the gains that are not recognised', function (): void {
    fxhSetUp($this);
    $hedge = fxhActiveContract($this);
    $this->postJson(FXH_API.'/contracts/'.$hedge.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk();
    // beyond the curve the forward is not observable: the gain of a speculative derivative is carried at zero
    $speculative = fxhActiveContract($this, ['hedge_purpose' => 'speculative_non_hedge', 'maturity_date' => '2028-02-22', 'forward_strike_rate' => '0.90', 'spot_rate_at_inception' => '0.90', 'swap_points' => '0']);
    $this->postJson(FXH_API.'/contracts/'.$speculative.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk();

    $response = $this->getJson(FXH_API.'/compliance/report?year=2027')->assertOk()
        ->assertJsonPath('data.standard', 'FER27')
        ->assertJsonPath('data.disclosure.standard', 'Swiss GAAP FER 27')
        ->assertJsonPath('data.disclosure.legal_reference', 'Art. 960b CO; Art. 959c para. 2 CO; Swiss GAAP FER 27')
        ->assertJsonCount(2, 'data.disclosure.derivatives')
        ->assertJsonPath('data.disclosure.contract_volume_by_pair.EUR/CHF', '200000.00');

    expect((float) $response->json('data.disclosure.positive_replacement_value_total'))->toBeGreaterThan(1995.0)
        ->and((float) $response->json('data.disclosure.unrecognised_gains'))->toBeGreaterThan(0.0)
        ->and((float) $response->json('data.disclosure.deferred_hedge_result'))->toEqualWithDelta(1995.08, 0.02);
});

test('a year without valuation has an empty disclosure and another jurisdiction is refused', function (): void {
    fxhSetUp($this);
    fxhActiveContract($this);

    $this->getJson(FXH_API.'/compliance/report?year=2026')->assertOk()->assertJsonCount(0, 'data.disclosure.derivatives');
    $this->getJson(FXH_API.'/compliance/report?year=2027&jurisdiction=DE')->assertUnprocessable()->assertJsonPath('code', 'unsupported_jurisdiction');
});

test('the safe harbour rates are stored once per year, currency, direction and category', function (): void {
    fxhSetUp($this);

    $this->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'eur', 'direction' => 'advance_to_related', 'min_lending_rate' => '1.5', 'circular_reference' => 'Circular 2027'])->assertCreated()
        ->assertJsonPath('data.currency', 'EUR')
        ->assertJsonPath('data.min_lending_rate', '1.5000')
        ->assertJsonPath('data.category', 'operational');
    $this->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'EUR', 'direction' => 'advance_to_related', 'min_lending_rate' => '1.75'])->assertCreated()
        ->assertJsonPath('data.min_lending_rate', '1.7500');
    $this->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'EUR', 'direction' => 'loan_from_related', 'max_borrowing_rate' => '2.5'])->assertCreated();

    $this->getJson(FXH_API.'/safe-harbour-rates?fiscal_year=2027&currency=EUR')->assertOk()->assertJsonPath('meta.total', 2);
    $this->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'EUR', 'direction' => 'advance_to_related'])->assertUnprocessable();
    $this->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'EUR', 'direction' => 'sideways', 'min_lending_rate' => '1'])->assertUnprocessable();
});

test('the report counts the safe harbour findings of the year', function (): void {
    fxhSetUp($this);
    $holding = fxhCompany($this->tenant, 'HOLD', 'CH');
    $master = fxhBank($this, 'CH9300762011623852957', 'CHF', '0.00');
    $account = fxhBank($this, 'IT60X0542811101000000123456', 'CHF', '1000.00');
    $company = fxhCompany($this->tenant, 'SUBA', 'IT');

    $this->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'CHF', 'direction' => 'loan_from_related', 'max_borrowing_rate' => '3.0'])->assertCreated();
    $pool = (string) $this->postJson(FXH_API.'/cash-pools', [
        'pool_name' => 'Pool', 'group_holding_company_id' => $holding, 'currency' => 'CHF', 'header_master_account_id' => (string) $master->id, 'pooling_type' => 'physical_zero_balancing',
        'intercompany_lending_rate_rule' => ['reference_rate_percent' => '5'], 'intercompany_borrowing_rate_rule' => ['reference_rate_percent' => '5'],
    ])->assertCreated()->json('data.id');
    $this->postJson(FXH_API.'/cash-pools/'.$pool.'/participants', ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => (string) $account->id])->assertCreated();

    // the lending rate of 5% is above the 3% maximum; the advance minimum of the circular is missing, which is reported as a missing rate
    $this->postJson(FXH_API.'/cash-pools/'.$pool.'/activate')->assertOk()->assertJsonPath('data.pool.status', 'active');

    $report = $this->getJson(FXH_API.'/compliance/report?year='.now()->year)->assertOk();

    expect($report->json('data.safe_harbour.breaches'))->toBeGreaterThanOrEqual(1)
        ->and($report->json('data.safe_harbour.missing_rates'))->toBeGreaterThanOrEqual(1)
        ->and($report->json('data.safe_harbour.blocked'))->toBe(0)
        ->and($report->json('data.safe_harbour.rates.0.currency'))->toBe('CHF');
});
