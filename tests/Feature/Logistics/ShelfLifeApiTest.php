<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\SalesOrder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\CustomerShelfLifeRule;
use Modules\Inventory\Models\StockPickList;

require_once __DIR__.'/fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse();
});

test('the dashboard counts stock per traffic light and values it', function (): void {
    $item = logisticsItem(['standard_cost' => 2, 'current_moving_average_cost' => 0]);
    $bin = fn (string $code) => logisticsBin($this->warehouse, bin: $code);
    logisticsQuant($bin('B1'), $item, '10', logisticsLot($item, ['expiration_date' => now()->addDays(200)]));
    logisticsQuant($bin('B2'), $item, '5', logisticsLot($item, ['expiration_date' => now()->addDays(60)]));
    logisticsQuant($bin('B3'), $item, '3', logisticsLot($item, ['expiration_date' => now()->addDays(10)]));
    logisticsQuant($bin('B4'), $item, '2', logisticsLot($item, ['expiration_date' => now()->subDays(3)]));
    logisticsQuant(logisticsBin($this->warehouse, 'quarantine', bin: 'Q1'), $item, '4', logisticsLot($item, ['expiration_date' => now()->addDays(5), 'compliance_status' => 'quarantine']));
    logisticsQuant($bin('B5'), $item, '9');

    $response = $this->getJson('/api/v1/inventory/shelf-life/dashboard')->assertOk();

    expect($response->json('kpis.buckets.green.quantity'))->toBe('10.0000')
        ->and($response->json('kpis.buckets.yellow.lots'))->toBe(1)
        ->and($response->json('kpis.buckets.red.quantity'))->toBe('7.0000')
        ->and($response->json('kpis.buckets.black.value'))->toBe('4.0000')
        ->and($response->json('kpis.expiring_soon_value'))->toBe('14.0000')
        ->and($response->json('kpis.quarantine_value'))->toBe('8.0000')
        ->and($response->json('meta.total'))->toBe(5);

    $red = $this->getJson('/api/v1/inventory/shelf-life/dashboard?traffic_light=red')->assertOk();
    expect(array_unique(array_column($red->json('data'), 'traffic_light')))->toBe(['red'])
        ->and($red->json('meta.total'))->toBe(2)
        ->and($red->json('data.0.remaining_days'))->toBeInt();
});

test('the dashboard filters by search and exposes the residual percentage', function (): void {
    $item = logisticsItem(['shelf_life_days' => 100]);
    $lot = logisticsLot($item, ['lot_number' => 'FIND-ME', 'production_date' => now()->subDays(50), 'expiration_date' => now()->addDays(50)]);
    logisticsQuant(logisticsBin($this->warehouse), $item, '5', $lot);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', logisticsLot($item, ['lot_number' => 'OTHER', 'expiration_date' => now()->addDays(300)]));

    $response = $this->getJson('/api/v1/inventory/shelf-life/dashboard?search=find')->assertOk();

    expect($response->json('meta.total'))->toBe(1)
        ->and($response->json('data.0.lot_number'))->toBe('FIND-ME')
        ->and($response->json('data.0.residual_percent'))->toEqual(50.0)
        ->and($response->json('data.0.traffic_light'))->toBe('yellow');
});

test('a rejected filter answers 422', function (): void {
    $this->getJson('/api/v1/inventory/shelf-life/dashboard?traffic_light=purple')->assertUnprocessable();
});

test('shelf-life rules are created, listed, updated and deleted by managers', function (): void {
    $customer = Contact::factory()->create(['company_name' => 'Retail Chain', 'type' => 'client']);

    $created = $this->postJson('/api/v1/sales/shelf-life-rules', [
        'customer_id' => $customer->id,
        'min_residual_percent' => 70,
        'enforcement_mode' => 'hard_block',
        'reference_date_type' => 'delivery_date',
    ])->assertCreated()
        ->assertJsonPath('customer_name', 'Retail Chain')
        ->assertJsonPath('min_residual_percent', 70)
        ->assertJsonPath('specificity_tier', 3);

    $id = $created->json('id');

    $this->getJson('/api/v1/sales/shelf-life-rules?customer_id='.$customer->id)->assertOk()->assertJsonPath('meta.total', 1);
    $this->putJson("/api/v1/sales/shelf-life-rules/{$id}", [
        'customer_id' => $customer->id,
        'min_residual_days' => 45,
        'min_residual_percent' => 60,
        'enforcement_mode' => 'warn_with_override',
        'reference_date_type' => 'delivery_date',
    ])->assertOk()->assertJsonPath('min_residual_days', 45)->assertJsonPath('enforcement_mode', 'warn_with_override');
    $this->deleteJson("/api/v1/sales/shelf-life-rules/{$id}")->assertNoContent();

    expect(CustomerShelfLifeRule::query()->count())->toBe(0);
});

