<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Tests\Support\PosTerminalScenario;

uses(PosTerminalScenario::class);

beforeEach(fn () => $this->posBoot());

afterEach(fn () => app(TenantContext::class)->clear());

it('manages terminals with their defaults and settings', function (): void {
    $terminal = $this->posTerminal(['settings' => ['shortcuts' => ['park' => 'F7'], 'loyalty_point_value' => '0.05']]);

    expect($terminal['jurisdiction'])->toBe('IT')
        ->and($terminal['settings']['shortcuts']['park'])->toBe('F7')
        ->and($terminal['settings']['shortcuts']['search'])->toBe('F2')
        ->and($terminal['settings']['loyalty_point_value'])->toBe('0.0500')
        ->and($terminal['allow_offline_mode'])->toBeTrue();

    $this->putJson('/api/v1/pos-terminal/terminals/'.$terminal['id'], ['name' => 'Back counter'])->assertOk()->assertJsonPath('data.name', 'Back counter');
    $this->postJson('/api/v1/pos-terminal/terminals', ['terminal_code' => $terminal['terminal_code'], 'name' => 'Dup', 'warehouse_id' => (string) $this->warehouse->id])->assertUnprocessable();
    $this->getJson('/api/v1/pos-terminal/terminals?active=1')->assertOk()->assertJsonCount(1, 'data');
    $this->deleteJson('/api/v1/pos-terminal/terminals/'.$terminal['id'])->assertOk();
});

it('opens one session per terminal and refuses a second one', function (): void {
    $terminal = $this->posTerminal();
    $first = $this->posOpenSession($terminal['id'], '150.00');

    $this->postJson('/api/v1/pos-terminal/sessions', ['pos_terminal_id' => $terminal['id'], 'opening_cash_float' => '10'])
        ->assertUnprocessable()->assertJsonPath('code', 'session_already_open');
    $this->getJson('/api/v1/pos-terminal/sessions/current?pos_terminal_id='.$terminal['id'])->assertOk()->assertJsonPath('data.id', $first)->assertJsonPath('data.status', 'open');
    $this->deleteJson('/api/v1/pos-terminal/terminals/'.$terminal['id'])->assertUnprocessable();
});

it('keeps the expected cash hidden while the session is open', function (): void {
    $session = $this->posOpenSession($this->posTerminal()['id'], '100.00');

    $this->getJson('/api/v1/pos-terminal/sessions/'.$session)->assertOk()
        ->assertJsonPath('data.opening_cash_float', '100.00')
        ->assertJsonMissingPath('data.expected_closing_cash');
});

it('records idempotent cash movements and reflects them in the X report', function (): void {
    $session = $this->posOpenSession($this->posTerminal()['id'], '100.00');
    $uuid = (string) Str::uuid();
    $payload = ['client_offline_uuid' => $uuid, 'type' => 'cash_in', 'amount' => '50.00', 'reason' => 'Change float'];

    $this->postJson("/api/v1/pos-terminal/sessions/{$session}/cash-movements", $payload)->assertCreated();
    $this->postJson("/api/v1/pos-terminal/sessions/{$session}/cash-movements", $payload)->assertOk();
    $this->postJson("/api/v1/pos-terminal/sessions/{$session}/cash-movements", ['client_offline_uuid' => (string) Str::uuid(), 'type' => 'safe_drop', 'amount' => '30.00'])->assertCreated();
    $this->postJson("/api/v1/pos-terminal/sessions/{$session}/cash-movements", ['client_offline_uuid' => (string) Str::uuid(), 'type' => 'cash_out', 'amount' => '500.00'])
        ->assertUnprocessable()->assertJsonPath('code', 'cash_drawer_insufficient');

    $this->getJson("/api/v1/pos-terminal/sessions/{$session}/cash-movements")->assertOk()->assertJsonCount(2, 'data');

    $x = $this->getJson("/api/v1/pos-terminal/sessions/{$session}/x-report")->assertOk()->json('data');
    expect($x['cash']['cash_in'])->toBe('50.00')
        ->and($x['cash']['safe_drops'])->toBe('30.00')
        ->and($x['cash']['expected_closing_cash'])->toBe('120.00');

    $this->getJson("/api/v1/pos-terminal/sessions/{$session}/x-report?blind=1")->assertOk()->assertJsonMissingPath('data.cash.expected_closing_cash');
});

it('parks, lists and discards carts, and blocks the closure while carts are parked', function (): void {
    $session = $this->posOpenSession($this->posTerminal()['id']);
    $cart = $this->posOrder($session, [$this->posLine($this->widget, '2')], [], ['note' => 'Table 4', 'table_label' => 'T4']);

    $order = $this->postJson('/api/v1/pos-terminal/orders/park', $cart)->assertCreated()->assertJsonPath('data.status', 'parked')->json('data');
    $this->postJson('/api/v1/pos-terminal/orders/park', $cart)->assertCreated();
    $this->getJson("/api/v1/pos-terminal/sessions/{$session}/parked-orders")->assertOk()->assertJsonCount(1, 'data');
    expect($this->posStock($this->widget))->toBe(20.0);

    $this->postJson("/api/v1/pos-terminal/sessions/{$session}/close", ['counted_closing_cash' => '100'])->assertUnprocessable()->assertJsonPath('code', 'parked_orders_pending');

    $this->deleteJson('/api/v1/pos-terminal/orders/'.$order['id'])->assertOk();
    $this->getJson("/api/v1/pos-terminal/sessions/{$session}/parked-orders")->assertOk()->assertJsonCount(0, 'data');
});

it('serves the catalog snapshot for offline selling', function (): void {
    $terminal = $this->posTerminal();
    $this->posCustomer('Bianchi Spa');

    $snapshot = $this->getJson('/api/v1/pos-terminal/catalog-snapshot?pos_terminal_id='.$terminal['id'])->assertOk()->json('data');
    $widget = collect($snapshot['products'])->firstWhere('sku', 'WID-1');

    expect($widget['stock_quantity'])->toBe('20.0000')
        ->and($widget['barcodes'])->toContain((string) $this->widget->barcode)
        ->and($widget['unit_price_net'])->toBe('10.0000')
        ->and($widget['vat_rate'])->toBe('22.00')
        ->and($snapshot['warehouse']['code'])->toBe('SHOP')
        ->and(collect($snapshot['customers'])->pluck('display_name'))->toContain('Bianchi Spa')
        ->and($snapshot['terminal']['id'])->toBe($terminal['id']);
});

it('refuses roles outside the POS module', function (): void {
    $this->posAct($this->posUser('member'));
    $this->getJson('/api/v1/pos-terminal/terminals')->assertForbidden();
});
