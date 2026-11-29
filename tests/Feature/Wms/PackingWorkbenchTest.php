<?php

declare(strict_types=1);

use App\Models\DeliveryNote;
use App\Models\SalesOrder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Picking\Support\Gs1;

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
    $this->station = $this->postJson('/api/v1/wms/packing/stations', ['warehouse_id' => $this->warehouse->id, 'code' => 'PACK-1', 'name' => 'Workbench 1', 'scale_mode' => 'manual'])->assertCreated()->json('data');
});

/**
 * Releases a wave and picks every stop in full.
 *
 * @param  array<string, mixed>  $wave
 */
function pkPickAll(array $wave): void
{
    test()->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();

    foreach (pkLines($wave) as $line) {
        test()->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertOk();
    }
}

test('a packing station is created, listed, changed and deleted', function (): void {
    $this->postJson('/api/v1/wms/packing/stations', ['warehouse_id' => $this->warehouse->id, 'code' => 'PACK-1', 'name' => 'Duplicate'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson('/api/v1/wms/packing/stations', ['warehouse_id' => $this->warehouse->id, 'code' => 'PACK-2', 'name' => 'Bad scale', 'scale_mode' => 'network_tcp', 'scale_endpoint' => 'not a host'])->assertUnprocessable()->assertJsonValidationErrors(['scale_endpoint']);
    $this->getJson('/api/v1/wms/packing/stations?search=work')->assertOk()->assertJsonCount(1, 'data');
    $this->putJson("/api/v1/wms/packing/stations/{$this->station['id']}", ['scale_mode' => 'serial_bridge', 'label_printer_name' => 'ZEBRA-1'])->assertOk()->assertJsonPath('data.scale_mode', 'serial_bridge')->assertJsonPath('data.label_printer_name', 'ZEBRA-1');
    $this->getJson("/api/v1/wms/packing/stations/{$this->station['id']}/scale")->assertOk()->assertJsonPath('data.available', false);
    $this->postJson("/api/v1/wms/packing/stations/{$this->station['id']}/scale-reading", ['weight_kg' => '2.345'])->assertOk()->assertJsonPath('data.available', true)->assertJsonPath('data.weight_kg', '2.345');
    $this->deleteJson("/api/v1/wms/packing/stations/{$this->station['id']}")->assertNoContent();
});

test('only a bridge station accepts pushed scale readings', function (): void {
    $this->postJson("/api/v1/wms/packing/stations/{$this->station['id']}/scale-reading", ['weight_kg' => '1'])->assertUnprocessable();
    $this->getJson("/api/v1/wms/packing/stations/{$this->station['id']}/scale")->assertOk()->assertJsonPath('data.mode', 'manual')->assertJsonPath('data.weight_kg', null);
});

test('an order that has not been picked cannot be packed, a wave number opens its first picked order', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-PACK0');
    wmsReceive($this->pickFace, $item, '10');
    $order = wmsSalesOrder([[$product, '2']]);
    $wave = pkWave([$order]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();

    $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $wave['orders'][0]['tote_barcode']])->assertUnprocessable();
    $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => 'UNKNOWN-CODE'])->assertUnprocessable();

    foreach (pkLines($wave) as $line) {
        $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertOk();
    }

    $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $wave['wave_number']])
        ->assertOk()->assertJsonPath('resolved_via', 'wave')->assertJsonPath('data.order.order_number', $order->order_number)->assertJsonPath('data.lines.0.remaining', '2.0000');
    expect(PickingWave::query()->findOrFail($wave['id'])->status)->toBe('packing');
});

