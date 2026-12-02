<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/FxHedgingSupport.php';

uses(RefreshDatabase::class);

function fxhAllocate(object $test, string $contractId, string $type, string $itemId, string $amount): TestResponse
{
    return $test->postJson(FXH_API.'/contracts/'.$contractId.'/allocations', ['item_type' => $type, 'item_id' => $itemId, 'allocated_amount' => $amount]);
}

test('the contract is allocated to a supplier invoice at the locked-in rate', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $invoice = fxhSupplierInvoice($this, '80000');

    fxhAllocate($this, $contract, 'supplier_invoice', $invoice, '60000')->assertCreated()
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.allocated_amount', '60000.00')
        ->assertJsonPath('data.allocated_notional', '60000.00')
        ->assertJsonPath('data.locked_rate', '0.95000000')
        ->assertJsonPath('data.item_currency', 'EUR');

    $shown = $this->getJson(FXH_API.'/contracts/'.$contract)->assertOk()
        ->assertJsonPath('data.status', 'partially_allocated')
        ->assertJsonPath('data.allocated_notional', '60000.00');
    expect((float) $shown->json('data.allocated_percentage'))->toBe(60.0);
    $this->getJson(FXH_API.'/contracts/'.$contract.'/allocations')->assertOk()->assertJsonCount(1, 'data');
});

test('a sale side item is converted to the buy currency at the contract rate', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $invoice = fxhCustomerInvoice($this, '95000', 'CHF');
    $order = fxhSalesOrder($this, '19000', 'CHF');

    // 47,500 CHF / 0.95 = 50,000 EUR; 19,000 CHF / 0.95 = 20,000 EUR
    fxhAllocate($this, $contract, 'customer_invoice', $invoice, '47500')->assertCreated()->assertJsonPath('data.allocated_notional', '50000.00');
    fxhAllocate($this, $contract, 'sales_order', $order, '19000')->assertCreated()->assertJsonPath('data.allocated_notional', '20000.00');
    $this->getJson(FXH_API.'/contracts/'.$contract)->assertJsonPath('data.allocated_notional', '70000.00');
});

test('a purchase order is allocated net of what is already invoiced', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $order = fxhPurchaseOrder($this, '30000');
    fxhSupplierInvoice($this, '10000', 'EUR', ['purchase_order_id' => $order]);

    fxhAllocate($this, $contract, 'purchase_order', $order, '20000')->assertCreated()->assertJsonPath('data.allocated_amount', '20000.00');
    fxhAllocate($this, $contract, 'purchase_order', $order, '5000')->assertUnprocessable()->assertJsonPath('code', 'allocation_exceeds_item');
});

test('an allocation is refused above the open amount of the item, above the free notional, in another currency and for a speculative contract', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $invoice = fxhSupplierInvoice($this, '80000');

    fxhAllocate($this, $contract, 'supplier_invoice', $invoice, '90000')->assertUnprocessable()->assertJsonPath('code', 'allocation_exceeds_item');
    fxhAllocate($this, $contract, 'supplier_invoice', fxhSupplierInvoice($this, '5000', 'USD'), '1000')->assertUnprocessable()->assertJsonPath('code', 'item_currency_mismatch');
    fxhAllocate($this, $contract, 'supplier_invoice', $invoice, '60000')->assertCreated();
    // 20,000 left on the invoice, 40,000 free on the contract: a second invoice of 50,000 exceeds the contract
    fxhAllocate($this, $contract, 'supplier_invoice', fxhSupplierInvoice($this, '50000'), '50000')->assertUnprocessable()->assertJsonPath('code', 'allocation_exceeds_contract');
    // the invoice is already allocated to 60,000: another contract may only take the rest
    $other = fxhActiveContract($this);
    fxhAllocate($this, $other, 'supplier_invoice', $invoice, '30000')->assertUnprocessable()->assertJsonPath('code', 'allocation_exceeds_item');

    $speculative = fxhActiveContract($this, ['hedge_purpose' => 'speculative_non_hedge']);
    fxhAllocate($this, $speculative, 'supplier_invoice', fxhSupplierInvoice($this, '1000'), '1000')->assertUnprocessable()->assertJsonPath('code', 'speculative_cannot_be_allocated');

    $draft = (string) $this->postJson(FXH_API.'/contracts', fxhContractPayload())->assertCreated()->json('data.id');
    fxhAllocate($this, $draft, 'supplier_invoice', fxhSupplierInvoice($this, '1000'), '1000')->assertUnprocessable()->assertJsonPath('code', 'contract_not_allocatable');
    fxhAllocate($this, $contract, 'supplier_invoice', (string) Str::uuid(), '1000')->assertNotFound()->assertJsonPath('code', 'item_not_found');
});

test('cancelling an allocation frees the notional and the contract becomes active again', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $allocation = (string) fxhAllocate($this, $contract, 'supplier_invoice', fxhSupplierInvoice($this, '80000'), '60000')->assertCreated()->json('data.id');

    $this->deleteJson(FXH_API.'/allocations/'.$allocation)->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->getJson(FXH_API.'/contracts/'.$contract)->assertJsonPath('data.allocated_notional', '0.00')->assertJsonPath('data.status', 'active');
    $this->deleteJson(FXH_API.'/allocations/'.$allocation)->assertUnprocessable()->assertJsonPath('code', 'allocation_not_open');
});

