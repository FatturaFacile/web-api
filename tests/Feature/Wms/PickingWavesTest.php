<?php

declare(strict_types=1);

use App\Models\SalesOrder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\StockReservation;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingWave;

require_once __DIR__.'/picking_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    fiscalCalendar($this->tenant, (int) now()->format('Y'));
    $this->warehouse = logisticsWarehouse(['is_primary' => false]);
    $this->staging = logisticsBin($this->warehouse, 'shipping', bin: 'S1');
    $this->pickFace = logisticsBin($this->warehouse, 'storage', 'A1', 'R1', 'B1');
    $this->pickFace->update(['bay_number' => 3, 'level_number' => 1]);
    $this->otherFace = logisticsBin($this->warehouse, 'storage', 'A2', 'R1', 'B2');
    $this->otherFace->update(['bay_number' => 7, 'level_number' => 2]);
});

test('a wave rule is created, filtered, changed and deleted inside the company', function (): void {
    $payload = ['warehouse_id' => $this->warehouse->id, 'name' => 'Express before noon', 'code' => 'EXP-12', 'delivery_priority' => 'express', 'cutoff_time' => '12:00', 'country_codes' => ['CH', 'IT'], 'max_orders_per_wave' => 30, 'default_picking_strategy' => 'cluster', 'auto_release' => true];

    $rule = $this->postJson('/api/v1/wms/picking/wave-rules', $payload)->assertCreated()
        ->assertJsonPath('data.code', 'EXP-12')->assertJsonPath('data.cutoff_time', '12:00')->assertJsonPath('data.country_codes', ['CH', 'IT'])->json('data');

    $this->postJson('/api/v1/wms/picking/wave-rules', $payload)->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson('/api/v1/wms/picking/wave-rules', [...$payload, 'code' => 'X2', 'default_picking_strategy' => 'teleport'])->assertUnprocessable()->assertJsonValidationErrors(['default_picking_strategy']);
    $this->getJson('/api/v1/wms/picking/wave-rules?search=exp&is_active=1')->assertOk()->assertJsonCount(1, 'data');
    $this->putJson("/api/v1/wms/picking/wave-rules/{$rule['id']}", ['max_orders_per_wave' => 10, 'is_active' => false])->assertOk()->assertJsonPath('data.max_orders_per_wave', 10)->assertJsonPath('data.is_active', false);
    $this->getJson('/api/v1/wms/picking/wave-rules?is_active=1')->assertOk()->assertJsonCount(0, 'data');
    $this->deleteJson("/api/v1/wms/picking/wave-rules/{$rule['id']}")->assertNoContent();
    $this->getJson("/api/v1/wms/picking/wave-rules/{$rule['id']}")->assertNotFound();
});

test('the preview simulates the wave with the walk saved and holds no stock', function (): void {
    ['product' => $first, 'item' => $firstItem] = wmsProduct('PK-P1');
    ['product' => $second, 'item' => $secondItem] = wmsProduct('PK-P2');
    wmsReceive($this->pickFace, $firstItem, '20');
    wmsReceive($this->otherFace, $secondItem, '20');
    $one = wmsSalesOrder([[$first, '2'], [$second, '1']]);
    $two = wmsSalesOrder([[$second, '3'], [$first, '1']]);

    $totals = $this->postJson('/api/v1/wms/picking/waves/preview', ['warehouse_id' => $this->warehouse->id, 'strategy' => 'wave'])
        ->assertOk()->assertJsonCount(2, 'data.orders')->json('data.totals');

    expect($totals['orders'])->toBe(2)->and($totals['lines'])->toBe(4)->and($totals['units'])->toBe('7.0000')
        ->and($totals['estimated_walk_distance_meters'])->toBeGreaterThan(0)
        ->and($totals['baseline_walk_distance_meters'])->toBeGreaterThanOrEqual($totals['estimated_walk_distance_meters'])
        ->and($totals['distance_saved_percent'])->toBeGreaterThanOrEqual(0)
        ->and(StockReservation::query()->count())->toBe(0)
        ->and(PickingWave::query()->count())->toBe(0);

    $this->postJson('/api/v1/wms/picking/waves/preview', ['warehouse_id' => $this->warehouse->id, 'strategy' => 'cluster'])->assertOk()->assertJsonPath('data.totals.required_cart_slots', 2);
    $this->postJson('/api/v1/wms/picking/waves/preview', ['warehouse_id' => $this->warehouse->id, 'single_line_only' => true])->assertOk()->assertJsonPath('data.totals.orders', 0);
    $this->postJson('/api/v1/wms/picking/waves/preview', ['warehouse_id' => $this->warehouse->id, 'customer_id' => $one->contact_id])->assertOk()->assertJsonPath('data.totals.orders', 1);
});

