<?php

declare(strict_types=1);

use App\Models\PosSale;
use App\Models\PriceList;
use App\Models\PriceListItem;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Models\Warehouse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Laravel\Sanctum\Sanctum;
use Modules\FiscalRetail\Models\RetailChannelEvent;
use Modules\FiscalRetail\Models\RetailGiftCard;
use Modules\FiscalRetail\Models\RetailStockReservation;
use Modules\FiscalRetail\Models\RetailSyncConflict;
use Modules\FiscalRetail\Services\GiftCardService;
use Modules\FiscalRetail\Services\StockReservationService;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = Tenant::create(['name' => 'Omni '.Str::random(4), 'legal_name' => 'Omni Srl', 'vat_number' => '00811720580', 'fiscal_code' => '00811720580', 'country' => 'IT', 'default_currency' => 'EUR']);
    $user = User::create(['name' => 'Owner '.Str::random(4), 'email' => Str::random(10).'@omni-test.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $user->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($this->tenant);
    Sanctum::actingAs($user);
    $this->withHeaders(['X-Tenant-Id' => (string) $this->tenant->id]);

    $this->warehouse = Warehouse::create(['tenant_id' => $this->tenant->id, 'code' => 'MAIN', 'name' => 'Main', 'is_primary' => true]);
    $this->product = Product::create(['tenant_id' => $this->tenant->id, 'sku' => 'OMNI-1', 'name' => 'Omni widget', 'barcode' => '8000000000017', 'cost_price' => 5, 'sale_price' => 10, 'tax_rate' => 22, 'track_inventory' => true]);
    $this->postJson('/api/v1/inventory/stock-adjustments', ['product_id' => $this->product->id, 'quantity' => 10])->assertCreated();
});

afterEach(fn () => app(TenantContext::class)->clear());