test('an order is packed in two parcels with weights, labels, delivery note and packing list', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-PACK1');
    $item->update(['weight_kg' => '0.5']);
    wmsReceive($this->pickFace, $item, '10');
    $order = wmsSalesOrder([[$product, '5']]);
    $wave = pkWave([$order]);
    pkPickAll($wave);
    $tote = $wave['orders'][0]['tote_barcode'];

    $session = $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $tote])->assertOk()->assertJsonPath('resolved_via', 'tote')->json('data');
    $lineId = $session['lines'][0]['sales_order_line_id'];
    expect($session['lines'][0]['picked'])->toBe('5.0000')->and($session['lines'][0]['remaining'])->toBe('5.0000')->and($session['status'])->toBe('open');

    // The same tote resumes the open session instead of starting another.
    $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $tote])->assertOk()->assertJsonPath('data.id', $session['id']);

    $first = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels", ['packaging_type_code' => 'BOX-M'])->assertCreated()->assertJsonPath('data.parcel_number', 1)->json('data');
    $second = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels", ['packaging_type_code' => 'BOX-S'])->assertCreated()->assertJsonPath('data.parcel_number', 2)->json('data');

    // Over-packing a line is refused; the weight follows the content plus the tare of the box.
    $this->putJson("/api/v1/wms/packing/parcels/{$first['id']}", ['items' => [['sales_order_line_id' => $lineId, 'quantity' => '6']]])->assertUnprocessable();
    $this->putJson("/api/v1/wms/packing/parcels/{$first['id']}", ['items' => [['sales_order_line_id' => $lineId, 'quantity' => '3']]])->assertOk()
        ->assertJsonPath('data.theoretical_weight_kg', '1.800')->assertJsonPath('data.items.0.quantity', '3.0000');
    $this->putJson("/api/v1/wms/packing/parcels/{$second['id']}", ['items' => [['sales_order_line_id' => $lineId, 'quantity' => '3']]])->assertUnprocessable();
    $this->putJson("/api/v1/wms/packing/parcels/{$second['id']}", ['items' => [['sales_order_line_id' => $lineId, 'quantity' => '2']]])->assertOk()->assertJsonPath('data.theoretical_weight_kg', '1.150');

    $this->postJson("/api/v1/wms/packing/parcels/{$first['id']}/weight", ['source' => 'manual'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/packing/parcels/{$first['id']}/weight", ['source' => 'manual', 'weight_kg' => '1.95'])->assertOk()->assertJsonPath('data.actual_weight_kg', '1.950')->assertJsonPath('data.weight_source', 'manual');
    $this->getJson("/api/v1/wms/packing/sessions/{$session['id']}")->assertOk()->assertJsonPath('data.status', 'weighing');

    $closed = $this->postJson("/api/v1/wms/packing/parcels/{$first['id']}/close", ['label_format' => 'ZPL'])->assertOk()->assertJsonPath('data.status', 'closed')->assertJsonPath('data.carrier_label_format', 'ZPL')->json('data');
    expect($closed['sscc_code'])->toHaveLength(18)->and(Gs1::isValidSscc($closed['sscc_code']))->toBeTrue();
    $this->putJson("/api/v1/wms/packing/parcels/{$first['id']}", ['packaging_type_code' => 'BOX-L'])->assertUnprocessable();
    $this->deleteJson("/api/v1/wms/packing/parcels/{$first['id']}")->assertUnprocessable();

    $result = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close", ['label_format' => 'ZPL'])->assertOk()->assertJsonPath('data.session.status', 'closed')->json('data');

    $note = DeliveryNote::query()->findOrFail($result['delivery_note']['id']);
    expect($result['delivery_note']['number'])->toBe($note->ddt_number)
        ->and($note->sales_order_id)->toBe($order->id)
        ->and((int) $note->packages_count)->toBe(2)
        ->and((float) $note->gross_weight_kg)->toBe(3.1)
        ->and($result['packing_list']['parcel_count'])->toBe(2)
        ->and($result['packing_list']['total_weight_kg'])->toBe('3.100')
        ->and($result['packing_list']['delivery_note_number'])->toBe($note->ddt_number)
        ->and(wmsOnHand($this->staging, $item))->toBe('0.0000')
        ->and(wmsOnHand($this->pickFace, $item))->toBe('5.0000')
        ->and((float) $order->items()->first()->quantity_delivered)->toBe(5.0)
        ->and($result['next_order'])->toBeNull()
        ->and(ShipmentParcel::query()->where('delivery_note_id', $note->id)->count())->toBe(2);

    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.status', 'completed')->assertJsonPath('data.orders.0.status', 'packed');
    $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $tote])->assertUnprocessable();
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertUnprocessable();

    $zpl = $this->get("/api/v1/wms/packing/parcels/{$first['id']}/label?format=zpl")->assertOk()->assertHeader('Content-Type', 'application/x-zpl; charset=UTF-8')->getContent();
    expect($zpl)->toStartWith('^XA')->toContain($closed['sscc_code'])->toContain('1 / 2')->toEndWith('^XZ');
    $this->get("/api/v1/wms/packing/parcels/{$second['id']}/label?format=pdf")->assertOk()->assertHeader('Content-Type', 'application/pdf');
    $this->getJson("/api/v1/wms/packing/sessions/{$session['id']}/packing-list")->assertOk()->assertJsonPath('data.parcels.0.items.0.sku', 'PK-PACK1');
    $this->get("/api/v1/wms/packing/sessions/{$session['id']}/packing-list?format=html")->assertOk()->assertSee($order->order_number, false);
});

test('closing the order is refused while items are unpacked or there is no parcel', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-PACK2');
    wmsReceive($this->pickFace, $item, '10');
    $wave = pkWave([wmsSalesOrder([[$product, '4']])]);
    pkPickAll($wave);
    $session = $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $wave['orders'][0]['tote_barcode']])->json('data');
    $lineId = $session['lines'][0]['sales_order_line_id'];

    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertUnprocessable();

    $parcel = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels")->assertCreated()->json('data');
    $this->postJson("/api/v1/wms/packing/parcels/{$parcel['id']}/close")->assertUnprocessable();
    $this->putJson("/api/v1/wms/packing/parcels/{$parcel['id']}", ['items' => [['sales_order_line_id' => $lineId, 'quantity' => '1']]])->assertOk();
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertUnprocessable();

    $this->putJson("/api/v1/wms/packing/parcels/{$parcel['id']}", ['items' => [['sales_order_line_id' => $lineId, 'quantity' => '4']]])->assertOk();
    $this->postJson("/api/v1/wms/packing/parcels/{$parcel['id']}/weight", ['source' => 'theoretical'])->assertOk();
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close", ['label_format' => 'PDF'])->assertOk()->assertJsonPath('data.session.parcels.0.carrier_label_format', 'PDF');
    expect(base64_decode((string) ShipmentParcel::query()->findOrFail($parcel['id'])->carrier_label_payload, true))->toStartWith('%PDF');
});