test('the payable side settles at the locked rate and the realised result is measured against the unhedged spot', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $allocation = (string) fxhAllocate($this, $contract, 'supplier_invoice', fxhSupplierInvoice($this, '80000'), '60000')->assertCreated()->json('data.id');

    // hedged cost 60,000 x 0.95 = 57,000; unhedged 60,000 x 0.97 = 58,200; the hedge saved 1,200 CHF
    $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['allocation_id' => $allocation, 'settlement_date' => '2027-06-01', 'spot_rate' => '0.97'])->assertOk()
        ->assertJsonPath('data.result.hedged_value_reporting', '57000.00')
        ->assertJsonPath('data.result.unhedged_value_reporting', '58200.00')
        ->assertJsonPath('data.result.realized_result_reporting', '1200.00')
        ->assertJsonPath('data.result.result_currency', 'CHF')
        ->assertJsonPath('data.allocation.status', 'settled')
        ->assertJsonPath('data.allocation.realized_result', '1200.00')
        ->assertJsonPath('data.contract.settled_notional', '60000.00')
        ->assertJsonPath('data.contract.status', 'partially_allocated')
        ->assertJsonCount(1, 'data.entries');
});

test('the sale side settles in the buy currency and is converted to the reporting currency', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $allocation = (string) fxhAllocate($this, $contract, 'customer_invoice', fxhCustomerInvoice($this, '95000', 'CHF'), '47500')->assertCreated()->json('data.id');

    // proceeds 47,500 / 0.95 = 50,000 EUR against 47,500 / 0.97 = 48,969.07 EUR: 1,030.93 EUR = 979.38 CHF at 0.95
    $response = $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['allocation_id' => $allocation, 'settlement_date' => '2027-06-01', 'spot_rate' => '0.97'])->assertOk()
        ->assertJsonPath('data.result.result_currency', 'EUR')
        ->assertJsonPath('data.contract.settled_notional', '50000.00');

    expect((float) $response->json('data.result.realized_result_reporting'))->toEqualWithDelta(979.38, 0.02);
});

test('the settlement of a valued cash flow hedge books the cash and recycles the reserve', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);
    $this->postJson(FXH_API.'/contracts/'.$contract.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk();
    $allocation = (string) fxhAllocate($this, $contract, 'supplier_invoice', fxhSupplierInvoice($this, '80000'), '60000')->assertCreated()->json('data.id');

    $response = $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['allocation_id' => $allocation, 'settlement_date' => '2027-06-01', 'spot_rate' => '0.97', 'post_to_ledger' => true])->assertOk()
        ->assertJsonCount(2, 'data.entries')
        ->assertJsonPath('data.entries.0.event_type', 'settlement')
        ->assertJsonPath('data.entries.0.status', 'posted')
        ->assertJsonPath('data.entries.1.event_type', 'recycling')
        ->assertJsonPath('data.entries.1.status', 'posted');

    foreach ($response->json('data.entries') as $entry) {
        [$debit, $credit] = fxhLineTotals($entry['lines']);
        expect($debit)->toBe($credit);
        [$journalDebit, $journalCredit] = fxhJournalTotals('fx_hedging_entry', (string) $entry['id']);
        expect($journalDebit)->toBe($journalCredit);
    }

    // 40% of the contract is left: its carrying amount and effective portion are scaled down
    $contractAfter = $this->getJson(FXH_API.'/contracts/'.$contract)->json('data');
    expect((float) $contractAfter['carrying_amount'])->toEqualWithDelta(0.4 * 1995.08, 0.05)
        ->and((float) $contractAfter['effective_portion_mtm'])->toEqualWithDelta(0.4 * 1995.08, 0.05);
});

test('a contract is settled directly at maturity and becomes settled', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);

    $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['settlement_date' => '2027-07-17', 'amount' => '150000', 'spot_rate' => '0.93'])->assertUnprocessable()->assertJsonPath('code', 'settlement_exceeds_contract');

    // 100,000 x (0.93 - 0.95) = -2,000 CHF
    $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['settlement_date' => '2027-07-17', 'amount' => '100000', 'spot_rate' => '0.93'])->assertOk()
        ->assertJsonPath('data.allocation', null)
        ->assertJsonPath('data.result.realized_result_reporting', '-2000.00')
        ->assertJsonPath('data.contract.status', 'settled');

    $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['settlement_date' => '2027-07-18', 'amount' => '1', 'spot_rate' => '0.93'])->assertUnprocessable()->assertJsonPath('code', 'contract_not_settleable');
    expect(DB::table('fxh_derivative_contracts')->where('id', $contract)->value('status'))->toBe('settled');
});

test('the spot of the settlement is read from the market data when it is not given', function (): void {
    fxhSetUp($this);
    $contract = fxhActiveContract($this);

    // spot 0.95 equals the locked rate: no result
    $this->postJson(FXH_API.'/contracts/'.$contract.'/settle', ['settlement_date' => '2027-02-01', 'amount' => '10000'])->assertOk()
        ->assertJsonPath('data.result.settlement_spot_rate', '0.95000000')
        ->assertJsonPath('data.result.realized_result_reporting', '0.00');
});
