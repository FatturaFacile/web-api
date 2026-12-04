<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Wms\Models\WmsCrossDockOrder;

require_once __DIR__.'/../Logistics/fixtures.php';
require_once __DIR__.'/../Inventory/Wms/wms_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse(['is_primary' => false]);
    $this->first = logisticsItem();
    $this->second = logisticsItem();
});

/**
 * A planned cross-dock order with two lines (10 and 4 units inbound).
 *
 * @return array<string, mixed>
 */
function crossDockOrder(): array
{
    return test()->postJson('/api/v1/wms/cross-dock-orders', [
        'warehouse_id' => test()->warehouse->id, 'inbound_reference' => 'PO-1', 'outbound_reference' => 'SO-1',
        'lines' => [['stock_item_id' => test()->first->id, 'inbound_quantity' => '10'], ['stock_item_id' => test()->second->id, 'inbound_quantity' => '4']],
    ])->assertCreated()->assertJsonPath('data.status', 'planned')->json('data');
}

test('a cross-dock order goes from receipt through allocation to shipment and cannot be cancelled afterwards', function (): void {
    $order = crossDockOrder();
    $id = $order['id'];
    $lines = collect($order['lines'])->pluck('id', 'stock_item_id');

    // Nothing is matched yet, so there is nothing to ship.
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/ship")->assertUnprocessable()->assertJsonValidationErrors(['status']);

    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/receive", ['lines' => [['line_id' => $lines[$this->first->id], 'quantity' => '9'], ['line_id' => $lines[$this->second->id], 'quantity' => '4']]])
        ->assertOk()->assertJsonPath('data.status', 'received')->assertJsonPath('data.lines.0.received_quantity', '9.0000');

    // More than what arrived cannot go out; what arrived can.
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/allocate", ['lines' => [['line_id' => $lines[$this->first->id], 'outbound_quantity' => '10']]])->assertUnprocessable()->assertJsonValidationErrors(['lines']);
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/allocate", ['lines' => [['line_id' => $lines[$this->first->id], 'outbound_quantity' => '9'], ['line_id' => $lines[$this->second->id], 'outbound_quantity' => '4']]])
        ->assertOk()->assertJsonPath('data.match_status', 'matched');

    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/ship")->assertOk()->assertJsonPath('data.status', 'shipped');
    expect(WmsCrossDockOrder::query()->findOrFail($id)->shipped_at)->not->toBeNull();

    // A shipped order is final.
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/cancel")->assertUnprocessable()->assertJsonValidationErrors(['status']);
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/ship")->assertUnprocessable();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/receive")->assertUnprocessable();
    $this->deleteJson("/api/v1/wms/cross-dock-orders/{$id}")->assertUnprocessable();
    expect(WmsCrossDockOrder::query()->findOrFail($id)->status)->toBe('shipped');
});

test('a received or a planned order can be cancelled and is then final', function (): void {
    $received = crossDockOrder();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$received['id']}/receive")->assertOk()->assertJsonPath('data.status', 'received');
    $this->postJson("/api/v1/wms/cross-dock-orders/{$received['id']}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson("/api/v1/wms/cross-dock-orders/{$received['id']}/ship")->assertUnprocessable();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$received['id']}/cancel")->assertUnprocessable();

    $planned = crossDockOrder();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$planned['id']}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->deleteJson("/api/v1/wms/cross-dock-orders/{$planned['id']}")->assertNoContent();
});

test('receiving without lines takes the whole inbound quantity and an allocation made before the receipt must be covered by it', function (): void {
    $order = crossDockOrder();
    $id = $order['id'];
    $lines = collect($order['lines'])->pluck('id', 'stock_item_id');

    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/allocate", ['lines' => [['line_id' => $lines[$this->first->id], 'outbound_quantity' => '10']]])->assertOk();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/receive", ['lines' => [['line_id' => $lines[$this->first->id], 'quantity' => '8'], ['line_id' => $lines[$this->second->id], 'quantity' => '4']]])->assertUnprocessable()->assertJsonValidationErrors(['lines']);
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/receive")->assertOk()->assertJsonPath('data.lines.0.received_quantity', '10.0000');
    $this->postJson("/api/v1/wms/cross-dock-orders/{$id}/ship")->assertOk();
});

test('the cross-dock orders of another company are invisible and cannot be moved on', function (): void {
    $order = crossDockOrder();

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);

    $this->getJson("/api/v1/wms/cross-dock-orders/{$order['id']}")->assertNotFound();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$order['id']}/receive")->assertNotFound();
    $this->postJson("/api/v1/wms/cross-dock-orders/{$order['id']}/cancel")->assertNotFound();
    $this->getJson('/api/v1/wms/cross-dock-orders')->assertOk()->assertJsonCount(0, 'data');
});