function omniSession(?string $terminalId = null, string $float = '100.00'): string
{
    $terminalId ??= test()->postJson('/api/v1/fiscal-retail/pos/terminals', ['terminal_code' => 'T-'.Str::random(5), 'name' => 'Counter'])->assertCreated()->json('data.id');

    return test()->postJson('/api/v1/retail/pos/sessions', ['pos_terminal_id' => $terminalId, 'opening_float' => $float])->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function omniSale(string $session, array $overrides = []): array
{
    return [
        'client_uuid' => (string) Str::uuid(),
        'pos_session_id' => $session,
        'offline_receipt_number' => 'OFF-'.random_int(10000, 99999),
        'offline_created_at' => now()->subMinutes(5)->toIso8601String(),
        'items' => [['product_id' => test()->product->id, 'quantity' => 1]],
        'payments' => [['method' => 'cash', 'amount' => 20]],
        ...$overrides,
    ];
}

test('a till is configured with warehouse, price list, payment methods and fiscal printer', function (): void {
    $list = PriceList::create(['name' => 'Retail', 'currency' => 'EUR', 'is_active' => true]);

    $created = $this->postJson('/api/v1/fiscal-retail/pos/terminals', [
        'terminal_code' => 'FRONT-1',
        'name' => 'Front desk',
        'branch_name' => 'Milano',
        'warehouse_id' => $this->warehouse->id,
        'price_list_id' => $list->id,
        'fiscal_printer_model' => 'RT-3000',
        'rt_serial_number' => '99MEY012345',
        'payment_methods' => ['cash', 'card', 'gift_card'],
        'receipt_prefix' => 'MI',
    ])->assertCreated()->assertJsonPath('data.warehouse_id', $this->warehouse->id)->assertJsonPath('data.offline_enabled', true)->json('data');

    $this->putJson("/api/v1/fiscal-retail/pos/terminals/{$created['id']}", ['name' => 'Front desk 1', 'offline_enabled' => false])
        ->assertOk()
        ->assertJsonPath('data.name', 'Front desk 1')
        ->assertJsonPath('data.offline_enabled', false)
        ->assertJsonPath('data.payment_methods', ['cash', 'card', 'gift_card']);

    $this->postJson('/api/v1/fiscal-retail/pos/terminals', ['terminal_code' => 'FRONT-1', 'name' => 'Duplicate'])->assertUnprocessable()->assertJsonValidationErrors('terminal_code');
    $this->postJson('/api/v1/fiscal-retail/pos/terminals', ['terminal_code' => 'X', 'name' => 'X', 'warehouse_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
    $this->getJson('/api/v1/fiscal-retail/pos/terminals')->assertOk()->assertJsonCount(1, 'data');
});

test('a till with an open session cannot be deleted', function (): void {
    $terminal = $this->postJson('/api/v1/fiscal-retail/pos/terminals', ['terminal_code' => 'T-DEL', 'name' => 'Counter'])->assertCreated()->json('data.id');
    $session = omniSession($terminal);

    $this->deleteJson("/api/v1/fiscal-retail/pos/terminals/{$terminal}")->assertUnprocessable();

    $this->postJson("/api/v1/retail/pos/sessions/{$session}/close", ['closing_cash' => 100])->assertOk();
    $this->deleteJson("/api/v1/fiscal-retail/pos/terminals/{$terminal}")->assertNoContent();
});

test('another company cannot read or change a till', function (): void {
    $terminal = $this->postJson('/api/v1/fiscal-retail/pos/terminals', ['terminal_code' => 'T-OWN', 'name' => 'Mine'])->assertCreated()->json('data.id');

    $other = Tenant::create(['name' => 'Other '.Str::random(4), 'legal_name' => 'Other Srl', 'vat_number' => '00811720580', 'fiscal_code' => '00811720580', 'country' => 'IT', 'default_currency' => 'EUR']);
    $stranger = User::create(['name' => 'Stranger', 'email' => Str::random(10).'@omni-other.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $stranger->tenants()->attach($other->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($other);
    Sanctum::actingAs($stranger);
    $this->withHeaders(['X-Tenant-Id' => (string) $other->id]);

    $this->getJson("/api/v1/fiscal-retail/pos/terminals/{$terminal}")->assertNotFound();
    $this->getJson('/api/v1/fiscal-retail/pos/terminals')->assertOk()->assertJsonCount(0, 'data');
});

test('offline sales are taken in once: sending them again returns the same sale', function (): void {
    $session = omniSession();
    $first = omniSale($session);
    $second = omniSale($session);

    $response = $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [$first, $second]])->assertOk()->assertJsonPath('meta.created', 2);
    $receipts = collect($response->json('data'))->pluck('receipt_number', 'client_uuid');

    $again = $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [$first]])->assertOk()->assertJsonPath('meta.duplicate', 1)->assertJsonPath('data.0.status', 'duplicate');

    expect($again->json('data.0.receipt_number'))->toBe($receipts[$first['client_uuid']])
        ->and(PosSale::query()->count())->toBe(2)
        ->and(PosSale::query()->where('client_uuid', $first['client_uuid'])->value('offline_receipt_number'))->toBe($first['offline_receipt_number']);
});

test('offline sales get sequential receipt numbers in the order the till made them', function (): void {
    $session = omniSession();
    $older = omniSale($session, ['offline_created_at' => now()->subHour()->toIso8601String()]);
    $newer = omniSale($session, ['offline_created_at' => now()->subMinutes(10)->toIso8601String()]);

    $data = $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [$newer, $older]])->assertOk()->json('data');
    $numbers = collect($data)->pluck('receipt_number', 'client_uuid');

    expect($data[0]['client_uuid'])->toBe($older['client_uuid'])
        ->and(strcmp($numbers[$older['client_uuid']], $numbers[$newer['client_uuid']]))->toBeLessThan(0);
});

test('an offline sale for a closed session becomes a conflict a manager can book on an open session', function (): void {
    $closed = omniSession();
    $this->postJson("/api/v1/retail/pos/sessions/{$closed}/close", ['closing_cash' => 100])->assertOk();
    $sale = omniSale($closed);

    $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [$sale]])->assertOk()->assertJsonPath('data.0.status', 'conflict')->assertJsonPath('meta.conflict', 1);
    expect(PosSale::query()->count())->toBe(0);

    // The same sale sent again stays one conflict.
    $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [$sale]])->assertOk()->assertJsonPath('data.0.status', 'conflict');
    expect(RetailSyncConflict::query()->count())->toBe(1);

    $conflict = $this->getJson('/api/v1/fiscal-retail/pos/sync/conflicts')->assertOk()->json('data.0');
    $open = omniSession();

    $this->postJson("/api/v1/fiscal-retail/pos/sync/conflicts/{$conflict['id']}/resolve", ['action' => 'reassign', 'pos_session_id' => $closed])->assertUnprocessable();
    $this->postJson("/api/v1/fiscal-retail/pos/sync/conflicts/{$conflict['id']}/resolve", ['action' => 'reassign', 'pos_session_id' => $open])->assertOk()->assertJsonPath('data.resolved_at', fn ($value) => $value !== null);

    expect(PosSale::query()->where('client_uuid', $sale['client_uuid'])->value('pos_session_id'))->toBe($open);
    $this->postJson("/api/v1/fiscal-retail/pos/sync/conflicts/{$conflict['id']}/resolve", ['action' => 'discard'])->assertUnprocessable();
});

