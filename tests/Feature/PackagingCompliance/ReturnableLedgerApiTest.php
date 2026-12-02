<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

require_once __DIR__.'/PackagingSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => pkgSetUp($this));

test('a delivery opens a batch with its return date and the deposit regime of the country', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);

    $entry = pkgMove($this, $customer, $container, 'DELIVERY_OUT', 10, '2026-01-10');

    expect($entry['delivered_qty'])->toEqual(10.0)
        ->and($entry['open_unreturned_qty'])->toEqual(10.0)
        ->and($entry['balance_at_partner'])->toEqual(10.0)
        ->and($entry['due_return_date'])->toBe('2026-02-09')
        ->and($entry['deposit_unit_value'])->toEqual(8.0)
        ->and($entry['deposit_total_amount'])->toEqual(80.0)
        ->and($entry['vat_exempt_regime'])->toBe('IT_ART_15_N1')
        ->and($entry['billing_status'])->toBe('OPEN')
        ->and($entry['partner_name'])->toBe($customer->company_name)
        ->and($entry['container_code'])->toBe('EPAL');
});

test('a return settles the oldest batch first and keeps the running balance', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this);

    $first = pkgMove($this, $customer, $container, 'DELIVERY_OUT', 10, '2026-01-10');
    $second = pkgMove($this, $customer, $container, 'DELIVERY_OUT', 5, '2026-02-20');
    $return = pkgMove($this, $customer, $container, 'RETURN_IN', 12, '2026-02-25');

    expect($return['returned_qty'])->toEqual(12.0)
        ->and($return['balance_at_partner'])->toEqual(3.0);

    $oldest = ReturnablePackagingLedgerEntry::query()->findOrFail($first['id']);
    $newest = ReturnablePackagingLedgerEntry::query()->findOrFail($second['id']);

    expect((float) $oldest->open_unreturned_qty)->toEqual(0.0)
        ->and($oldest->billing_status)->toBe('FULLY_RETURNED')
        ->and((float) $newest->open_unreturned_qty)->toEqual(3.0)
        ->and($newest->billing_status)->toBe('PARTIALLY_RETURNED');
});

test('the balances count every container once and carry the deposit held and the overdue quantity', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);

    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 10, '2020-01-10');
    pkgMove($this, $customer, $container, 'RETURN_IN', 4, '2020-01-20');

    $response = $this->getJson(PKG_API.'/packaging/returnables/balances')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.delivered_qty', 10)
        ->assertJsonPath('data.0.returned_qty', 4)
        ->assertJsonPath('data.0.billed_qty', 0)
        ->assertJsonPath('data.0.open_qty', 6)
        ->assertJsonPath('data.0.deposit_held', 48)
        ->assertJsonPath('data.0.overdue_qty', 6)
        ->assertJsonPath('data.0.oldest_due_date', '2020-02-09')
        ->assertJsonPath('meta.total_deposit_held', 48)
        ->assertJsonPath('meta.overdue_partners', 1);

    expect($response->json('data.0.partner_name'))->toBe($customer->company_name);
});

test('the dashboard filters by role, container kind and overdue status', function (): void {
    $customer = pkgCustomer();
    $carrier = pkgCustomer(['type' => 'supplier', 'company_name' => 'Trasporti Rossi']);
    $epal = pkgContainer($this, 'EPAL');
    $keg = pkgContainer($this, 'KEG', 'KEG_FUSTO', 30.0, 90);

    pkgMove($this, $customer, $epal, 'DELIVERY_OUT', 5, '2020-01-10');
    pkgMove($this, $customer, $keg, 'DELIVERY_OUT', 2, now()->toDateString());
    pkgMove($this, $carrier, $epal, 'DELIVERY_OUT', 8, now()->toDateString(), ['partner_role' => 'CARRIER']);

    $this->getJson(PKG_API.'/packaging/returnables/balances')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(PKG_API.'/packaging/returnables/balances?partner_role=CARRIER')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.partner_name', 'Trasporti Rossi');
    $this->getJson(PKG_API.'/packaging/returnables/balances?container_kind=KEG_FUSTO')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.container_code', 'KEG');
    $this->getJson(PKG_API.'/packaging/returnables/balances?overdue=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.container_code', 'EPAL');
    $this->getJson(PKG_API.'/packaging/returnables/ledger?partner_id='.$customer->id.'&overdue=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.is_overdue', true);
    $this->getJson(PKG_API.'/packaging/returnables/ledger?billing_status=OPEN&per_page=2')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 3);
});

