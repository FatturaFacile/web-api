<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

test('a raw GS1 scan is decoded into its application identifiers', function (): void {
    $this->postJson('/api/v1/wms/scanning/decode', ['scan' => ']C1'.scanningLabel('LOT-7', '270630', '(3103)000750')])
        ->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.kind', 'gs1')
        ->assertJsonPath('data.symbology', 'gs1_128')
        ->assertJsonPath('data.attributes.gtin', SCAN_GTIN14)
        ->assertJsonPath('data.attributes.lot', 'LOT-7')
        ->assertJsonPath('data.attributes.expiry_date', '2027-06-30')
        ->assertJsonPath('data.attributes.net_weight_kg', '0.750')
        ->assertJsonPath('data.elements.0.label', 'GTIN');
});

test('a scan is required', function (): void {
    $this->postJson('/api/v1/wms/scanning/decode', [])->assertStatus(422)->assertJsonValidationErrors(['scan']);
    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => 'X', 'warehouse_id' => '00000000-0000-0000-0000-000000000000'])->assertStatus(422)->assertJsonValidationErrors(['warehouse_id']);
});

test('a GS1 label is resolved to the item, the lot, the expiry and the stock', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lot = logisticsLot($item, ['lot_number' => 'ABC123', 'expiration_date' => now()->addDays(10)->toDateString()]);
    logisticsQuant($bin, $item, '5', $lot);

    $response = $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => scanningLabel('ABC123'), 'warehouse_id' => $this->warehouse->id])->assertOk();

    $response->assertJsonPath('data.resolution.entity_type', 'lot')
        ->assertJsonPath('data.resolution.item.sku', $item->sku)
        ->assertJsonPath('data.resolution.lot.exists', true)
        ->assertJsonPath('data.resolution.expiry.status', 'near_expiry')
        ->assertJsonPath('data.resolution.stock.bins.0.barcode', $bin->barcode)
        ->assertJsonPath('data.feedback.feedback_signal', 'warning')
        ->assertJsonPath('data.feedback.audio_cue', 'beep_double');

    expect((float) $response->json('data.resolution.stock.on_hand'))->toBe(5.0);
});

test('an expired lot is an error with the low buzz', function (): void {
    $item = scanningItem();
    logisticsLot($item, ['lot_number' => 'OLD', 'expiration_date' => now()->subDays(3)->toDateString()]);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => scanningLabel('OLD')])
        ->assertOk()
        ->assertJsonPath('data.resolution.expiry.status', 'expired')
        ->assertJsonPath('data.feedback.feedback_signal', 'error')
        ->assertJsonPath('data.feedback.error_code', 'expired')
        ->assertJsonPath('data.feedback.audio_cue', 'buzz_low')
        ->assertJsonPath('data.feedback.haptic_pattern', [400, 120, 400, 120, 400]);
});

test('a lot that does not exist yet can be created on receipt of a lot tracked item', function (): void {
    scanningItem();

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => scanningLabel('FRESH', '280131')])
        ->assertOk()
        ->assertJsonPath('data.resolution.entity_type', 'item')
        ->assertJsonPath('data.resolution.lot.exists', false)
        ->assertJsonPath('data.resolution.lot.auto_create_eligible', true)
        ->assertJsonPath('data.resolution.expiry.date', '2028-01-31');
});

test('a bin barcode, an SKU and a serial number are resolved', function (): void {
    $item = scanningItem('serial');
    $bin = logisticsBin($this->warehouse);
    $item->serialNumbers()->create(['tenant_id' => $this->tenant->id, 'serial_number' => 'SN-42', 'status' => 'in_stock', 'current_warehouse_bin_id' => $bin->id]);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => $bin->barcode])->assertOk()->assertJsonPath('data.resolution.entity_type', 'bin')->assertJsonPath('data.resolution.bin.id', $bin->id);
    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => $item->sku])->assertOk()->assertJsonPath('data.resolution.entity_type', 'item');
    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => 'SN-42'])->assertOk()->assertJsonPath('data.resolution.entity_type', 'serial')->assertJsonPath('data.resolution.item.id', $item->id);
});

test('an RFID EPC is resolved to the item of its GTIN', function (): void {
    $item = scanningItem('none', ['barcode_ean13' => '0614141123458']);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => '3074257BF7194E4000001A85'])
        ->assertOk()
        ->assertJsonPath('data.decoded.kind', 'epc')
        ->assertJsonPath('data.decoded.epc.scheme', 'sgtin-96')
        ->assertJsonPath('data.resolution.item.id', $item->id);
});

test('an unknown code is a warning, not an error', function (): void {
    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => 'NOBODY-KNOWS-ME'])
        ->assertOk()
        ->assertJsonPath('data.resolution.resolved', false)
        ->assertJsonPath('data.feedback.feedback_signal', 'warning')
        ->assertJsonPath('data.feedback.error_code', 'not_found');
});

test('records of another company are never resolved', function (): void {
    wmsInOtherTenant(fn () => scanningItem());

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => scanningLabel('LOT1')])
        ->assertOk()
        ->assertJsonPath('data.resolution.resolved', false);
});

test('every scan is logged for the supervisor console', function (): void {
    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => 'UNKNOWN-1', 'device_uid' => 'TERM-01'])->assertOk();
    $this->postJson('/api/v1/wms/scanning/decode', ['scan' => '5901234123457'])->assertOk();

    $this->getJson('/api/v1/wms/scanning/events')
        ->assertOk()
        ->assertJsonCount(2, 'data')
        ->assertJsonPath('data.0.operation', 'decode');
    $this->getJson('/api/v1/wms/scanning/events?signal=warning')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.raw_scan', 'UNKNOWN-1');
    $this->getJson('/api/v1/wms/scanning/overview')->assertOk()->assertJsonPath('data.scans', 2)->assertJsonPath('data.warnings', 1);
});

test('the reference data lists the drivers, symbologies and identifiers', function (): void {
    $response = $this->getJson('/api/v1/wms/scanning/reference')->assertOk();

    expect(array_column($response->json('data.drivers'), 'driver'))->toContain('zebra_datawedge', 'honeywell_mobility', 'datalogic_sdk', 'uhf_rfid_reader', 'mobile_camera')
        ->and(array_column($response->json('data.application_identifiers'), 'ai'))->toContain('00', '01', '10', '17', '21', '3103', '3303', '91');
});
