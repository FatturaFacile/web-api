<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/FxHedgingSupport.php';

uses(RefreshDatabase::class);

/**
 * A Swiss company (CHF) with EUR positions: bank 5,000, a customer invoice of 8,000 due in January, a sales order of 10,000 invoiced for 50% (5,000 open) delivered
 * in February, supplier invoices of 20,000 and 2,000 (the latter against a purchase order of 6,000, so 4,000 stay open on the order) due in February, the purchase
 * order delivered in March, and a hedge that buys 10,000 EUR in February. Documents that must not count: a paid invoice, a proforma and a draft.
 */
function fxhExposureFixture(object $test): void
{
    fxhSetUp($test);
    fxhBank($test, 'CH9300762011623852957', 'EUR', '5000.00');
    fxhBank($test, 'CH5604835012345678009', 'CHF', '10000.00');

    fxhCustomerInvoice($test, '8000', 'EUR', ['due_date' => '2027-01-25']);
    fxhCustomerInvoice($test, '99999', 'EUR', ['payment_status' => 'paid']);
    fxhCustomerInvoice($test, '77777', 'EUR', ['invoice_type' => 'proforma']);
    fxhCustomerInvoice($test, '66666', 'EUR', ['status' => 'draft']);
    fxhSalesOrder($test, '10000', 'EUR', ['invoiced_percentage' => 50]);
    fxhSupplierInvoice($test, '20000', 'EUR', ['due_date' => '2027-02-10']);
    $order = fxhPurchaseOrder($test, '6000', 'EUR');
    fxhSupplierInvoice($test, '2000', 'EUR', ['due_date' => '2027-02-12', 'purchase_order_id' => $order]);

    fxhActiveContract($test, ['buy_currency' => 'EUR', 'sell_currency' => 'CHF', 'notional_amount' => '10000', 'maturity_date' => '2027-02-20']);
}

test('the exposure matrix nets the bank, the receivables and orders against the payables and orders per month', function (): void {
    fxhExposureFixture($this);

    $response = $this->getJson(FXH_API.'/exposure?as_of=2027-01-18&horizon_months=3')->assertOk()
        ->assertJsonPath('data.reporting_currency', 'CHF')
        ->assertJsonPath('data.months', ['2027-01', '2027-02', '2027-03', '2027-04']);

    $eur = $response->json('data.currencies.EUR.rows');

    expect($eur[0])->toMatchArray(['month' => '2027-01', 'bank_balance' => '5000.00', 'receivables' => '8000.00', 'net_exposure' => '13000.00', 'forward_coverage' => '0.00'])
        // 5,000 open on the sales order - 20,000 - 2,000 supplier invoices; the hedge buys 10,000 EUR: 10,000 / 17,000
        ->and($eur[1])->toMatchArray([
            'month' => '2027-02', 'sales_orders' => '5000.00', 'payables' => '22000.00', 'net_exposure' => '-17000.00', 'forward_coverage' => '10000.00',
            'uncovered_exposure' => '-7000.00', 'hedge_ratio' => '58.82', 'status' => 'under_hedged',
        ])
        ->and($eur[2])->toMatchArray(['month' => '2027-03', 'purchase_orders' => '4000.00', 'net_exposure' => '-4000.00'])
        ->and($response->json('data.currencies.EUR.totals.net_exposure'))->toBe('-8000.00')
        ->and($response->json('data.currencies.CHF.is_reporting'))->toBeTrue()
        ->and($response->json('data.currencies.CHF.rows.0.bank_balance'))->toBe('10000.00')
        // the hedge sells 9,500 CHF
        ->and($response->json('data.currencies.CHF.rows.1.forward_coverage'))->toBe('-9500.00');
});

test('the summary converts the exposure to the reporting currency and lists the buckets out of the policy', function (): void {
    fxhExposureFixture($this);

    $response = $this->getJson(FXH_API.'/exposure?as_of=2027-01-18&horizon_months=3')->assertOk();

    expect($response->json('data.summary.net_exposure_reporting'))->toBe('-7600.00')
        ->and($response->json('data.summary.forward_coverage_reporting'))->toBe('9500.00')
        // covered 9,500 of an absolute exposure of 34,000 x 0.95
        ->and($response->json('data.summary.hedge_ratio_overall'))->toBe('29.41')
        ->and($response->json('data.summary.currencies_without_rate'))->toContain('GBP')
        ->and($response->json('data.policy'))->toBe(['min_ratio' => '60', 'max_ratio' => '100']);

    $alerts = collect($response->json('data.alerts'));
    expect($alerts->contains(fn (array $alert): bool => $alert['currency'] === 'EUR' && $alert['month'] === '2027-02' && $alert['status'] === 'under_hedged'))->toBeTrue();
});

test('the exposure validates its parameters', function (): void {
    fxhSetUp($this);

    $this->getJson(FXH_API.'/exposure?horizon_months=99')->assertUnprocessable();
    $this->getJson(FXH_API.'/exposure')->assertOk()->assertJsonCount(13, 'data.months');
});

test('the sensitivity shows the P&L of the exposure with and without the hedge', function (): void {
    fxhExposureFixture($this);

    // net -8,000 EUR, forward +10,000 EUR, EUR/CHF 0.95, +5%: -380.00 unhedged, +95.00 hedged
    $this->getJson(FXH_API.'/sensitivity?as_of=2027-01-18&horizon_months=3&shocks[EUR]=5')->assertOk()
        ->assertJsonPath('data.shocks.EUR', '5')
        ->assertJsonPath('data.currencies.EUR.shock_percent', '5.00')
        ->assertJsonPath('data.currencies.EUR.unhedged_pnl', '-380.00')
        ->assertJsonPath('data.currencies.EUR.hedged_pnl', '95.00')
        ->assertJsonPath('data.currencies.EUR.hedge_effect', '475.00')
        ->assertJsonPath('data.presets', ['-5', '-1', '1', '5'])
        ->assertJsonStructure(['data' => ['totals' => ['gross_margin_base', 'margin_impact_unhedged', 'margin_impact_hedged', 'variance_hedged_vs_unhedged']]]);

    $this->getJson(FXH_API.'/sensitivity?as_of=2027-01-18')->assertUnprocessable();
    $this->getJson(FXH_API.'/sensitivity?shocks[EUR]=-95')->assertUnprocessable();
});
