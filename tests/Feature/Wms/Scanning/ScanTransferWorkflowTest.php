<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\TransferOrder;
use Modules\Inventory\Models\WarehouseBin;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

const XFER_VERIFY = '/api/v1/wms/scanning/workflows/transfer/verify';
const XFER_COMMIT = '/api/v1/wms/scanning/workflows/transfer/commit';

beforeEach(function (): void {
    scanningSetUp();
    $this->destination = logisticsWarehouse(['code' => 'LU', 'name' => 'Lugano']);
    $this->item = scanningItem('none');
    $this->sourceBin = logisticsBin($this->warehouse);
    $this->destinationBin = logisticsBin($this->destination, bin: 'D1');
});

/**
 * An order of the item from the source to the destination warehouse, created and (by default) approved through the API.
 *
 * @return array<string, mixed>
 */
function xferOrder(string $quantity, bool $approve = true): array
{
    $order = test()->postJson('/api/v1/inventory/transfer-orders', [
        'source_warehouse_id' => test()->warehouse->id,
        'destination_warehouse_id' => test()->destination->id,
        'lines' => [['stock_item_id' => test()->item->id, 'quantity' => $quantity]],
    ])->assertCreated()->json();

    if ($approve) {
        test()->postJson("/api/v1/inventory/transfer-orders/{$order['id']}/approve")->assertOk();
    }

    return $order;
}

/**
 * The order shipped through the scanning flow, so a receipt has something in transit.
 *
 * @return array<string, mixed>
 */
function xferShipped(string $quantity): array
{
    wmsReceive(test()->sourceBin, test()->item, $quantity);
    $order = xferOrder($quantity);

    test()->postJson(XFER_COMMIT, [
        'device_uid' => 'TERM-01',
        'client_event_uuid' => 'EV-SHIP-'.$order['id'],
        'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id'], 'lines' => [['stock_item_id' => test()->item->id, 'quantity' => $quantity]]],
    ])->assertOk()->assertJsonPath('data.result.feedback.code', 'transfer_shipped');

    return $order;
}

function xferTransitBin(string $orderId): WarehouseBin
{
    return WarehouseBin::query()->findOrFail(TransferOrder::query()->findOrFail($orderId)->transit_bin_id);
}