test('a rule needs a scope and a minimum', function (): void {
    $this->postJson('/api/v1/sales/shelf-life-rules', ['min_residual_days' => 10, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'order_date'])
        ->assertUnprocessable()->assertJsonValidationErrors(['customer_id', 'sales_channel']);

    $this->postJson('/api/v1/sales/shelf-life-rules', ['sales_channel' => 'GDO', 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'order_date'])
        ->assertUnprocessable()->assertJsonValidationErrors(['min_residual_days', 'min_residual_percent']);

    $this->postJson('/api/v1/sales/shelf-life-rules', ['sales_channel' => 'GDO', 'min_residual_percent' => 140, 'enforcement_mode' => 'nope', 'reference_date_type' => 'order_date'])
        ->assertUnprocessable()->assertJsonValidationErrors(['min_residual_percent', 'enforcement_mode']);
});

test('only managers change the rules or run the quarantine sweep', function (): void {
    logisticsUser($this->tenant, 'member');
    $payload = ['sales_channel' => 'GDO', 'min_residual_days' => 10, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'order_date'];

    $this->postJson('/api/v1/sales/shelf-life-rules', $payload)->assertForbidden();
    $this->postJson('/api/v1/inventory/shelf-life/run-quarantine-check')->assertForbidden();
    $this->getJson('/api/v1/sales/shelf-life-rules')->assertOk();
});

test('the rules of another tenant are invisible', function (): void {
    CustomerShelfLifeRule::create(['sales_channel' => 'GDO', 'min_residual_days' => 5, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'order_date']);
    $other = logisticsTenant('Beta Logistica');
    logisticsUser($other);

    $this->getJson('/api/v1/sales/shelf-life-rules')->assertOk()->assertJsonPath('meta.total', 0);
});

test('allocate-fefo simulates a plan without holding stock and executes it into a pick list', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    $late = logisticsLot($item, ['expiration_date' => now()->addDays(120)]);
    $early = logisticsLot($item, ['expiration_date' => now()->addDays(40)]);
    $lateQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '10', $late);
    $earlyQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '4', $early);
    $payload = ['warehouse_id' => $this->warehouse->id, 'items' => [['stock_item_id' => $item->id, 'quantity' => 6]]];

    $simulated = $this->postJson('/api/v1/warehouse/picking/allocate-fefo', $payload)->assertOk()
        ->assertJsonPath('mode', 'simulate')
        ->assertJsonPath('pick_list_id', null)
        ->assertJsonPath('items.0.lines.0.lot_id', $early->id)
        ->assertJsonPath('items.0.lines.1.lot_id', $late->id);

    expect($simulated->json('items.0.allocated'))->toBe('6.0000')
        ->and((string) $earlyQuant->fresh()->quantity_reserved)->toBe('0.0000');

    $executed = $this->postJson('/api/v1/warehouse/picking/allocate-fefo', $payload + ['mode' => 'execute'])->assertOk()
        ->assertJsonPath('mode', 'execute');

    $list = StockPickList::query()->with('lines')->findOrFail($executed->json('pick_list_id'));

    expect((string) $earlyQuant->fresh()->quantity_reserved)->toBe('4.0000')
        ->and((string) $lateQuant->fresh()->quantity_reserved)->toBe('2.0000')
        ->and($list->lines)->toHaveCount(2)
        ->and($list->lines->pluck('lot_id')->all())->toEqualCanonicalizing([$early->id, $late->id]);
});

