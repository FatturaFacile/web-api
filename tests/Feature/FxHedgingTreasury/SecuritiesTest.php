<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/FxHedgingSupport.php';

uses(RefreshDatabase::class);

const FXH_SEC = FXH_API.'/securities';

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fxhBondPayload(array $overrides = []): array
{
    return array_merge([
        'isin_code' => 'DE000BAY0017', 'security_name' => 'Government bond 3% 2030', 'issuer_name' => 'Republic', 'currency' => 'EUR', 'asset_class' => 'government_bond',
        'coupon_rate' => '3', 'coupon_frequency' => 'annual', 'purchase_date' => '2027-01-04', 'maturity_date' => '2030-06-30',
    ], $overrides);
}

function fxhBond(object $test, array $overrides = []): string
{
    return (string) $test->postJson(FXH_SEC.'/holdings', fxhBondPayload($overrides))->assertCreated()->json('data.id');
}

function fxhBuy(object $test, string $id, string $quantity = '100000', string $price = '100', string $date = '2027-01-04'): TestResponse
{
    return $test->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'buy', 'trade_date' => $date, 'quantity' => $quantity, 'price' => $price]);
}

test('a security is registered with a valid ISIN only', function (): void {
    fxhSetUp($this, 'IT', 'EUR');

    $this->postJson(FXH_SEC.'/holdings', fxhBondPayload(['isin_code' => 'DE000BAY0018']))->assertUnprocessable()->assertJsonPath('code', 'isin_invalid');
    $this->postJson(FXH_SEC.'/holdings', fxhBondPayload(['isin_code' => 'short']))->assertUnprocessable();

    $this->postJson(FXH_SEC.'/holdings', fxhBondPayload(['isin_code' => 'de000bay0017']))->assertCreated()
        ->assertJsonPath('data.isin_code', 'DE000BAY0017')
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.quantity_nominal', '0.0000')
        ->assertJsonPath('data.asset_class', 'government_bond');
});

test('purchases raise the position at the weighted average price and accrue the coupon (rateo)', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);

    // 3,000 x 188 / 365 days since the coupon of 30 June 2026
    fxhBuy($this, $id)->assertCreated()
        ->assertJsonPath('data.transaction.gross_amount', '100000.00')
        ->assertJsonPath('data.transaction.net_amount', '-100000.00')
        ->assertJsonPath('data.holding.average_purchase_price', '100.000000')
        ->assertJsonPath('data.holding.accrued_coupon_rateo', '1545.21');

    fxhBuy($this, $id, '100000', '102')->assertCreated()
        ->assertJsonPath('data.holding.quantity_nominal', '200000.0000')
        ->assertJsonPath('data.holding.average_purchase_price', '101.000000');

    $this->getJson(FXH_SEC.'/holdings/'.$id.'/transactions')->assertOk()->assertJsonCount(2, 'data');
});

test('a sale realises the result against the average cost and cannot exceed the position', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    fxhBuy($this, $id)->assertCreated();

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'sell', 'trade_date' => '2027-01-04', 'quantity' => '50000', 'price' => '103', 'fees' => '10'])->assertCreated()
        ->assertJsonPath('data.transaction.gross_amount', '51500.00')
        ->assertJsonPath('data.transaction.realized_pnl', '1490.00')
        ->assertJsonPath('data.holding.quantity_nominal', '50000.0000')
        ->assertJsonPath('data.holding.realized_pnl', '1490.00');

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'sell', 'trade_date' => '2027-01-04', 'quantity' => '60000', 'price' => '100'])
        ->assertUnprocessable()->assertJsonPath('code', 'quantity_exceeds_holding');
});

test('an Italian coupon bears 12.5% on a government bond', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    fxhBuy($this, $id)->assertCreated();

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'coupon_receipt', 'trade_date' => '2027-06-30', 'amount' => '3000'])->assertCreated()
        ->assertJsonPath('data.transaction.withholding_tax', '375.00')
        ->assertJsonPath('data.transaction.net_amount', '2625.00')
        ->assertJsonPath('data.holding.income_received', '3000.00');
});

test('a Swiss coupon bears the 35% withholding tax and an explicit tax overrides the rule', function (): void {
    fxhSetUp($this);
    $id = fxhBond($this, ['currency' => 'CHF']);
    fxhBuy($this, $id)->assertCreated();

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'coupon_receipt', 'trade_date' => '2027-06-30', 'amount' => '3000'])->assertCreated()
        ->assertJsonPath('data.transaction.withholding_tax', '1050.00')
        ->assertJsonPath('data.transaction.net_amount', '1950.00');

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'coupon_receipt', 'trade_date' => '2028-06-30', 'amount' => '3000', 'withholding_tax' => '0'])->assertCreated()
        ->assertJsonPath('data.transaction.withholding_tax', '0.00');

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'coupon_receipt', 'trade_date' => '2027-06-30'])->assertUnprocessable();
});