test('a conflict can be discarded', function (): void {
    $closed = omniSession();
    $this->postJson("/api/v1/retail/pos/sessions/{$closed}/close", ['closing_cash' => 100])->assertOk();
    $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [omniSale($closed)]])->assertOk();
    $conflict = RetailSyncConflict::query()->firstOrFail();

    $this->postJson("/api/v1/fiscal-retail/pos/sync/conflicts/{$conflict->id}/resolve", ['action' => 'discard', 'note' => 'Customer left'])->assertOk()->assertJsonPath('data.resolution', 'Customer left');
    expect(PosSale::query()->count())->toBe(0);
});

test('a ticket sent with a client uuid is idempotent', function (): void {
    $session = omniSession();
    $payload = ['pos_session_id' => $session, 'client_uuid' => (string) Str::uuid(), 'items' => [['product_id' => $this->product->id, 'quantity' => 1]], 'payments' => [['method' => 'cash', 'amount' => 20]]];

    $first = $this->postJson('/api/v1/fiscal-retail/pos/tickets', $payload)->assertCreated()->json('data.id');
    $second = $this->postJson('/api/v1/fiscal-retail/pos/tickets', $payload)->assertOk()->json('data.id');

    expect($second)->toBe($first)->and(PosSale::query()->count())->toBe(1);
});

test('a gift card pays part of a sale and cannot be spent twice', function (): void {
    $session = omniSession();
    $card = $this->postJson('/api/v1/fiscal-retail/pos/gift-cards', ['type' => 'gift_card', 'amount' => 15, 'code' => 'GIFT-TEST'])->assertCreated()->assertJsonPath('data.balance', '15.00')->json('data');

    $this->postJson('/api/v1/fiscal-retail/pos/tickets', [
        'pos_session_id' => $session,
        'items' => [['product_id' => $this->product->id, 'quantity' => 1]],
        'payments' => [['method' => 'gift_card', 'amount' => 10, 'reference' => 'gift-test'], ['method' => 'cash', 'amount' => 3]],
    ])->assertCreated();

    $this->getJson('/api/v1/fiscal-retail/pos/gift-cards/lookup/GIFT-TEST')->assertOk()->assertJsonPath('data.balance', '5.00');

    $this->postJson('/api/v1/fiscal-retail/pos/tickets', [
        'pos_session_id' => $session,
        'items' => [['product_id' => $this->product->id, 'quantity' => 1]],
        'payments' => [['method' => 'gift_card', 'amount' => 12.2, 'reference' => 'GIFT-TEST']],
    ])->assertUnprocessable()->assertJsonValidationErrors('payments');

    expect(PosSale::query()->count())->toBe(1)->and((string) RetailGiftCard::query()->find($card['id'])->balance)->toBe('5.00');
});

test('a gift card payment needs the code of the card', function (): void {
    $session = omniSession();

    $this->postJson('/api/v1/fiscal-retail/pos/tickets', [
        'pos_session_id' => $session,
        'items' => [['product_id' => $this->product->id, 'quantity' => 1]],
        'payments' => [['method' => 'gift_card', 'amount' => 12.2]],
    ])->assertUnprocessable();
});

test('a card that is empty, expired or cancelled cannot be redeemed', function (): void {
    $cards = app(GiftCardService::class);
    $expired = $cards->issue('voucher', '20.00', null, now()->addDay(), 'EXPIRES');
    RetailGiftCard::query()->whereKey($expired->id)->update(['expires_at' => now()->subDay()]);
    $cancelled = $cards->issue('gift_card', '20.00', null, null, 'CANCELLED');
    $cards->cancel($cancelled);
    $spent = $cards->issue('gift_card', '5.00', null, null, 'SPENT');
    $cards->redeem('SPENT', '5.00');

    expect(fn () => $cards->redeem('EXPIRES', '1.00'))->toThrow(ValidationException::class)
        ->and(fn () => $cards->redeem('CANCELLED', '1.00'))->toThrow(ValidationException::class)
        ->and(fn () => $cards->redeem('SPENT', '1.00'))->toThrow(ValidationException::class)
        ->and($spent->refresh()->status)->toBe('redeemed')
        ->and($expired->refresh()->status)->toBe('expired');
});