test('the partner statement lists the balances, the movements and the totals', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);

    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 10, '2020-01-10');
    pkgMove($this, $customer, $container, 'RETURN_IN', 3, '2020-01-15');

    $this->getJson(PKG_API.'/packaging/returnables/partners/'.$customer->id.'/statement')->assertOk()
        ->assertJsonPath('data.partner.name', $customer->company_name)
        ->assertJsonCount(2, 'data.entries')
        ->assertJsonCount(1, 'data.balances')
        ->assertJsonPath('data.totals.deposit_held', 56)
        ->assertJsonPath('data.totals.overdue_qty', 7);

    $this->getJson(PKG_API.'/packaging/returnables/partners/'.Str::uuid().'/statement')->assertNotFound();
});

test('a manual movement is validated: positive quantities, a known partner and container, a signed adjustment', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this);
    $base = ['partner_id' => $customer->id, 'partner_role' => 'CUSTOMER', 'container_type_id' => $container->id, 'movement_type' => 'DELIVERY_OUT', 'quantity' => 1];

    $this->postJson(PKG_API.'/packaging/returnables/movements', array_merge($base, ['quantity' => 0]))->assertUnprocessable()->assertJsonValidationErrors(['quantity']);
    $this->postJson(PKG_API.'/packaging/returnables/movements', array_merge($base, ['quantity' => -2]))->assertUnprocessable()->assertJsonValidationErrors(['quantity']);
    $this->postJson(PKG_API.'/packaging/returnables/movements', array_merge($base, ['movement_type' => 'BILLED_UNRETURNED']))->assertUnprocessable()->assertJsonValidationErrors(['movement_type']);
    $this->postJson(PKG_API.'/packaging/returnables/movements', array_merge($base, ['partner_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors(['partner_id']);
    $this->postJson(PKG_API.'/packaging/returnables/movements', array_merge($base, ['document_type' => 'delivery_note']))->assertUnprocessable()->assertJsonValidationErrors(['document_id']);

    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 6, '2026-03-01');

    // A negative adjustment lowers the balance like a return; a positive one opens a batch like a delivery.
    expect(pkgMove($this, $customer, $container, 'ADJUSTMENT', -2, '2026-03-02')['balance_at_partner'])->toEqual(4.0)
        ->and(pkgMove($this, $customer, $container, 'ADJUSTMENT', 3, '2026-03-03')['balance_at_partner'])->toEqual(7.0);
});

test('an inactive container cannot be moved', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this);

    $this->putJson(PKG_API.'/packaging/container-types/'.$container->id, [
        'code' => $container->code, 'container_type' => 'EPAL_PALLET', 'name' => $container->name, 'deposit_unit_value' => 8, 'currency' => 'EUR', 'max_return_days' => 30, 'is_active' => false,
    ])->assertOk();

    $this->postJson(PKG_API.'/packaging/returnables/movements', [
        'partner_id' => $customer->id, 'partner_role' => 'CUSTOMER', 'container_type_id' => $container->id, 'movement_type' => 'DELIVERY_OUT', 'quantity' => 1,
    ])->assertUnprocessable()->assertJsonPath('code', 'container_inactive');
});

test('the containers of a delivery note are listed with it and the packaging specifications suggest the pallets', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this);
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels((string) $container->id));
    $note = pkgNote($this, $customer, [[$product, 480]]);

    // 480 bottles = 40 cartons = 1 pallet.
    $this->getJson(PKG_API.'/ddt/'.$note->id.'/packaging/suggestions')->assertOk()
        ->assertJsonPath('data.containers.0.container_type_id', $container->id)
        ->assertJsonPath('data.containers.0.suggested_quantity', 1);

    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 1, '2026-03-10', ['document_type' => 'delivery_note', 'document_id' => $note->id]);

    $this->getJson(PKG_API.'/ddt/'.$note->id.'/packaging')->assertOk()
        ->assertJsonPath('data.document_type', 'delivery_note')
        ->assertJsonPath('data.country', 'IT')
        ->assertJsonCount(3, 'data.contributions')
        ->assertJsonCount(1, 'data.returnables')
        ->assertJsonPath('data.returnables.0.document_id', $note->id);
});

test('the ledger of one company is invisible to another', function (): void {
    $customer = pkgCustomer();
    $container = pkgContainer($this);
    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 4, '2026-03-01');

    $outsider = logisticsTenant('Altra Azienda');
    logisticsUser($outsider, 'admin');

    $this->getJson(PKG_API.'/packaging/returnables/ledger')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(PKG_API.'/packaging/returnables/balances')->assertOk()->assertJsonCount(0, 'data');
});