test('the redemption closes the position at par', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    fxhBuy($this, $id)->assertCreated();

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'maturity_redemption', 'trade_date' => '2030-06-30'])->assertCreated()
        ->assertJsonPath('data.transaction.gross_amount', '100000.00')
        ->assertJsonPath('data.transaction.realized_pnl', '0.00')
        ->assertJsonPath('data.holding.status', 'closed')
        ->assertJsonPath('data.holding.quantity_nominal', '0.0000')
        ->assertJsonPath('data.holding.accrued_coupon_rateo', '0.00');
});

test('a year-end valuation sets the market price and the unrealised result', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    fxhBuy($this, $id)->assertCreated();

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'year_end_valuation', 'trade_date' => '2027-12-31', 'price' => '99.5'])->assertCreated()
        ->assertJsonPath('data.transaction.gross_amount', '99500.00')
        ->assertJsonPath('data.holding.current_market_price', '99.500000')
        ->assertJsonPath('data.holding.unrealized_pnl', '-500.00');

    $this->postJson(FXH_SEC.'/holdings/'.$id.'/transactions', ['transaction_type' => 'year_end_valuation', 'trade_date' => '2027-12-31'])->assertUnprocessable();
});

test('the batch revaluation updates the prices and the overview gives the KPIs', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    fxhBuy($this, $id)->assertCreated();

    // market value 100,000 x 101 / 100; rateo 3,000 x 184 / 366 (period 30 June 2027 - 30 June 2028); yield 3,000 / 101,000
    $this->postJson(FXH_SEC.'/revalue', ['as_of' => '2027-12-31', 'prices' => [$id => '101']])->assertOk()
        ->assertJsonPath('data.revalued', 1)
        ->assertJsonPath('data.totals.market_value', '101000.00')
        ->assertJsonPath('data.totals.unrealized_pnl', '1000.00')
        ->assertJsonPath('data.totals.accrued_rateo', '1508.20')
        ->assertJsonPath('data.totals.total_value', '102508.20')
        ->assertJsonPath('data.totals.annual_income', '3000.00')
        ->assertJsonPath('data.totals.yield_percent', '2.9703');

    $this->getJson(FXH_SEC.'/overview?as_of=2027-12-31')->assertOk()
        ->assertJsonPath('data.positions', 1)
        ->assertJsonPath('data.by_asset_class.government_bond.market_value', '101000.00')
        ->assertJsonPath('data.by_currency.EUR.positions', 1)
        ->assertJsonPath('data.reporting_currency', 'EUR');

    $this->postJson(FXH_SEC.'/revalue', ['prices' => [(string) Str::uuid() => '100']])->assertNotFound()->assertJsonPath('code', 'holding_not_found');
});

test('the year-end flag writes a valuation movement to every position', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    fxhBuy($this, $id)->assertCreated();

    $this->postJson(FXH_SEC.'/revalue', ['as_of' => '2027-12-31', 'record_year_end' => true, 'prices' => [$id => '98']])->assertOk()->assertJsonPath('data.totals.unrealized_pnl', '-2000.00');
    $this->getJson(FXH_SEC.'/holdings/'.$id.'/transactions')->assertJsonCount(2, 'data')->assertJsonPath('data.0.transaction_type', 'year_end_valuation');
});

test('the holdings are filtered and the master data can be changed', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);
    $this->postJson(FXH_SEC.'/holdings', fxhBondPayload(['isin_code' => 'US0378331005', 'security_name' => 'Apple Inc', 'asset_class' => 'equity', 'currency' => 'USD', 'coupon_rate' => null, 'coupon_frequency' => 'none', 'maturity_date' => null]))->assertCreated();

    $this->getJson(FXH_SEC.'/holdings?asset_class=equity')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(FXH_SEC.'/holdings?search=apple')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(FXH_SEC.'/holdings?currency=eur')->assertOk()->assertJsonPath('meta.total', 1);

    $this->putJson(FXH_SEC.'/holdings/'.$id, ['security_name' => 'Renamed bond'])->assertOk()->assertJsonPath('data.security_name', 'Renamed bond')->assertJsonPath('data.coupon_rate', '3.0000');
});

test('the securities of a company are not visible to another company', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhBond($this);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(FXH_SEC.'/holdings/'.$id)->assertNotFound()->assertJsonPath('code', 'holding_not_found');
    $this->getJson(FXH_SEC.'/overview')->assertOk()->assertJsonPath('data.positions', 0);
});