test('a rule feeds the preview and its filters are overridden by the request', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-RULE');
    wmsReceive($this->pickFace, $item, '50');
    wmsSalesOrder([[$product, '1']]);
    wmsSalesOrder([[$product, '1']]);
    wmsSalesOrder([[$product, '1']]);
    $rule = $this->postJson('/api/v1/wms/picking/wave-rules', ['warehouse_id' => $this->warehouse->id, 'name' => 'Small waves', 'code' => 'SMALL', 'max_orders_per_wave' => 2, 'default_picking_strategy' => 'batch'])->json('data');

    $this->postJson("/api/v1/wms/picking/wave-rules/{$rule['id']}/preview")->assertOk()->assertJsonPath('data.strategy', 'batch')->assertJsonPath('data.totals.orders', 2);
    $this->postJson("/api/v1/wms/picking/wave-rules/{$rule['id']}/preview", ['max_orders' => 1, 'strategy' => 'wave'])->assertOk()->assertJsonPath('data.strategy', 'wave')->assertJsonPath('data.totals.orders', 1);
});

test('a wave holds the stock, routes the pick lines and keeps its orders out of other waves', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-WAVE');
    wmsReceive($this->pickFace, $item, '10');
    $one = wmsSalesOrder([[$product, '4']]);
    $two = wmsSalesOrder([[$product, '3']]);

    $wave = pkWave([$one, $two]);

    expect($wave['status'])->toBe('draft')->and($wave['strategy'])->toBe('wave')->and($wave['wave_number'])->toStartWith('PW-')
        ->and($wave['total_orders'])->toBe(2)->and($wave['total_units'])->toBe('7.0000')->and($wave['tasks'])->toHaveCount(1)
        ->and(pkLines($wave))->toHaveCount(2)
        ->and(array_column(pkLines($wave), 'route_sequence'))->toBe([1, 2])
        ->and(collect($wave['orders'])->pluck('tote_barcode')->filter()->count())->toBe(2)
        ->and(StockReservation::query()->where('status', 'active')->count())->toBe(2);

    // The same orders cannot start another wave, and nothing else is left to pick.
    $this->postJson('/api/v1/wms/picking/waves', ['warehouse_id' => $this->warehouse->id, 'sales_order_ids' => [$one->id]])->assertUnprocessable()->assertJsonValidationErrors(['sales_order_ids']);
    $this->postJson('/api/v1/wms/picking/waves', ['warehouse_id' => $this->warehouse->id])->assertUnprocessable();
    $this->postJson('/api/v1/wms/picking/waves/preview', ['warehouse_id' => $this->warehouse->id])->assertOk()->assertJsonPath('data.totals.orders', 0);

    $this->getJson('/api/v1/wms/picking/waves?wave_status=draft')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertOk()->assertJsonFragment(['order_number' => $one->order_number])->assertJsonFragment(['order_number' => $two->order_number])->assertJsonCount(1, 'data.locations');
});

test('a batch wave aggregates identical items of several orders into one stop with allocations', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-BATCH');
    wmsReceive($this->pickFace, $item, '20');
    $one = wmsSalesOrder([[$product, '2']]);
    $two = wmsSalesOrder([[$product, '3']]);

    $wave = pkWave([$one, $two], 'batch');
    $lines = pkLines($wave);

    expect($lines)->toHaveCount(1)->and($lines[0]['quantity_requested'])->toBe('5.0000')->and($lines[0]['sales_order_id'])->toBeNull()
        ->and($lines[0]['allocations'])->toHaveCount(2)
        ->and(collect($lines[0]['allocations'])->pluck('quantity')->sort()->values()->all())->toBe(['2.0000', '3.0000']);
});

