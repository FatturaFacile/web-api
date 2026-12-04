<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/picking_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    fiscalCalendar($this->tenant, (int) now()->format('Y'));
    $this->warehouse = logisticsWarehouse(['is_primary' => false]);
    $this->staging = logisticsBin($this->warehouse, 'shipping', bin: 'S1');
    $this->pickFace = logisticsBin($this->warehouse, 'storage', 'A1', 'R1', 'B1');
    $this->quarantineBin = logisticsBin($this->warehouse, 'quarantine', 'A2', 'R1', 'Q1');
});

function liveDashboard(string $query = ''): TestResponse
{
    return test()->getJson('/api/v1/wms/dashboard'.$query)->assertOk();
}

test('the dashboard lists the items at or under their reorder point and tells the critical ones', function (): void {
    $low = logisticsItem(['sku' => 'LOW-1']);
    $critical = logisticsItem(['sku' => 'CRIT-1']);
    $fine = logisticsItem(['sku' => 'FINE-1']);
    foreach ([[$low, '8', '10', '5'], [$critical, '2', '10', '5'], [$fine, '50', '10', '5']] as [$item, $onHand, $reorder, $min]) {
        logisticsQuant($this->pickFace, $item, $onHand);
        DB::table('stock_reorder_rules')->insert([
            'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'warehouse_id' => $this->warehouse->id, 'stock_item_id' => $item->id,
            'min_stock_level' => $min, 'max_stock_level' => '100', 'reorder_point' => $reorder, 'economic_order_quantity' => '20', 'created_at' => now(), 'updated_at' => now(),
        ]);
    }

    $alerts = liveDashboard()->assertJsonPath('data.stock_alerts.totals.low_stock', 2)->assertJsonPath('data.stock_alerts.totals.critical', 1)->json('data.stock_alerts');

    expect(array_column($alerts['low_stock'], 'sku'))->toBe(['CRIT-1', 'LOW-1'])
        ->and($alerts['low_stock'][0]['level'])->toBe('critical')
        ->and($alerts['low_stock'][1]['level'])->toBe('low')
        ->and($alerts['low_stock'][1]['available'])->toBe('8.0000');
    liveDashboard('?warehouse_id='.logisticsWarehouse(['is_primary' => false])->id)->assertJsonPath('data.stock_alerts.totals.low_stock', 0);
});

test('stock in quarantine does not count as available', function (): void {
    $item = logisticsItem(['sku' => 'QUAR-1']);
    logisticsQuant($this->pickFace, $item, '4');
    logisticsQuant($this->quarantineBin, $item, '100');
    DB::table('stock_reorder_rules')->insert([
        'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'warehouse_id' => $this->warehouse->id, 'stock_item_id' => $item->id,
        'min_stock_level' => '1', 'max_stock_level' => '100', 'reorder_point' => '10', 'economic_order_quantity' => '20', 'created_at' => now(), 'updated_at' => now(),
    ]);

    liveDashboard()->assertJsonPath('data.stock_alerts.low_stock.0.available', '4.0000')
        ->assertJsonPath('data.stock_alerts.quarantined.0.sku', 'QUAR-1')->assertJsonPath('data.stock_alerts.quarantined.0.quantity', '100.0000')->assertJsonPath('data.stock_alerts.quarantined.0.bins.0', 'Q1');
});

test('lots about to expire and expired lots with stock are listed, the others are not', function (): void {
    $item = logisticsItem(['sku' => 'EXP-1']);
    $soon = logisticsLot($item, ['lot_number' => 'SOON', 'expiration_date' => now()->addDays(5)->toDateString()]);
    $expired = logisticsLot($item, ['lot_number' => 'OLD', 'expiration_date' => now()->subDays(2)->toDateString()]);
    $far = logisticsLot($item, ['lot_number' => 'FAR', 'expiration_date' => now()->addDays(200)->toDateString()]);
    $empty = logisticsLot($item, ['lot_number' => 'EMPTY', 'expiration_date' => now()->addDays(3)->toDateString()]);
    foreach ([$soon, $expired, $far] as $lot) {
        logisticsQuant($this->pickFace, $item, '6', $lot);
    }
    logisticsQuant($this->pickFace, $item, '0', $empty);

    $alerts = liveDashboard()->assertJsonPath('data.stock_alerts.totals.expiring_lots', 1)->assertJsonPath('data.stock_alerts.totals.expired_lots', 1)->json('data.stock_alerts.expiring_lots');

    expect(array_column($alerts, 'lot_number'))->toBe(['OLD', 'SOON'])
        ->and($alerts[0]['days_left'])->toBeLessThan(0)
        ->and($alerts[1]['days_left'])->toBe(5)
        ->and($alerts[1]['quantity'])->toBe('6.0000');
});