test('allocate-fefo reports a shortfall that fails the customer agreement', function (): void {
    $customer = Contact::factory()->create(['company_name' => 'Retail Chain', 'type' => 'client']);
    CustomerShelfLifeRule::create(['customer_id' => $customer->id, 'min_residual_days' => 60, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date']);
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    logisticsQuant(logisticsBin($this->warehouse), $item, '5', logisticsLot($item, ['expiration_date' => now()->addDays(20)]));

    $response = $this->postJson('/api/v1/warehouse/picking/allocate-fefo', [
        'warehouse_id' => $this->warehouse->id,
        'customer_id' => $customer->id,
        'items' => [['stock_item_id' => $item->id, 'quantity' => 5]],
    ])->assertOk();

    expect($response->json('warnings.0.code'))->toBe('stock_fails_shelf_life')
        ->and($response->json('items.0.lines'))->toBe([])
        ->and($response->json('items.0.shortfall.blocked_by_shelf_life'))->toBeTrue();
});

test('allocate-fefo for a sales order uses the customer of the order', function (): void {
    $customer = Contact::factory()->create(['company_name' => 'Retail Chain', 'type' => 'client']);
    $product = tfrProduct((string) $this->tenant->id, 'FEFO-1');
    $product->update(['track_inventory' => true]);
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo', 'product_id' => $product->id]);
    CustomerShelfLifeRule::create(['customer_id' => $customer->id, 'min_residual_days' => 30, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date']);
    $tired = logisticsLot($item, ['expiration_date' => now()->addDays(10)]);
    $fresh = logisticsLot($item, ['expiration_date' => now()->addDays(90)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $tired);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $fresh);
    $order = SalesOrder::create(['contact_id' => $customer->id, 'order_number' => 'SO-FEFO', 'date' => now()->toDateString(), 'currency' => 'EUR', 'status' => 'confirmed']);
    $order->items()->make(['product_id' => $product->id, 'description' => 'FEFO', 'quantity' => 4, 'unit_price' => 10, 'tax_rate' => 22, 'line_total' => 40])->forceFill(['tenant_id' => $order->tenant_id])->save();

    $response = $this->postJson('/api/v1/warehouse/picking/allocate-fefo', ['warehouse_id' => $this->warehouse->id, 'sales_order_id' => $order->id])->assertOk();

    expect($response->json('customer_id'))->toBe($customer->id)
        ->and($response->json('items.0.lines.0.lot_id'))->toBe($fresh->id)
        ->and($response->json('items.0.requirement.source'))->toBe('rule');
});

test('allocate-fefo needs a target and a warehouse of the tenant', function (): void {
    $this->postJson('/api/v1/warehouse/picking/allocate-fefo', ['warehouse_id' => $this->warehouse->id])->assertUnprocessable();
    $this->postJson('/api/v1/warehouse/picking/allocate-fefo', ['items' => [['stock_item_id' => logisticsItem()->id, 'quantity' => 1]]])->assertUnprocessable();
});

test('the manual quarantine moves the stock of the lot to the quarantine area', function (): void {
    $item = logisticsItem();
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(60)]);
    $bin = logisticsBin($this->warehouse);
    $quant = logisticsQuant($bin, $item, '8', $lot);

    $this->postJson("/api/v1/inventory/lots/{$lot->id}/quarantine", ['reason' => 'Suspect packaging', 'move_stock' => true])->assertOk();

    $lot->refresh();
    expect($lot->quarantined_at)->not->toBeNull()
        ->and($lot->quarantine_reason)->toBe('Suspect packaging')
        ->and((string) $quant->fresh()->quantity_on_hand)->toBe('0.0000')
        ->and($lot->quarantine_location_id)->not->toBeNull();
});

test('lots store the best-before and removal alert dates, the alert date defaulting from the item lead days', function (): void {
    $item = logisticsItem(['alert_lead_days' => 14, 'expiry_basis' => 'best_before_date']);

    $response = $this->postJson('/api/v1/inventory/lots', [
        'stock_item_id' => $item->id,
        'lot_number' => 'TMC-1',
        'best_before_date' => now()->addDays(100)->toDateString(),
        'expiration_date' => now()->addDays(130)->toDateString(),
    ])->assertCreated();

    expect($response->json('best_before_date'))->toBe(now()->addDays(100)->toDateString())
        ->and($response->json('removal_alert_date'))->toBe(now()->addDays(86)->toDateString());
});
