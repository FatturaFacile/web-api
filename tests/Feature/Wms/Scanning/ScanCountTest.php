<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\InventoryCountLine;
use Modules\Inventory\Models\InventoryCountSession;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

/**
 * An open count session of the warehouse, created through the inventory API.
 *
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function scanningCountSession(array $extra = []): array
{
    return test()->postJson('/api/v1/inventory/counts', $extra + [
        'warehouse_id' => test()->warehouse->id, 'count_type' => 'spot_check', 'scheduled_date' => now()->toDateString(), 'is_blind' => true,
    ])->assertSuccessful()->json();
}

/**
 * @param  list<string>  $codes
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function scanningBurst(string $sessionId, string $uuid, string $binBarcode, array $codes, array $extra = []): array
{
    return [
        'device_uid' => 'TERM-01',
        'client_event_uuid' => $uuid,
        'bin_code' => $binBarcode,
        'scans' => array_map(static fn (string $code): array => ['scan' => $code], $codes),
        ...$extra,
    ];
}

test('a burst of barcode scans adds one unit per scan to the count line of the bin', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '3');
    $session = scanningCountSession();

    $response = $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-C1', $bin->barcode, [SCAN_GTIN13, SCAN_GTIN13, SCAN_GTIN13]))
        ->assertOk()
        ->assertJsonPath('data.status', 'processed')
        ->assertJsonPath('data.result.feedback.code', 'counted')
        ->assertJsonPath('data.result.data.scans', 3)
        ->assertJsonPath('data.result.data.blind', true)
        ->assertJsonPath('data.result.data.lines.0.system_quantity', null)
        ->assertJsonPath('data.result.data.lines.0.sku', $item->sku);

    expect((float) $response->json('data.result.data.lines.0.counted_quantity'))->toBe(3.0)
        ->and((float) InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->where('warehouse_bin_id', $bin->id)->sole()->counted_quantity)->toBe(3.0);

    // A second burst keeps counting on top of the first.
    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-C2', $bin->barcode, [SCAN_GTIN13]))->assertOk();
    expect((float) InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->where('warehouse_bin_id', $bin->id)->sole()->counted_quantity)->toBe(4.0);
});

test('a burst sent twice counts once', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '2');
    $session = scanningCountSession();
    $payload = scanningBurst($session['id'], 'EV-DUP', $bin->barcode, [SCAN_GTIN13, SCAN_GTIN13]);

    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", $payload)->assertOk()->assertJsonPath('data.already_processed', false);
    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", $payload)->assertOk()->assertJsonPath('data.already_processed', true);

    expect((float) InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->sole()->counted_quantity)->toBe(2.0);
});

test('scanning a bin barcode switches the bin and goods found where none were expected get a line', function (): void {
    $item = scanningItem('none');
    $first = logisticsBin($this->warehouse);
    $second = logisticsBin($this->warehouse, bin: 'B2');
    logisticsQuant($first, $item, '1');
    $session = scanningCountSession();

    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-SW', $first->barcode, [SCAN_GTIN13, $second->barcode, SCAN_GTIN13, SCAN_GTIN13]))
        ->assertOk()
        ->assertJsonPath('data.result.data.current_bin.id', $second->id)
        ->assertJsonCount(2, 'data.result.data.lines');

    $lines = InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->get()->keyBy('warehouse_bin_id');
    expect((float) $lines[$first->id]->counted_quantity)->toBe(1.0)
        ->and((float) $lines[$second->id]->counted_quantity)->toBe(2.0)
        ->and((float) $lines[$second->id]->system_quantity)->toBe(0.0);
});

test('an RFID tag read twice counts once and the count carried by a GS1 code is used', function (): void {
    $item = scanningItem('none', ['barcode_ean13' => '0614141123458']);
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '2');
    $session = scanningCountSession();

    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-RFID', $bin->barcode, [
        '3074257BF7194E4000001A85',
        '3074257BF7194E4000001A85',
        'urn:epc:tag:sgtin-96:3.0614141.812345.6790',
    ]))
        ->assertOk()
        ->assertJsonPath('data.result.data.duplicates', 1)
        ->assertJsonPath('data.result.feedback.code', 'counted');
    expect((float) InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->sole()->counted_quantity)->toBe(2.0);

    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-GS1', $bin->barcode, ['(01)80614141123458(37)10']))->assertOk();
    expect((float) InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->sole()->counted_quantity)->toBe(12.0);
});

test('a typed quantity replaces the count of the line and unknown scans are reported', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '8');
    $session = scanningCountSession();

    $response = $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", [
        'device_uid' => 'TERM-01',
        'client_event_uuid' => 'EV-SET',
        'bin_code' => $bin->barcode,
        'mode' => 'set',
        'scans' => [['scan' => SCAN_GTIN13, 'quantity' => 7], ['scan' => 'NOT-A-PRODUCT']],
    ])->assertOk()->assertJsonPath('data.result.feedback.feedback_signal', 'warning')->assertJsonPath('data.result.feedback.error_code', 'count_partial');

    expect($response->json('data.result.data.unresolved'))->toBe(['NOT-A-PRODUCT'])
        ->and((float) InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->sole()->counted_quantity)->toBe(7.0);

    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-NONE', $bin->barcode, ['NOT-A-PRODUCT']))
        ->assertStatus(422)
        ->assertJsonPath('data.conflict.code', 'nothing_counted');
});

test('the summary hides the system quantity of a blind count until a supervisor asks for it', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '5');
    $session = scanningCountSession();
    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-S', $bin->barcode, [SCAN_GTIN13, SCAN_GTIN13]))->assertOk();

    $blind = $this->getJson("/api/v1/wms/inventory-counts/{$session['id']}/summary")->assertOk();
    expect($blind->json('data.lines_counted'))->toBe(1)
        ->and($blind->json('data.lines_with_variance'))->toBe(1)
        ->and($blind->json('data.lines.0.system_quantity'))->toBeNull();

    $revealed = $this->getJson("/api/v1/wms/inventory-counts/{$session['id']}/summary?reveal=1")->assertOk();
    expect((float) $revealed->json('data.lines.0.system_quantity'))->toBe(5.0)
        ->and((float) $revealed->json('data.lines.0.discrepancy_quantity'))->toBe(-3.0);
});

test('a closed session refuses further scans', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '1');
    $session = scanningCountSession();
    InventoryCountLine::query()->where('inventory_count_session_id', $session['id'])->update(['counted_quantity' => 1]);
    InventoryCountSession::query()->whereKey($session['id'])->update(['status' => 'completed']);

    $this->postJson("/api/v1/wms/inventory-counts/{$session['id']}/scan-burst", scanningBurst($session['id'], 'EV-CL', $bin->barcode, [SCAN_GTIN13]))
        ->assertStatus(422)
        ->assertJsonPath('data.conflict.code', 'session_closed');
});

test('a verify scan on the count flow tells the bin from the item', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse);
    logisticsQuant($bin, $item, '1');
    $session = scanningCountSession();
    $verify = fn (string $scan) => $this->postJson('/api/v1/wms/scanning/workflows/inventory_count/verify', ['scan' => $scan, 'context' => ['session_id' => $session['id'], 'bin_code' => $bin->barcode]])->assertOk();

    $verify($bin->barcode)->assertJsonPath('data.feedback.code', 'count_bin_ok');
    $verify(SCAN_GTIN13)->assertJsonPath('data.feedback.code', 'count_item_ok');
    $verify('UNKNOWN')->assertJsonPath('data.feedback.error_code', 'unknown_item');
});