test('a cancelled session discards its parcels and frees the order for a new session', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-PACK3');
    wmsReceive($this->pickFace, $item, '10');
    $wave = pkWave([wmsSalesOrder([[$product, '2']])]);
    pkPickAll($wave);
    $tote = $wave['orders'][0]['tote_barcode'];
    $session = $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $tote])->json('data');
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels")->assertCreated();

    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->deleteJson("/api/v1/wms/packing/stations/{$this->station['id']}")->assertNoContent();

    expect(ShipmentParcel::query()->count())->toBe(0)->and(PackingSession::query()->where('status', 'open')->count())->toBe(0);
});

test('a short picked order is packed with what was found and the shortage stays on the order', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-PACK4');
    wmsReceive($this->pickFace, $item, '6');
    $order = wmsSalesOrder([[$product, '5']]);
    $wave = pkWave([$order]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    $this->postJson('/api/v1/wms/picking/task-lines/'.pkLines($wave)[0]['id'].'/short', ['quantity' => '3', 'reason' => 'damaged'])->assertOk();

    $session = $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $order->order_number])->assertOk()->assertJsonPath('resolved_via', 'order')->json('data');
    expect($session['wave_order']['status'])->toBe('short_picked')->and($session['lines'][0]['picked'])->toBe('3.0000')->and($session['lines'][0]['ordered'])->toBe('5.0000');

    $parcel = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels", ['packaging_type_code' => 'BOX-S'])->json('data');
    $this->putJson("/api/v1/wms/packing/parcels/{$parcel['id']}", ['items' => [['sales_order_line_id' => $session['lines'][0]['sales_order_line_id'], 'quantity' => '3']]])->assertOk();
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertOk();

    expect((float) $order->items()->first()->quantity_delivered)->toBe(3.0)
        ->and(SalesOrder::query()->findOrFail($order->id)->items()->first()->quantity)->toEqual(5);
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.status', 'completed');
});

test('a batch wave tells at the workbench which order a scanned product belongs to', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-VENT');
    $item->update(['barcode_ean13' => '4006381333931']);
    wmsReceive($this->pickFace, $item, '20');
    $one = wmsSalesOrder([[$product, '2']]);
    $two = wmsSalesOrder([[$product, '3']]);
    $wave = pkWave([$one, $two], 'batch');
    pkPickAll($wave);

    $targets = $this->postJson('/api/v1/wms/packing/ventilation', ['wave_id' => $wave['id'], 'barcode' => '4006381333931'])->assertOk()->assertJsonPath('data.sku', 'PK-VENT')->json('data.targets');

    expect($targets)->toHaveCount(2)
        ->and(collect($targets)->pluck('remaining')->sort()->values()->all())->toBe(['2.0000', '3.0000'])
        ->and(collect($targets)->pluck('tote_barcode')->filter()->count())->toBe(2);
    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.orders.0.status', 'staged');
    $this->postJson('/api/v1/wms/packing/ventilation', ['wave_id' => $wave['id'], 'barcode' => 'NO-SUCH-ITEM'])->assertUnprocessable();
});

test('a cluster wave is packed from its compartment barcode and frees the cart when done', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PK-CART');
    wmsReceive($this->pickFace, $item, '20');
    $cart = $this->postJson('/api/v1/wms/picking/carts', ['warehouse_id' => $this->warehouse->id, 'code' => 'CART-P', 'slot_count' => 2])->json('data');
    $one = wmsSalesOrder([[$product, '2']]);
    $two = wmsSalesOrder([[$product, '1']]);
    $wave = pkWave([$one, $two], 'cluster', ['cart_id' => $cart['id']]);
    pkPickAll($wave);

    foreach ($wave['orders'] as $index => $waveOrder) {
        $session = $this->postJson('/api/v1/wms/packing/scan', ['station_id' => $this->station['id'], 'barcode' => $waveOrder['cart_slot_code']])->assertOk()->assertJsonPath('resolved_via', 'slot')->json('data');
        $parcel = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels")->json('data');
        $this->putJson("/api/v1/wms/packing/parcels/{$parcel['id']}", ['items' => [['sales_order_line_id' => $session['lines'][0]['sales_order_line_id'], 'quantity' => $session['lines'][0]['remaining']]]])->assertOk();
        $closed = $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertOk()->json('data');

        expect($closed['next_order'] === null)->toBe($index === 1);
    }

    $this->getJson("/api/v1/wms/picking/waves/{$wave['id']}")->assertJsonPath('data.status', 'completed');
    expect(PickingCart::query()->findOrFail($cart['id'])->status)->toBe('available');
});