test('a return refunded as store credit issues a voucher that pays the next sale', function (): void {
    $session = omniSession();
    $ticket = $this->postJson('/api/v1/fiscal-retail/pos/tickets', [
        'pos_session_id' => $session,
        'items' => [['product_id' => $this->product->id, 'quantity' => 2]],
        'payments' => [['method' => 'cash', 'amount' => 25]],
    ])->assertCreated()->json('data');

    $return = $this->postJson("/api/v1/fiscal-retail/pos/sales/{$ticket['id']}/refund", ['pos_session_id' => $session, 'refund_method' => 'store_credit'])->assertCreated()->json('data');

    expect($return['store_credit_code'])->not->toBeNull();
    $this->getJson("/api/v1/fiscal-retail/pos/gift-cards/lookup/{$return['store_credit_code']}")->assertOk()->assertJsonPath('data.type', 'store_credit')->assertJsonPath('data.balance', $return['total_gross']);

    $this->postJson('/api/v1/fiscal-retail/pos/tickets', [
        'pos_session_id' => $session,
        'items' => [['product_id' => $this->product->id, 'quantity' => 1]],
        'payments' => [['method' => 'store_credit', 'amount' => 12.2, 'reference' => $return['store_credit_code']]],
    ])->assertCreated();
});

test('the catalogue shows the price list price, the vat rate and the stock that can be sold', function (): void {
    $list = PriceList::create(['name' => 'Outlet', 'currency' => 'EUR', 'is_active' => true]);
    PriceListItem::create(['price_list_id' => $list->id, 'product_id' => $this->product->id, 'price' => 8, 'min_quantity' => 1]);
    $terminal = $this->postJson('/api/v1/fiscal-retail/pos/terminals', ['terminal_code' => 'OUT-1', 'name' => 'Outlet', 'price_list_id' => $list->id, 'warehouse_id' => $this->warehouse->id])->assertCreated()->json('data.id');

    $default = $this->getJson('/api/v1/fiscal-retail/omnichannel/catalog?search=OMNI')->assertOk()->json('data.0');
    $outlet = $this->getJson("/api/v1/fiscal-retail/omnichannel/catalog?pos_terminal_id={$terminal}&search=8000000000017")->assertOk()->json('data.0');

    expect($default['unit_price'])->toBe('10.0000')
        ->and($outlet['unit_price'])->toBe('8.0000')
        ->and($outlet['tax_rate'])->toBe('22.00')
        ->and((float) $outlet['available'])->toBe(10.0);

    // The till prices its tickets from the same list.
    $session = omniSession($terminal);
    $ticket = $this->postJson('/api/v1/fiscal-retail/pos/tickets', ['pos_session_id' => $session, 'items' => [['product_id' => $this->product->id, 'quantity' => 1]], 'payments' => [['method' => 'cash', 'amount' => 10]]])->assertCreated()->json('data');
    expect($ticket['total_net'])->toBe('8.00');
});

test('channels cannot hold more stock than is left to sell', function (): void {
    $service = app(StockReservationService::class);

    $web = $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations', ['channel' => 'ecommerce', 'reference' => 'WEB-1', 'lines' => [['product_id' => $this->product->id, 'quantity' => 7]]])->assertCreated()->json('data');
    expect($web)->toHaveCount(1)->and($service->available((string) $this->product->id))->toBe('3.0000');

    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations', ['channel' => 'marketplace', 'reference' => 'MKT-1', 'lines' => [['product_id' => $this->product->id, 'quantity' => 4]]])->assertUnprocessable()->assertJsonValidationErrors('lines.0.quantity');
    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations', ['channel' => 'pos', 'reference' => 'HOLD-1', 'lines' => [['product_id' => $this->product->id, 'quantity' => 3]]])->assertCreated();

    expect($service->available((string) $this->product->id))->toBe('0.0000');

    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations/WEB-1/release')->assertOk()->assertJsonPath('data.changed', 1);
    expect($service->available((string) $this->product->id))->toBe('7.0000');

    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations/HOLD-1/commit')->assertOk()->assertJsonPath('data.changed', 1);
    expect(RetailStockReservation::query()->where('reference', 'HOLD-1')->value('status'))->toBe('committed');
});

