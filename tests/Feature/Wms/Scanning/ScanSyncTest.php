<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\StockPickLine;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

/**
 * A pick event as a terminal queues it while offline.
 *
 * @param  array<string, mixed>  $payload
 * @return array<string, mixed>
 */
function scanningQueuedPick(string $uuid, int $sequence, string $lineId, string $binBarcode, string $scan, string $quantity, array $payload = []): array
{
    return [
        'client_event_uuid' => $uuid,
        'device_uid' => 'TERM-01',
        'sequence_number' => $sequence,
        'scanned_at' => now()->subMinutes(10)->toIso8601String(),
        'workflow' => 'picking',
        'payload' => ['scan' => $scan, 'pick_line_id' => $lineId, 'bin_code' => $binBarcode, 'quantity' => $quantity, ...$payload],
    ];
}

test('an offline queue is applied once and a second delivery changes nothing', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lineId = scanningPickLine($bin, $item, '4', logisticsLot($item, ['lot_number' => 'L1']));
    $event = scanningQueuedPick('EV-1', 1, $lineId, $bin->barcode, scanningLabel('L1'), '4');

    $this->postJson('/api/v1/wms/sync/push', ['events' => [$event]])
        ->assertOk()
        ->assertJsonPath('data.processed', 1)
        ->assertJsonPath('data.duplicates', 0)
        ->assertJsonPath('data.conflicts', 0)
        ->assertJsonPath('data.results.0.status', 'processed')
        ->assertJsonPath('data.results.0.already_processed', false);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [$event]])
        ->assertOk()
        ->assertJsonPath('data.processed', 0)
        ->assertJsonPath('data.duplicates', 1)
        ->assertJsonPath('data.results.0.already_processed', true)
        ->assertJsonPath('data.results.0.status', 'processed');

    expect(StockPickLine::query()->findOrFail($lineId)->status)->toBe('picked');
    $this->assertDatabaseCount('wms_scan_sync_logs', 1);
});

test('events are applied in sequence order and one refused event does not stop the others', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $other = logisticsBin($this->warehouse, bin: 'B2');
    $lot = logisticsLot($item, ['lot_number' => 'L1']);
    logisticsQuant($bin, $item, '3', $lot);
    $first = scanningPickLine($bin, $item, '2', $lot, false);
    $second = scanningPickLine($bin, $item, '1', $lot, false);

    $response = $this->postJson('/api/v1/wms/sync/push', ['events' => [
        scanningQueuedPick('EV-B', 2, $second, $other->barcode, scanningLabel('L1'), '1'),
        scanningQueuedPick('EV-A', 1, $first, $bin->barcode, scanningLabel('L1'), '2'),
    ]])->assertOk();

    $response->assertJsonPath('data.processed', 1)
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.results.0.client_event_uuid', 'EV-A')
        ->assertJsonPath('data.results.1.client_event_uuid', 'EV-B')
        ->assertJsonPath('data.results.1.status', 'conflict')
        ->assertJsonPath('data.results.1.conflict.code', 'wrong_bin');

    expect(StockPickLine::query()->findOrFail($first)->status)->toBe('picked')
        ->and(StockPickLine::query()->findOrFail($second)->status)->toBe('pending');
});

test('stock that moved while the terminal was offline becomes a conflict a supervisor can see', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lineId = scanningPickLine($bin, $item, '1', logisticsLot($item, ['lot_number' => 'L1']));
    StockPickLine::query()->whereKey($lineId)->update(['status' => 'picked']);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [scanningQueuedPick('EV-LATE', 1, $lineId, $bin->barcode, scanningLabel('L1'), '1')]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.results.0.conflict.code', 'line_closed');

    $this->getJson('/api/v1/wms/sync/conflicts')
        ->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.client_event_uuid', 'EV-LATE')
        ->assertJsonPath('data.0.conflict_code', 'line_closed')
        ->assertJsonPath('data.0.device_uid', 'TERM-01');
    $this->getJson('/api/v1/wms/scanning/overview')->assertOk()->assertJsonPath('data.open_conflicts', 1);

    // The same event sent again is not applied a second time: it answers with the stored conflict.
    $this->postJson('/api/v1/wms/sync/push', ['events' => [scanningQueuedPick('EV-LATE', 1, $lineId, $bin->barcode, scanningLabel('L1'), '1')]])
        ->assertOk()
        ->assertJsonPath('data.duplicates', 1)
        ->assertJsonPath('data.results.0.status', 'conflict');
    $this->assertDatabaseCount('wms_scan_sync_logs', 1);
});