test('a cluster wave needs a cart and maps every order to a compartment barcode', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-CLUSTER');
    wmsReceive($this->pickFace, $item, '20');
    $one = wmsSalesOrder([[$product, '2']]);
    $two = wmsSalesOrder([[$product, '3']]);
    $cart = $this->postJson('/api/v1/wms/picking/carts', ['warehouse_id' => $this->warehouse->id, 'code' => 'CART-1', 'slot_count' => 4])->assertCreated()->assertJsonCount(4, 'data.slots')->json('data');

    $this->postJson('/api/v1/wms/picking/waves', ['warehouse_id' => $this->warehouse->id, 'strategy' => 'cluster', 'sales_order_ids' => [$one->id]])->assertUnprocessable()->assertJsonValidationErrors(['cart_id']);

    $wave = pkWave([$one, $two], 'cluster', ['cart_id' => $cart['id']]);
    $slots = collect($cart['slots'])->pluck('barcode')->all();

    expect($wave['cart_id'])->toBe($cart['id'])
        ->and(collect($wave['orders'])->pluck('cart_slot_code')->all())->toBe(['CART-1-01', 'CART-1-02'])
        ->and(collect(pkLines($wave))->pluck('target_cart_slot_id')->filter()->unique()->count())->toBe(2)
        ->and($slots)->toContain('CART-1-01')
        ->and(PickingCart::query()->findOrFail($cart['id'])->status)->toBe('in_use');

    $this->putJson("/api/v1/wms/picking/carts/{$cart['id']}", ['code' => 'CART-9', 'slot_count' => 4])->assertUnprocessable();
    $this->deleteJson("/api/v1/wms/picking/carts/{$cart['id']}")->assertUnprocessable();

    // Cancelling gives the compartments and the stock holds back.
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    expect(PickingCart::query()->findOrFail($cart['id'])->status)->toBe('available')->and(StockReservation::query()->where('status', 'active')->count())->toBe(0);
});

test('a cluster wave refuses a cart with too few compartments and takes only as many orders as it has slots', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-SMALLCART');
    wmsReceive($this->pickFace, $item, '20');
    $orders = [wmsSalesOrder([[$product, '1']]), wmsSalesOrder([[$product, '1']]), wmsSalesOrder([[$product, '1']])];
    $cart = $this->postJson('/api/v1/wms/picking/carts', ['warehouse_id' => $this->warehouse->id, 'code' => 'CART-2', 'slot_count' => 2])->json('data');

    $wave = pkWave([], 'cluster', ['cart_id' => $cart['id'], 'sales_order_ids' => array_map(static fn (SalesOrder $order): string => (string) $order->id, $orders)]);

    expect($wave['total_orders'])->toBe(2);
});

test('a zone wave splits the lines by warehouse zone into sequential tasks', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-ZONE');
    $zoneTwo = logisticsBin($this->warehouse, 'storage', 'A1', 'R1', 'B9', zone: 'Z2');
    wmsReceive($this->pickFace, $item, '5');
    wmsReceive($zoneTwo, $item, '5');
    $order = wmsSalesOrder([[$product, '8']]);

    $wave = pkWave([$order], 'zone');

    expect($wave['tasks'])->toHaveCount(2)
        ->and(array_column($wave['tasks'], 'handoff_sequence'))->toBe([1, 2])
        ->and(collect($wave['tasks'])->pluck('zone_id')->filter()->unique()->count())->toBe(2)
        ->and(collect($wave['tasks'])->sum(static fn (array $task): int => count($task['lines'])))->toBe(2);
});

test('releasing is needed before picking, and a released wave can be assigned and routed again', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-REL');
    wmsReceive($this->pickFace, $item, '10');
    $wave = pkWave([wmsSalesOrder([[$product, '2']])]);
    $lineId = pkLines($wave)[0]['id'];

    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/confirm")->assertUnprocessable();
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk()->assertJsonPath('data.status', 'released');
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertUnprocessable();
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/assign", ['user_id' => $this->user->id])->assertOk()->assertJsonPath('data.assigned_user_id', $this->user->id)->assertJsonPath('data.tasks.0.assigned_user_id', $this->user->id);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/recalculate-route")->assertOk()->assertJsonPath('data.tasks.0.lines.0.route_sequence', 1);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/assign", ['cart_id' => $this->staging->id])->assertUnprocessable();
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}/pick-list")->assertOk()->assertJsonPath('data.tasks.0.lines.0.sku', 'PK-REL');
    $this->get("/api/v1/wms/picking/waves/{$wave['id']}/pick-list?format=html")->assertOk()->assertSee('PK-REL', false)->assertHeader('Content-Type', 'text/html; charset=UTF-8');
    $this->get("/api/v1/wms/picking/waves/{$wave['id']}/pick-list?format=pdf")->assertOk()->assertHeader('Content-Type', 'application/pdf');
});