test('an order reserves all its lines or none', function (): void {
    $other = Product::create(['tenant_id' => $this->tenant->id, 'sku' => 'OMNI-2', 'name' => 'Scarce', 'cost_price' => 1, 'sale_price' => 2, 'tax_rate' => 22, 'track_inventory' => true]);

    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations', ['channel' => 'ecommerce', 'reference' => 'WEB-2', 'lines' => [
        ['product_id' => $this->product->id, 'quantity' => 2],
        ['product_id' => $other->id, 'quantity' => 1],
    ]])->assertUnprocessable();

    expect(RetailStockReservation::query()->count())->toBe(0);
});

test('holds that expired give their stock back', function (): void {
    $service = app(StockReservationService::class);
    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations', ['channel' => 'ecommerce', 'reference' => 'WEB-3', 'ttl_minutes' => 15, 'lines' => [['product_id' => $this->product->id, 'quantity' => 6]]])->assertCreated();

    expect($service->available((string) $this->product->id))->toBe('4.0000');

    $this->travel(20)->minutes();
    expect($service->available((string) $this->product->id))->toBe('10.0000')->and($service->expireStale())->toBe(1);
});

test('sales, closures and orders appear in the channel feed in order', function (): void {
    $session = omniSession();
    $this->postJson('/api/v1/fiscal-retail/pos/tickets', ['pos_session_id' => $session, 'items' => [['product_id' => $this->product->id, 'quantity' => 1]], 'payments' => [['method' => 'cash', 'amount' => 20]]])->assertCreated();
    $this->postJson('/api/v1/fiscal-retail/omnichannel/reservations', ['channel' => 'ecommerce', 'reference' => 'WEB-4', 'lines' => [['product_id' => $this->product->id, 'quantity' => 1]]])->assertCreated();
    $this->postJson("/api/v1/retail/pos/sessions/{$session}/close", ['closing_cash' => 120])->assertOk();

    $types = collect($this->getJson('/api/v1/fiscal-retail/omnichannel/events?limit=100')->assertOk()->json('data'))->pluck('type');

    expect($types)->toContain('pos_sale_completed', 'stock_updated', 'order_placed', 'session_closed')
        ->and($types->search('pos_sale_completed'))->toBeLessThan($types->search('session_closed'));

    $first = RetailChannelEvent::query()->orderBy('id')->first();
    $after = $this->getJson("/api/v1/fiscal-retail/omnichannel/events?after={$first->id}&limit=100")->assertOk();

    expect($after->json('data'))->toHaveCount(RetailChannelEvent::query()->count() - 1)
        ->and($after->json('meta.next_cursor'))->toBe(RetailChannelEvent::query()->orderByDesc('id')->value('id'));
});

test('the overview sums the day by channel and the open items', function (): void {
    $session = omniSession();
    $this->postJson('/api/v1/fiscal-retail/pos/tickets', ['pos_session_id' => $session, 'items' => [['product_id' => $this->product->id, 'quantity' => 1]], 'payments' => [['method' => 'cash', 'amount' => 20]]])->assertCreated();
    $this->postJson('/api/v1/fiscal-retail/pos/gift-cards', ['type' => 'voucher', 'amount' => 30])->assertCreated();

    $this->getJson('/api/v1/fiscal-retail/omnichannel/overview')->assertOk()
        ->assertJsonPath('data.open_sessions', 1)
        ->assertJsonPath('data.sales_today.0.channel', 'pos')
        ->assertJsonPath('data.sales_today.0.count', 1)
        ->assertJsonPath('data.gift_card_liability', '30.00')
        ->assertJsonPath('data.open_conflicts', 0);

    $stock = $this->getJson('/api/v1/fiscal-retail/omnichannel/stock')->assertOk()->json('data');
    expect(collect($stock)->firstWhere('product_id', (string) $this->product->id)['sellable'])->toBe('9.0000');
});

test('the retail endpoints need the fiscal retail module permission', function (): void {
    $member = User::create(['name' => 'Viewer', 'email' => Str::random(10).'@omni-viewer.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $member->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'viewer']);
    Sanctum::actingAs($member);

    $this->postJson('/api/v1/fiscal-retail/pos/gift-cards', ['type' => 'voucher', 'amount' => 5])->assertForbidden();
    $this->postJson('/api/v1/fiscal-retail/pos/sync/sales', ['sales' => [omniSale((string) Str::uuid())]])->assertForbidden();
});