test('a move scans the source bin, the item and the destination bin, and posts once', function (): void {
    wmsReceive($this->sourceBin, $this->item, '5');
    $other = logisticsBin($this->warehouse, bin: 'B2');
    $context = ['leg' => 'move', 'source_bin_code' => $this->sourceBin->barcode];

    $this->postJson(XFER_VERIFY, ['scan' => $this->sourceBin->barcode, 'step' => 'source', 'context' => ['leg' => 'move']])
        ->assertOk()
        ->assertJsonPath('data.accepted', true)
        ->assertJsonPath('data.feedback.code', 'transfer_source_ok')
        ->assertJsonPath('data.feedback.next_expected_scan', 'item');
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 9, 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.accepted', false)
        ->assertJsonPath('data.feedback.error_code', 'not_enough_stock');
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 3, 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.accepted', true)
        ->assertJsonPath('data.feedback.code', 'transfer_item_ok')
        ->assertJsonPath('data.feedback.next_expected_scan', 'destination');
    $this->postJson(XFER_VERIFY, ['scan' => $this->sourceBin->barcode, 'step' => 'destination', 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'same_bin');

    $commit = ['scan' => $this->item->sku, 'step' => 'destination', 'quantity' => 3, 'device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-MOVE-1', 'context' => [...$context, 'destination_bin_code' => $other->barcode]];
    $this->postJson(XFER_COMMIT, $commit)
        ->assertOk()
        ->assertJsonPath('data.status', 'processed')
        ->assertJsonPath('data.result.feedback.code', 'transfer_moved');
    $this->postJson(XFER_COMMIT, $commit)->assertOk()->assertJsonPath('data.already_processed', true);

    expect(wmsOnHand($this->sourceBin, $this->item))->toBe('2.0000')
        ->and(wmsOnHand($other, $this->item))->toBe('3.0000');
});

test('a move needs a source bin that holds the item and refuses an unknown bin', function (): void {
    $this->postJson(XFER_VERIFY, ['scan' => 'NO-SUCH-BIN', 'step' => 'source', 'context' => ['leg' => 'move']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'unknown_bin');
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'context' => ['leg' => 'move']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'source_incomplete');
    $this->postJson(XFER_COMMIT, ['scan' => $this->item->sku, 'quantity' => 1, 'device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-MOVE-2', 'context' => ['leg' => 'move', 'source_bin_code' => $this->sourceBin->barcode, 'destination_bin_code' => $this->destinationBin->barcode]])
        ->assertStatus(422)
        ->assertJsonPath('data.result.feedback.error_code', 'not_enough_stock');
    $this->assertDatabaseCount('wms_scan_sync_logs', 0);
});

test('a shipment checks the order, the source warehouse, every item and the transit bin, then ships the order', function (): void {
    wmsReceive($this->sourceBin, $this->item, '6');
    $order = xferOrder('6');
    $draft = xferOrder('1', false);
    $transit = ['leg' => 'ship', 'transfer_order_id' => $order['id'], 'source_bin_code' => $this->sourceBin->barcode];

    $this->postJson(XFER_VERIFY, ['scan' => $draft['transfer_number'], 'step' => 'order', 'context' => ['leg' => 'ship']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_not_shippable');
    $this->postJson(XFER_VERIFY, ['scan' => 'TO-NOPE', 'step' => 'order', 'context' => ['leg' => 'ship']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_order_not_found');
    $this->postJson(XFER_VERIFY, ['scan' => $order['transfer_number'], 'step' => 'order', 'context' => ['leg' => 'ship']])
        ->assertOk()
        ->assertJsonPath('data.feedback.code', 'transfer_order_ok')
        ->assertJsonPath('data.feedback.next_expected_scan', 'source')
        ->assertJsonPath('data.data.order.id', $order['id']);
    $this->postJson(XFER_VERIFY, ['scan' => $this->destinationBin->barcode, 'step' => 'source', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id']]])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_wrong_source_warehouse');
    $this->postJson(XFER_VERIFY, ['scan' => $this->sourceBin->barcode, 'step' => 'source', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id']]])
        ->assertOk()
        ->assertJsonPath('data.feedback.code', 'transfer_source_ok');

    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 7, 'context' => $transit])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_over_quantity');
    $this->postJson(XFER_VERIFY, ['scan' => logisticsItem(['tracking_type' => 'none'])->sku, 'step' => 'item', 'quantity' => 1, 'context' => $transit])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_wrong_item');
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 4, 'context' => $transit])
        ->assertOk()
        ->assertJsonPath('data.feedback.code', 'transfer_item_ok')
        ->assertJsonPath('data.feedback.next_expected_scan', 'item')
        ->assertJsonPath('data.data.complete', false);
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 2, 'context' => [...$transit, 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 4]]]])
        ->assertOk()
        ->assertJsonPath('data.feedback.next_expected_scan', 'destination')
        ->assertJsonPath('data.data.complete', true);

    $this->postJson(XFER_VERIFY, ['scan' => $this->destinationBin->barcode, 'step' => 'destination', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id']]])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_not_transit_bin');

    // Four of six units scanned: the shipment is refused and nothing moved.
    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-SHIP-A', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id'], 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 4]]]])
        ->assertStatus(422)
        ->assertJsonPath('data.result.feedback.error_code', 'transfer_incomplete');
    expect(TransferOrder::query()->findOrFail($order['id'])->status)->toBe('approved')
        ->and(wmsOnHand($this->sourceBin, $this->item))->toBe('6.0000');

    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-SHIP-B', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id'], 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 6]]]])
        ->assertOk()
        ->assertJsonPath('data.result.feedback.code', 'transfer_shipped')
        ->assertJsonPath('data.result.data.order.status', 'in_transit');

    $transitBin = xferTransitBin($order['id']);
    expect(wmsOnHand($this->sourceBin, $this->item))->toBe('0.0000')
        ->and(wmsOnHand($transitBin, $this->item))->toBe('6.0000');

    // The transit bin of the destination warehouse is now the one a shipment confirms.
    $this->postJson(XFER_VERIFY, ['scan' => $transitBin->barcode, 'step' => 'destination', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id']]])
        ->assertOk()
        ->assertJsonPath('data.feedback.code', 'destination_ok');

    // Shipped once: another event for the same order is refused.
    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-SHIP-C', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id'], 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 6]]]])
        ->assertStatus(422)
        ->assertJsonPath('data.result.feedback.error_code', 'transfer_not_shippable');
});