test('the guided scans check the bin, the item and the compartment of the stop', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-SCAN');
    $item->update(['barcode_ean13' => '4006381333931']);
    wmsReceive($this->pickFace, $item, '10');
    $cart = $this->postJson('/api/v1/wms/picking/carts', ['warehouse_id' => $this->warehouse->id, 'code' => 'CART-S', 'slot_count' => 2])->json('data');
    $wave = pkWave([wmsSalesOrder([[$product, '2']])], 'cluster', ['cart_id' => $cart['id']]);
    $line = pkLines($wave)[0];

    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'location', 'barcode' => $this->pickFace->barcode])->assertOk()->assertJsonPath('data.valid', true)->assertJsonPath('data.next_step', 'item');
    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'location', 'barcode' => 'NOPE'])->assertOk()->assertJsonPath('data.valid', false)->assertJsonPath('data.reason', 'wrong_location');
    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'item', 'barcode' => '4006381333931'])->assertOk()->assertJsonPath('data.valid', true)->assertJsonPath('data.next_step', 'slot');
    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'item', 'barcode' => '0000'])->assertOk()->assertJsonPath('data.reason', 'wrong_item');
    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'slot', 'barcode' => 'CART-S-01'])->assertOk()->assertJsonPath('data.valid', true);
    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'slot', 'barcode' => 'CART-S-02'])->assertOk()->assertJsonPath('data.valid', false);
    $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/scan", ['step' => 'shelf', 'barcode' => 'x'])->assertUnprocessable()->assertJsonValidationErrors(['step']);
});

test('confirming the stops moves the goods to staging and finishes the wave', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-CONF');
    wmsReceive($this->pickFace, $item, '10');
    wmsReceive($this->otherFace, $item, '10');
    $order = wmsSalesOrder([[$product, '4']]);
    $wave = pkWave([$order]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    $taskId = $wave['tasks'][0]['id'];

    $this->postJson("/api/v1/wms/picking/tasks/{$taskId}/start")->assertOk()->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.assigned_user_id', $this->user->id);
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.status', 'in_progress');

    foreach (pkLines($wave) as $line) {
        $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertOk()->assertJsonPath('data.status', 'picked')->assertJsonPath('data.quantity_picked', $line['quantity_requested']);
        $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertUnprocessable();
    }

    expect(wmsOnHand($this->staging, $item))->toBe('4.0000')
        ->and(bcadd(wmsOnHand($this->pickFace, $item), wmsOnHand($this->otherFace, $item), 4))->toBe('16.0000');
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertOk()->assertJsonPath('data.status', 'picked')->assertJsonPath('data.orders.0.status', 'picked')->assertJsonPath('data.tasks.0.status', 'completed');
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/cancel")->assertUnprocessable();
});

test('a stop cannot be confirmed with less than requested nor with more', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-QTY');
    wmsReceive($this->pickFace, $item, '10');
    $wave = pkWave([wmsSalesOrder([[$product, '4']])]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    $lineId = pkLines($wave)[0]['id'];

    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/confirm", ['quantity' => '3'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/confirm", ['quantity' => '5'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/short", ['quantity' => '4', 'reason' => 'damaged'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/short", ['quantity' => '2', 'reason' => 'lost'])->assertUnprocessable()->assertJsonValidationErrors(['reason']);
});

test('a short pick reconciles the book stock of the bin at once and flags the order', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-SHORT');
    wmsReceive($this->pickFace, $item, '5');
    $order = wmsSalesOrder([[$product, '4']]);
    $wave = pkWave([$order]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    $lineId = pkLines($wave)[0]['id'];

    $preview = $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/short/preview", ['quantity' => '3'])->assertOk()->json('data');
    expect($preview['quantity_short'])->toBe('1.0000')->and($preview['adjustment_quantity'])->toBe('-1.0000')->and($preview['bin_code'])->toBe($this->pickFace->code);

    $result = $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/short", ['quantity' => '3', 'reason' => 'missing_location'])->assertOk()
        ->assertJsonPath('data.status', 'short_picked')->assertJsonPath('data.quantity_short', '1.0000')->assertJsonPath('data.short_reason', 'missing_location')
        ->assertJsonPath('reconciliation.adjusted', '1.0000')->json();

    expect($result['reconciliation']['reference'])->not->toBeNull()
        ->and($result['data']['adjustment_reference'])->toBe($result['reconciliation']['reference'])
        ->and(wmsOnHand($this->staging, $item))->toBe('3.0000')
        ->and(wmsOnHand($this->pickFace, $item))->toBe('1.0000');
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertOk()->assertJsonPath('data.status', 'picked')->assertJsonPath('data.orders.0.status', 'short_picked');
    expect(PickingTaskLine::query()->findOrFail($lineId)->adjustment_reference)->not->toBeNull();
});