test('the inbound queue shows expected ASNs, open receipts and transfers on the road', function (): void {
    $supplier = (string) Str::uuid();
    foreach ([['ASN-LATE', 'SUBMITTED', now()->subDay()->toDateString()], ['ASN-SOON', 'RECEIVING', now()->addDays(2)->toDateString()], ['ASN-DRAFT', 'DRAFT', now()->toDateString()], ['ASN-FAR', 'SUBMITTED', now()->addDays(90)->toDateString()]] as [$number, $status, $date]) {
        DB::table('sp_asns')->insert([
            'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'supplier_id' => $supplier, 'purchase_order_id' => (string) Str::uuid(), 'asn_number' => $number,
            'supplier_ddt_number' => 'DDT-'.$number, 'ship_date' => now()->toDateString(), 'expected_arrival_date' => $date, 'status' => $status, 'created_at' => now(), 'updated_at' => now(),
        ]);
    }
    $destination = logisticsWarehouse(['is_primary' => false, 'name' => 'Destination']);
    DB::table('transfer_orders')->insert([
        'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'transfer_number' => 'TR-1', 'source_warehouse_id' => $this->warehouse->id,
        'destination_warehouse_id' => $destination->id, 'status' => 'in_transit', 'shipped_at' => now(), 'created_at' => now(), 'updated_at' => now(),
    ]);

    $inbound = liveDashboard()->assertJsonPath('data.inbound_queue.totals.asns', 2)->assertJsonPath('data.inbound_queue.totals.asns_overdue', 1)->assertJsonPath('data.inbound_queue.totals.in_transit', 1)->json('data.inbound_queue');

    expect(array_column($inbound['asns'], 'asn_number'))->toBe(['ASN-LATE', 'ASN-SOON'])
        ->and($inbound['asns'][0]['is_overdue'])->toBeTrue()
        ->and($inbound['asns'][1]['status'])->toBe('receiving')
        ->and($inbound['in_transit'][0]['destination_warehouse'])->toBe('Destination');
    // Only the transfers towards the warehouse count when one is chosen.
    liveDashboard('?warehouse_id='.$this->warehouse->id)->assertJsonPath('data.inbound_queue.totals.in_transit', 0);
    liveDashboard('?warehouse_id='.$destination->id)->assertJsonPath('data.inbound_queue.totals.in_transit', 1);
});

test('the outbound queue counts the orders waiting to be waved, picked and packed', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('LIVE-OUT');
    wmsReceive($this->pickFace, $item, '20');
    wmsSalesOrder([[$product, '1']]);
    $waved = wmsSalesOrder([[$product, '2']]);

    liveDashboard()->assertJsonPath('data.outbound_queue.totals.awaiting_wave', 2)->assertJsonPath('data.outbound_queue.totals.awaiting_pick', 0);

    $wave = pkWave([$waved]);
    $this->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();
    liveDashboard()->assertJsonPath('data.outbound_queue.totals.awaiting_wave', 1)->assertJsonPath('data.outbound_queue.totals.awaiting_pick', 1)
        ->assertJsonPath('data.outbound_queue.orders.0.order_number', $waved->order_number)->assertJsonPath('data.outbound_queue.orders.0.stage', 'pick');

    foreach (pkLines($wave) as $line) {
        $this->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertOk();
    }

    liveDashboard()->assertJsonPath('data.outbound_queue.totals.awaiting_pick', 0)->assertJsonPath('data.outbound_queue.totals.awaiting_pack', 1)->assertJsonPath('data.outbound_queue.orders.0.stage', 'pack');
});

test('the dock bays are free, occupied by a checked-in carrier or blocked', function (): void {
    $free = $this->postJson('/api/v1/wms/dock-doors', ['warehouse_id' => $this->warehouse->id, 'code' => 'D-FREE', 'direction' => 'inbound'])->assertCreated()->json('data');
    $busy = $this->postJson('/api/v1/wms/dock-doors', ['warehouse_id' => $this->warehouse->id, 'code' => 'D-BUSY', 'direction' => 'both'])->assertCreated()->json('data');
    $this->postJson('/api/v1/wms/dock-doors', ['warehouse_id' => $this->warehouse->id, 'code' => 'D-OFF', 'direction' => 'outbound', 'is_active' => false])->assertCreated();

    $appointment = $this->postJson('/api/v1/wms/dock-appointments', ['dock_door_id' => $busy['id'], 'carrier_name' => 'Trans Alpi', 'direction' => 'inbound', 'starts_at' => now()->subMinutes(10)->toIso8601String(), 'ends_at' => now()->addHour()->toIso8601String()])->assertCreated()->json('data');
    $this->postJson('/api/v1/wms/dock-appointments', ['dock_door_id' => $free['id'], 'carrier_name' => 'Next Carrier', 'direction' => 'inbound', 'starts_at' => now()->addHours(2)->toIso8601String(), 'ends_at' => now()->addHours(3)->toIso8601String()])->assertCreated();

    $doors = collect(liveDashboard()->assertJsonPath('data.dock_bays.totals.free', 2)->assertJsonPath('data.dock_bays.totals.blocked', 1)->assertJsonPath('data.dock_bays.totals.total', 3)->json('data.dock_bays.doors'))->keyBy('code');
    expect($doors['D-FREE']['status'])->toBe('free')->and($doors['D-FREE']['next']['carrier_name'])->toBe('Next Carrier')
        ->and($doors['D-OFF']['status'])->toBe('blocked');

    $this->postJson("/api/v1/wms/dock-appointments/{$appointment['id']}/check-in")->assertOk();
    $doors = collect(liveDashboard()->assertJsonPath('data.dock_bays.totals.occupied', 1)->assertJsonPath('data.dock_bays.totals.free', 1)->json('data.dock_bays.doors'))->keyBy('code');
    expect($doors['D-BUSY']['status'])->toBe('occupied')->and($doors['D-BUSY']['current']['carrier_name'])->toBe('Trans Alpi');
});

test('the live boards of another company stay empty', function (): void {
    $item = logisticsItem(['sku' => 'MINE-1']);
    logisticsQuant($this->quarantineBin, $item, '3');
    $this->postJson('/api/v1/wms/dock-doors', ['warehouse_id' => $this->warehouse->id, 'code' => 'D-1'])->assertCreated();

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);

    liveDashboard()->assertJsonPath('data.stock_alerts.totals.quarantined', 0)->assertJsonPath('data.dock_bays.totals.total', 0)
        ->assertJsonPath('data.inbound_queue.totals.asns', 0)->assertJsonPath('data.outbound_queue.totals.awaiting_wave', 0);
});