test('a receipt takes the items and the destination bin, in parts, and finishes the order', function (): void {
    $order = xferShipped('6');
    $transitBin = xferTransitBin($order['id']);
    $context = ['leg' => 'receive', 'transfer_order_id' => $order['id']];

    $this->postJson(XFER_VERIFY, ['scan' => xferOrder('1')['transfer_number'], 'step' => 'order', 'context' => ['leg' => 'receive']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_not_receivable');
    $this->postJson(XFER_VERIFY, ['scan' => $order['transfer_number'], 'step' => 'order', 'context' => ['leg' => 'receive']])
        ->assertOk()
        ->assertJsonPath('data.feedback.code', 'transfer_order_ok')
        ->assertJsonPath('data.feedback.next_expected_scan', 'item');
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 7, 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_over_quantity');
    $this->postJson(XFER_VERIFY, ['scan' => $transitBin->barcode, 'step' => 'destination', 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_wrong_destination');
    $this->postJson(XFER_VERIFY, ['scan' => $this->sourceBin->barcode, 'step' => 'destination', 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_wrong_destination');
    $this->postJson(XFER_VERIFY, ['scan' => $this->destinationBin->barcode, 'step' => 'destination', 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.feedback.code', 'destination_ok');

    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-RCV-1', 'context' => [...$context, 'destination_bin_code' => $this->destinationBin->barcode, 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 4]]]])
        ->assertOk()
        ->assertJsonPath('data.result.feedback.code', 'transfer_received_partial')
        ->assertJsonPath('data.result.data.order.status', 'partially_received');
    expect(wmsOnHand($this->destinationBin, $this->item))->toBe('4.0000')
        ->and(wmsOnHand($transitBin, $this->item))->toBe('2.0000');

    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-RCV-2', 'context' => [...$context, 'destination_bin_code' => $this->destinationBin->barcode, 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 2]]]])
        ->assertOk()
        ->assertJsonPath('data.result.feedback.code', 'transfer_received')
        ->assertJsonPath('data.result.data.order.status', 'received');
    expect(wmsOnHand($this->destinationBin, $this->item))->toBe('6.0000')
        ->and(wmsOnHand($transitBin, $this->item))->toBe('0.0000');
});

test('a final receipt with damaged or missing units leaves a discrepancy for a manager', function (): void {
    $order = xferShipped('6');
    $transitBin = xferTransitBin($order['id']);

    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-RCV-D', 'context' => [
        'leg' => 'receive', 'transfer_order_id' => $order['id'], 'final' => true, 'destination_bin_code' => $this->destinationBin->barcode,
        'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 3, 'damaged_qty' => 1]],
    ]])
        ->assertOk()
        ->assertJsonPath('data.result.feedback.feedback_signal', 'warning')
        ->assertJsonPath('data.result.feedback.code', 'transfer_discrepancy')
        ->assertJsonPath('data.result.data.order.status', 'discrepancy_pending');

    expect(wmsOnHand($this->destinationBin, $this->item))->toBe('3.0000')
        // The damaged and the missing units stay on the transit bin until a manager decides.
        ->and(wmsOnHand($transitBin, $this->item))->toBe('3.0000');
});

test('a transfer needs a leg, an order it can see and scanned items', function (): void {
    $order = xferOrder('1');

    $this->postJson(XFER_VERIFY, ['scan' => $order['transfer_number'], 'step' => 'order', 'context' => ['leg' => 'move']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_leg_invalid');
    $this->postJson(XFER_VERIFY, ['scan' => $this->item->sku, 'step' => 'item', 'quantity' => 1, 'context' => ['leg' => 'ship']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_order_required');
    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-NOLINES', 'context' => ['leg' => 'ship', 'transfer_order_id' => $order['id']]])
        ->assertStatus(422)
        ->assertJsonPath('data.result.feedback.error_code', 'transfer_lines_required');
    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-BADLEG', 'scan' => 'x', 'context' => ['leg' => 'teleport']])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['context.leg']);
    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-NOSCAN', 'context' => ['leg' => 'move']])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['scan']);
});

test('a transfer order of another company is never found or shipped', function (): void {
    $foreign = wmsInOtherTenant(static fn (): TransferOrder => TransferOrder::factory()->create(['tenant_id' => app(TenantContext::class)->getTenantId()]));

    $this->postJson(XFER_VERIFY, ['scan' => $foreign->transfer_number, 'step' => 'order', 'context' => ['leg' => 'ship']])
        ->assertOk()
        ->assertJsonPath('data.feedback.error_code', 'transfer_order_not_found');
    $this->postJson(XFER_COMMIT, ['device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-FOREIGN', 'context' => ['leg' => 'ship', 'transfer_order_id' => $foreign->id, 'lines' => [['stock_item_id' => $this->item->id, 'quantity' => 1]]]])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['context.transfer_order_id']);
});

test('the offline queue ships and receives orders and keeps a refused one as a conflict', function (): void {
    wmsReceive($this->sourceBin, $this->item, '3');
    $order = xferOrder('3');
    $event = static fn (string $uuid, int $sequence, array $context): array => [
        'client_event_uuid' => $uuid, 'device_uid' => 'TERM-01', 'sequence_number' => $sequence, 'scanned_at' => now()->subMinutes(5)->toIso8601String(),
        'workflow' => 'transfer', 'payload' => ['leg' => $context['leg'], 'transfer_order_id' => $order['id'], ...$context],
    ];
    $lines = [['stock_item_id' => $this->item->id, 'quantity' => 3]];

    $this->postJson('/api/v1/wms/sync/push', ['events' => [
        $event('Q-SHIP', 1, ['leg' => 'ship', 'lines' => $lines]),
        $event('Q-SHIP-AGAIN', 2, ['leg' => 'ship', 'lines' => $lines]),
    ]])
        ->assertOk()
        ->assertJsonPath('data.processed', 1)
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.results.0.result.feedback.code', 'transfer_shipped')
        ->assertJsonPath('data.results.1.conflict.code', 'transfer_not_shippable');

    $this->postJson('/api/v1/wms/sync/push', ['events' => [
        $event('Q-RECEIVE', 3, ['leg' => 'receive', 'final' => true, 'destination_bin_code' => $this->destinationBin->barcode, 'lines' => $lines]),
    ]])
        ->assertOk()
        ->assertJsonPath('data.results.0.result.feedback.code', 'transfer_received');

    expect(wmsOnHand($this->destinationBin, $this->item))->toBe('3.0000')
        ->and(TransferOrder::query()->findOrFail($order['id'])->status)->toBe('received');
    $this->getJson('/api/v1/wms/sync/conflicts')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.workflow', 'transfer');
});

test('the snapshot lists the transfer orders a terminal can work on offline and the pharmaceutical code rules', function (): void {
    wmsReceive($this->sourceBin, $this->item, '2');
    $order = xferOrder('2');
    xferOrder('1', false);

    $response = $this->postJson('/api/v1/wms/sync/pull', ['warehouse_id' => $this->warehouse->id])->assertOk();

    expect(array_column($response->json('data.tasks.transfer_orders'), 'id'))->toBe([$order['id']])
        ->and($response->json('data.tasks.transfer_orders.0.transfer_number'))->toBe($order['transfer_number'])
        ->and($response->json('data.sync.conflict_policy'))->toBe('manual')
        ->and($response->json('data.gs1_rules.pharma_aic'))->toBe(['length' => 9, 'code39_prefix' => 'A', 'gtin13_prefix' => '380', 'gtin14_prefix' => '0380']);
});

test('the scanning request refuses a transfer order that does not exist before the flow runs', function (): void {
    $this->postJson(XFER_VERIFY, ['scan' => 'X', 'context' => ['leg' => 'ship', 'transfer_order_id' => '00000000-0000-0000-0000-000000000000']])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['context.transfer_order_id']);
    $this->postJson(XFER_VERIFY, ['scan' => 'X', 'context' => ['leg' => 'ship', 'lines' => [['quantity' => 1]]]])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['context.lines.0.stock_item_id']);
});
