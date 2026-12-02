<?php

declare(strict_types=1);

use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

require_once __DIR__.'/PackagingSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => pkgSetUp($this));

test('the overdue containers become a taxable sale at the standard rate and the ledger is settled', function (): void {
    $customer = pkgCustomer();
    $product = pkgProduct('Pallet EPAL (cessione)');
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30, 'EUR', $product);

    $overdue = pkgMove($this, $customer, $container, 'DELIVERY_OUT', 10, '2026-01-10');
    $notDue = pkgMove($this, $customer, $container, 'DELIVERY_OUT', 4, '2026-03-05');
    pkgMove($this, $customer, $container, 'RETURN_IN', 3, '2026-02-01');

    // On the 20th of March the first batch (due on the 9th of February) is overdue with 7 containers still out; the second is due on the 4th of April.
    $result = $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20'])->assertOk()
        ->assertJsonPath('data.partners_billed', 1)
        ->assertJsonPath('data.containers_billed', 7)
        ->assertJsonCount(1, 'data.invoices')
        ->assertJsonPath('data.invoices.0.status', 'draft')
        ->assertJsonPath('data.invoices.0.containers.0.code', 'EPAL')
        ->assertJsonPath('data.invoices.0.containers.0.quantity', 7)
        // 7 pallets at 8.00 = 56.00 plus 22% VAT.
        ->assertJsonPath('data.invoices.0.total_gross', 68.32)
        ->json('data.invoices.0');

    $invoice = SalesInvoice::query()->with('items')->findOrFail($result['invoice_id']);

    expect($invoice->items)->toHaveCount(1)
        ->and((float) $invoice->items[0]->tax_rate)->toEqual(22.0)
        ->and($invoice->items[0]->product_id)->toBe($product->id)
        ->and((float) $invoice->items[0]->quantity)->toEqual(7.0)
        ->and((float) $invoice->total_net)->toEqual(56.0)
        ->and($invoice->notes)->toContain('2026-03-20');

    $batch = ReturnablePackagingLedgerEntry::query()->findOrFail($overdue['id']);
    $later = ReturnablePackagingLedgerEntry::query()->findOrFail($notDue['id']);
    $billed = ReturnablePackagingLedgerEntry::query()->where('movement_type', 'BILLED_UNRETURNED')->firstOrFail();

    expect((float) $batch->billed_qty)->toEqual(7.0)
        ->and((float) $batch->open_unreturned_qty)->toEqual(0.0)
        ->and($batch->billing_status)->toBe('OVERDUE_BILLED')
        ->and($batch->billed_invoice_id)->toBe($invoice->id)
        ->and((float) $later->open_unreturned_qty)->toEqual(4.0)
        ->and($later->billing_status)->toBe('OPEN')
        ->and((float) $billed->billed_qty)->toEqual(7.0)
        ->and($billed->document_id)->toBe($invoice->id)
        // 14 delivered - 3 returned - 7 billed = 4 still at the customer.
        ->and((float) $billed->balance_at_partner)->toEqual(4.0);

    // The balances are read on the reconciliation day: the second batch is not due yet.
    $this->travelTo('2026-03-20 09:00:00');
    $this->getJson(PKG_API.'/packaging/returnables/balances?overdue=1')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(PKG_API.'/packaging/returnables/balances')->assertOk()
        ->assertJsonPath('data.0.open_qty', 4)
        ->assertJsonPath('data.0.billed_qty', 7)
        ->assertJsonPath('data.0.deposit_held', 32);
});

test('reconciling twice never bills a container twice', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);
    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 5, '2026-01-10');

    $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20'])->assertOk()->assertJsonCount(1, 'data.invoices');
    $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20'])->assertOk()->assertJsonCount(0, 'data.invoices');

    expect(SalesInvoice::query()->count())->toBe(1)
        ->and(ReturnablePackagingLedgerEntry::query()->where('movement_type', 'BILLED_UNRETURNED')->count())->toBe(1);
});

test('one customer can be reconciled alone and a return after the billing does not reopen it', function (): void {
    $first = pkgCustomer();
    $second = pkgCustomer();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);
    pkgMove($this, $first, $container, 'DELIVERY_OUT', 2, '2026-01-10');
    pkgMove($this, $second, $container, 'DELIVERY_OUT', 3, '2026-01-10');

    $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20', 'partner_id' => $first->id])->assertOk()
        ->assertJsonCount(1, 'data.invoices')
        ->assertJsonPath('data.invoices.0.partner_id', $first->id)
        ->assertJsonPath('data.containers_billed', 2);

    $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20'])->assertOk()
        ->assertJsonCount(1, 'data.invoices')
        ->assertJsonPath('data.invoices.0.partner_id', $second->id);

    $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20', 'partner_id' => (string) Str::uuid()])->assertUnprocessable();
});

test('nothing is billed before the due date and the suppliers and carriers are never invoiced', function (): void {
    $customer = pkgCustomer();
    $carrier = pkgCustomer(['type' => 'supplier']);
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);
    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 5, '2026-03-01');
    pkgMove($this, $carrier, $container, 'DELIVERY_OUT', 5, '2026-01-01', ['partner_role' => 'CARRIER']);

    $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20'])->assertOk()
        ->assertJsonCount(0, 'data.invoices')
        ->assertJsonPath('data.containers_billed', 0);

    expect(SalesInvoice::query()->count())->toBe(0);
});

test('the console command bills every company with overdue containers and is registered in the scheduler', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);
    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 5, '2026-01-10');

    expect(Artisan::call('packaging:reconcile-unreturned-containers', ['--tenant' => $this->tenant->id, '--date' => '2026-03-20']))->toBe(0)
        ->and(Artisan::output())->toContain('5 containers billed');

    expect(SalesInvoice::query()->count())->toBe(1);

    $scheduled = collect(app(Schedule::class)->events())
        ->contains(static fn ($event): bool => str_contains((string) $event->command, 'packaging:reconcile-unreturned-containers'));

    expect($scheduled)->toBeTrue();
});

test('in Switzerland the unreturned deposit is billed in francs at the Swiss standard rate', function (): void {
    pkgSetUp($this, 'CH');
    $customer = pkgCustomer(['country' => 'CH', 'document_language' => 'de']);
    $container = pkgContainer($this, 'GEBINDE', 'PLASTIC_CRATE', 5.0, 30, 'CHF');

    $entry = pkgMove($this, $customer, $container, 'DELIVERY_OUT', 20, '2026-01-10');

    expect($entry['vat_exempt_regime'])->toBe('CH_ART_18_LIVA_INFO04');

    $result = $this->postJson(PKG_API.'/packaging/returnables/reconcile', ['reference_date' => '2026-03-20'])->assertOk()
        ->assertJsonPath('data.invoices.0.currency', 'CHF')
        // 20 crates at 5.00 = 100.00 plus 8.1% VAT.
        ->assertJsonPath('data.invoices.0.total_gross', 108.1)
        ->json('data.invoices.0');

    expect(SalesInvoice::query()->findOrFail($result['invoice_id'])->jurisdiction)->toBe('CH');
});