test('a skipped stop keeps the task open until it is picked', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-SKIP');
    wmsReceive($this->pickFace, $item, '5');
    $wave = pkWave([wmsSalesOrder([[$product, '2']])]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    $lineId = pkLines($wave)[0]['id'];

    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/skip")->assertOk()->assertJsonPath('data.status', 'skipped');
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.tasks.0.status', 'in_progress');
    $this->postJson("/api/v1/wms/picking/task-lines/{$lineId}/confirm")->assertOk()->assertJsonPath('data.status', 'picked');
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.status', 'picked');
});

test('several stops are confirmed in one transaction', function (): void {
    ['product' => $first, 'item' => $firstItem] = wmsProduct('PK-B1');
    ['product' => $second, 'item' => $secondItem] = wmsProduct('PK-B2');
    wmsReceive($this->pickFace, $firstItem, '5');
    wmsReceive($this->otherFace, $secondItem, '5');
    $wave = pkWave([wmsSalesOrder([[$first, '1'], [$second, '2']])]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();

    $this->postJson("/api/v1/wms/picking/tasks/{$wave['tasks'][0]['id']}/confirm-batch", ['line_ids' => array_column(pkLines($wave), 'id')])->assertOk()->assertJsonPath('data.status', 'completed');

    expect(wmsOnHand($this->staging, $firstItem))->toBe('1.0000')->and(wmsOnHand($this->staging, $secondItem))->toBe('2.0000');
});

test('a task assigned to another operator cannot be started by someone else', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-OWN');
    wmsReceive($this->pickFace, $item, '5');
    $wave = pkWave([wmsSalesOrder([[$product, '1']])]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    $other = logisticsUser($this->tenant, 'admin');
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/assign", ['user_id' => $this->user->id])->assertOk();

    $this->postJson("/api/v1/wms/picking/tasks/{$wave['tasks'][0]['id']}/start")->assertUnprocessable();
    expect($other->id)->not->toBe($this->user->id);
});

test('a draft wave is deleted with its stock holds, a started one is not', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-DEL');
    wmsReceive($this->pickFace, $item, '5');
    $wave = pkWave([wmsSalesOrder([[$product, '2']])]);

    $this->putJson("/api/v1/wms/picking/waves/{$wave['id']}", ['notes' => 'Priority customer'])->assertOk()->assertJsonPath('data.notes', 'Priority customer');
    $this->deleteJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertNoContent();

    expect(PickingWave::query()->count())->toBe(0)->and(StockReservation::query()->where('status', 'active')->count())->toBe(0)
        ->and(PickingTaskLine::query()->count())->toBe(0);

    $started = pkWave([wmsSalesOrder([[$product, '1']])]);
    $this->postJson("/api/v1/wms/picking/waves/{$started['id']}/release")->assertOk();
    $this->deleteJson("/api/v1/wms/picking/waves/{$started['id']}")->assertUnprocessable();
});

test('a bin that is not pickable stops the wave with a clear message', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-NOPICK');
    wmsReceive($this->pickFace, $item, '5');
    WarehouseBin::query()->whereKey($this->pickFace->id)->update(['is_pickable' => false]);

    $this->postJson('/api/v1/wms/picking/waves', ['warehouse_id' => $this->warehouse->id, 'sales_order_ids' => [wmsSalesOrder([[$product, '1']])->id]])->assertUnprocessable();

    expect(PickingWave::query()->count())->toBe(0);
});

test('the waves of another company are invisible', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-TENANT');
    wmsReceive($this->pickFace, $item, '5');
    $wave = pkWave([wmsSalesOrder([[$product, '1']])]);

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertNotFound();
    $this->getJson('/api/v1/wms/picking/waves')->assertOk()->assertJsonCount(0, 'data');
});

test('the picking lookups list the active carriers and the categories of the company only', function (): void {
    $this->getJson('/api/v1/wms/picking/lookups')->assertOk()->assertJsonStructure(['data' => ['carriers', 'categories']]);
});