test('a supervisor can discard, accept or retry a conflict', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $other = logisticsBin($this->warehouse, bin: 'B2');
    $lineId = scanningPickLine($bin, $item, '1', logisticsLot($item, ['lot_number' => 'L1']));
    $this->postJson('/api/v1/wms/sync/push', ['events' => [scanningQueuedPick('EV-W', 1, $lineId, $other->barcode, scanningLabel('L1'), '1')]])->assertOk();
    $log = WmsScanSyncLog::query()->where('client_event_uuid', 'EV-W')->sole();

    $this->postJson("/api/v1/wms/sync/conflicts/{$log->id}/resolve", ['action' => 'retry'])
        ->assertOk()
        ->assertJsonPath('data.status', 'conflict')
        ->assertJsonPath('data.conflict_code', 'wrong_bin');

    // The operator really picked from the other bin: the supervisor corrects the event and retries.
    $log->update(['payload' => [...$log->payload, 'bin_code' => $bin->barcode]]);
    $this->postJson("/api/v1/wms/sync/conflicts/{$log->id}/resolve", ['action' => 'retry', 'note' => 'Bin label was scratched'])
        ->assertOk()
        ->assertJsonPath('data.status', 'resolved')
        ->assertJsonPath('data.resolution', 'retry')
        ->assertJsonPath('data.resolution_note', 'Bin label was scratched');
    expect(StockPickLine::query()->findOrFail($lineId)->status)->toBe('picked');

    $this->postJson("/api/v1/wms/sync/conflicts/{$log->id}/resolve", ['action' => 'discard'])->assertStatus(422);
    $this->getJson('/api/v1/wms/sync/conflicts')->assertOk()->assertJsonCount(0, 'data');

    $discarded = WmsScanSyncLog::query()->create(['tenant_id' => $this->tenant->id, 'device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-D', 'sequence_number' => 9, 'workflow' => 'picking', 'operation' => 'commit', 'payload' => [], 'status' => 'conflict', 'conflict_code' => 'wrong_bin', 'scanned_at' => now()]);
    $this->postJson("/api/v1/wms/sync/conflicts/{$discarded->id}/resolve", ['action' => 'discard'])->assertOk()->assertJsonPath('data.status', 'discarded');
    $this->postJson('/api/v1/wms/sync/conflicts/00000000-0000-0000-0000-000000000000/resolve', ['action' => 'discard'])->assertNotFound();
    $this->postJson("/api/v1/wms/sync/conflicts/{$discarded->id}/resolve", ['action' => 'explode'])->assertStatus(422)->assertJsonValidationErrors(['action']);
});

test('a queue with the same event twice or an unknown flow is refused', function (): void {
    $event = scanningQueuedPick('EV-1', 1, '00000000-0000-0000-0000-000000000001', 'BIN', 'X', '1');

    $this->postJson('/api/v1/wms/sync/push', ['events' => [$event, $event]])->assertStatus(422)->assertJsonValidationErrors(['events.0.client_event_uuid']);
    $this->postJson('/api/v1/wms/sync/push', ['events' => [[...$event, 'workflow' => 'teleport']]])->assertStatus(422)->assertJsonValidationErrors(['events.0.workflow']);
    $this->postJson('/api/v1/wms/sync/push', ['events' => []])->assertStatus(422);
});

test('the snapshot carries what a terminal needs to work offline', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lineId = scanningPickLine($bin, $item, '4', logisticsLot($item, ['lot_number' => 'L1']));
    $session = $this->postJson('/api/v1/inventory/counts', ['warehouse_id' => $this->warehouse->id, 'count_type' => 'spot_check', 'scheduled_date' => now()->toDateString()])->json();

    $response = $this->postJson('/api/v1/wms/sync/pull', ['warehouse_id' => $this->warehouse->id])->assertOk();

    expect($response->json('data.full'))->toBeTrue()
        ->and(array_column($response->json('data.items'), 'sku'))->toContain($item->sku)
        ->and(array_column($response->json('data.bins'), 'barcode'))->toContain($bin->barcode)
        ->and(array_column($response->json('data.tasks.pick_lines'), 'pick_line_id'))->toBe([$lineId])
        ->and(array_column($response->json('data.tasks.count_sessions'), 'id'))->toContain($session['id'])
        ->and(array_column($response->json('data.gs1_rules.application_identifiers'), 'ai'))->toContain('01', '17', '3103')
        ->and($response->json('data.gs1_rules.group_separator_ascii'))->toBe(29);

    $cursor = $response->json('data.cursor');
    $this->postJson('/api/v1/wms/sync/pull', ['warehouse_id' => $this->warehouse->id, 'since' => now()->addMinute()->toIso8601String()])
        ->assertOk()
        ->assertJsonPath('data.full', false)
        ->assertJsonCount(0, 'data.items');
    expect($cursor)->not->toBeNull();
});

test('the sync log lists what the terminals sent', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lineId = scanningPickLine($bin, $item, '1', logisticsLot($item, ['lot_number' => 'L1']));
    $this->postJson('/api/v1/wms/sync/push', ['events' => [scanningQueuedPick('EV-LOG', 1, $lineId, $bin->barcode, scanningLabel('L1'), '1')]])->assertOk();

    $this->getJson('/api/v1/wms/sync/logs?search=term-01')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.status', 'processed');
    $this->getJson('/api/v1/wms/sync/logs?sync_status=conflict')->assertOk()->assertJsonCount(0, 'data');
});
