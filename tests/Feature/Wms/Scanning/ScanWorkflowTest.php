<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockSerialNumber;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

const SCAN_VERIFY = '/api/v1/wms/scanning/workflows/%s/verify';
const SCAN_COMMIT = '/api/v1/wms/scanning/workflows/%s/commit';

test('picking refuses a wrong bin at once and accepts the right one', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $other = logisticsBin($this->warehouse, bin: 'B2');
    $lineId = scanningPickLine($bin, $item, '4', logisticsLot($item, ['lot_number' => 'L1']));

    $this->postJson(sprintf(SCAN_VERIFY, 'picking'), ['scan' => $other->barcode, 'step' => 'bin', 'context' => ['pick_line_id' => $lineId]])
        ->assertOk()
        ->assertJsonPath('data.accepted', false)
        ->assertJsonPath('data.feedback.feedback_signal', 'error')
        ->assertJsonPath('data.feedback.error_code', 'wrong_bin')
        ->assertJsonPath('data.feedback.audio_cue', 'buzz_low')
        ->assertJsonPath('data.feedback.details.expected_bin.id', $bin->id);

    $this->postJson(sprintf(SCAN_VERIFY, 'picking'), ['scan' => $bin->barcode, 'step' => 'bin', 'context' => ['pick_line_id' => $lineId]])
        ->assertOk()
        ->assertJsonPath('data.accepted', true)
        ->assertJsonPath('data.feedback.feedback_signal', 'success')
        ->assertJsonPath('data.feedback.audio_cue', 'chime_high')
        ->assertJsonPath('data.feedback.next_expected_scan', 'item');
});

test('picking checks the item, the requested lot and the expiry of the scan', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lot = logisticsLot($item, ['lot_number' => 'L1']);
    logisticsLot($item, ['lot_number' => 'L2']);
    $lineId = scanningPickLine($bin, $item, '4', $lot);
    $verify = fn (string $scan, array $context = []) => $this->postJson(sprintf(SCAN_VERIFY, 'picking'), ['scan' => $scan, 'step' => 'item', 'context' => ['pick_line_id' => $lineId, ...$context]])->assertOk();

    $verify(logisticsItem()->sku)->assertJsonPath('data.feedback.error_code', 'wrong_item');
    $verify($item->sku)->assertJsonPath('data.feedback.error_code', 'lot_required');
    $verify(scanningLabel('L2'))->assertJsonPath('data.feedback.error_code', 'wrong_lot');
    $verify(scanningLabel('L1', '200101'))->assertJsonPath('data.feedback.error_code', 'expired');
    $verify(scanningLabel('L1'), ['scanned_quantity' => '1'])
        ->assertJsonPath('data.accepted', true)
        ->assertJsonPath('data.feedback.code', 'item_verified')
        ->assertJsonPath('data.feedback.next_expected_scan', 'item');
    $verify(scanningLabel('L1', null, '(37)3'), ['scanned_quantity' => '1'])
        ->assertJsonPath('data.feedback.code', 'line_complete')
        ->assertJsonPath('data.feedback.next_expected_scan', 'confirm');
    $verify(scanningLabel('L1', null, '(37)5'))->assertJsonPath('data.feedback.error_code', 'over_pick');
});

test('picking warns when a lot that expires earlier is still in the bin', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $early = logisticsLot($item, ['lot_number' => 'EARLY', 'expiration_date' => now()->addDays(90)->toDateString()]);
    $late = logisticsLot($item, ['lot_number' => 'LATE', 'expiration_date' => now()->addDays(200)->toDateString()]);
    $lineId = scanningPickLine($bin, $item, '1');
    logisticsQuant($bin, $item, '3', $early);
    logisticsQuant($bin, $item, '3', $late);

    $this->postJson(sprintf(SCAN_VERIFY, 'picking'), ['scan' => scanningLabel('LATE'), 'step' => 'item', 'context' => ['pick_line_id' => $lineId]])
        ->assertOk()
        ->assertJsonPath('data.accepted', true)
        ->assertJsonPath('data.feedback.feedback_signal', 'warning')
        ->assertJsonPath('data.feedback.error_code', 'fefo_violation');
});

test('picking posts a line once and answers a resend with the first answer', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lot = logisticsLot($item, ['lot_number' => 'L1']);
    $lineId = scanningPickLine($bin, $item, '4', $lot);
    $payload = scanningPickCommit($lineId, $bin, scanningLabel('L1'), '4', 'EV-PICK-1');

    $this->postJson(sprintf(SCAN_COMMIT, 'picking'), $payload)
        ->assertOk()
        ->assertJsonPath('data.status', 'processed')
        ->assertJsonPath('data.already_processed', false)
        ->assertJsonPath('data.result.feedback.code', 'pick_done');
    $this->postJson(sprintf(SCAN_COMMIT, 'picking'), $payload)
        ->assertOk()
        ->assertJsonPath('data.already_processed', true)
        ->assertJsonPath('data.result.feedback.code', 'pick_done');

    expect(StockPickLine::query()->findOrFail($lineId)->status)->toBe('picked')
        ->and(StockPickLine::query()->findOrFail($lineId)->picked_by_user_id)->toBe($this->user->id);
    $this->assertDatabaseCount('wms_scan_sync_logs', 1);
});

test('a pick with less than asked needs a reason and is then closed as short', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $lot = logisticsLot($item, ['lot_number' => 'L1']);
    $lineId = scanningPickLine($bin, $item, '4', $lot);

    $this->postJson(sprintf(SCAN_COMMIT, 'picking'), scanningPickCommit($lineId, $bin, scanningLabel('L1'), '2', 'EV-S1'))
        ->assertStatus(422)
        ->assertJsonPath('data.result.feedback.error_code', 'short_reason_required');
    expect(StockPickLine::query()->findOrFail($lineId)->status)->toBe('pending');

    $this->postJson(sprintf(SCAN_COMMIT, 'picking'), scanningPickCommit($lineId, $bin, scanningLabel('L1'), '2', 'EV-S2', ['short_reason' => 'out_of_stock']))
        ->assertOk()
        ->assertJsonPath('data.result.feedback.feedback_signal', 'warning')
        ->assertJsonPath('data.result.feedback.code', 'pick_short');
    expect(StockPickLine::query()->findOrFail($lineId)->status)->toBe('shorted');
});

test('a refused online commit leaves no trace in the sync ledger', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse);
    $other = logisticsBin($this->warehouse, bin: 'B2');
    $lineId = scanningPickLine($bin, $item, '1', logisticsLot($item, ['lot_number' => 'L1']));

    $this->postJson(sprintf(SCAN_COMMIT, 'picking'), scanningPickCommit($lineId, $other, scanningLabel('L1'), '1', 'EV-X'))
        ->assertStatus(422)
        ->assertJsonPath('data.conflict.code', 'wrong_bin');

    $this->assertDatabaseCount('wms_scan_sync_logs', 0);
    $this->getJson('/api/v1/wms/scanning/events?signal=error')->assertOk()->assertJsonPath('data.0.error_code', 'wrong_bin');
});

test('receiving checks the lot and the expiry, then books the goods into the bin', function (): void {
    $item = scanningItem();
    $bin = logisticsBin($this->warehouse, 'receiving', bin: 'DOCK');
    $verify = fn (string $scan, array $payload = []) => $this->postJson(sprintf(SCAN_VERIFY, 'receiving'), ['scan' => $scan, 'step' => 'item', ...$payload])->assertOk();

    $verify($item->sku)->assertJsonPath('data.feedback.error_code', 'lot_required');
    $verify(scanningLabel('R1', '200101'))->assertJsonPath('data.feedback.error_code', 'expired');
    $verify(scanningLabel('R1', now()->addDays(5)->format('ymd')))->assertJsonPath('data.accepted', true)->assertJsonPath('data.feedback.error_code', 'near_expiry');
    $verify('UNKNOWN-ITEM')->assertJsonPath('data.feedback.error_code', 'unknown_item');
    $this->postJson(sprintf(SCAN_VERIFY, 'receiving'), ['scan' => $bin->barcode, 'step' => 'location'])->assertOk()->assertJsonPath('data.feedback.next_expected_scan', 'item');
    $this->postJson(sprintf(SCAN_VERIFY, 'receiving'), ['scan' => 'PO-NOPE', 'step' => 'document'])->assertOk()->assertJsonPath('data.feedback.error_code', 'document_not_found');

    $this->postJson(sprintf(SCAN_COMMIT, 'receiving'), [
        'scan' => scanningLabel('R1', '280131', '(37)12'),
        'device_uid' => 'TERM-01',
        'client_event_uuid' => 'EV-RCV-1',
        'context' => ['bin_code' => $bin->barcode],
    ])->assertOk()->assertJsonPath('data.result.feedback.code', 'received');

    expect(wmsOnHand($bin, $item))->toBe('12.0000')
        ->and($item->lots()->where('lot_number', 'R1')->sole()->expiration_date->toDateString())->toBe('2028-01-31');
});

test('a serialised item is received one unit at a time and a serial is never received twice', function (): void {
    $item = scanningItem('serial');
    $bin = logisticsBin($this->warehouse, 'receiving', bin: 'DOCK');
    $item->serialNumbers()->create(['tenant_id' => $this->tenant->id, 'serial_number' => 'SN-1', 'status' => 'in_stock', 'current_warehouse_bin_id' => $bin->id]);

    $this->postJson(sprintf(SCAN_VERIFY, 'receiving'), ['scan' => '(01)'.SCAN_GTIN14.'(21)SN-1', 'step' => 'item'])->assertOk()->assertJsonPath('data.feedback.error_code', 'serial_duplicate');
    $this->postJson(sprintf(SCAN_VERIFY, 'receiving'), ['scan' => '(01)'.SCAN_GTIN14.'(21)SN-2(37)2', 'step' => 'item'])->assertOk()->assertJsonPath('data.feedback.error_code', 'serial_quantity');
    $this->postJson(sprintf(SCAN_VERIFY, 'receiving'), ['scan' => '(01)'.SCAN_GTIN14, 'step' => 'item'])->assertOk()->assertJsonPath('data.feedback.error_code', 'serial_required');

    $this->postJson(sprintf(SCAN_COMMIT, 'receiving'), ['scan' => '(01)'.SCAN_GTIN14.'(21)SN-2', 'device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-SER', 'context' => ['bin_code' => $bin->barcode]])->assertOk();
    expect(StockSerialNumber::query()->where('serial_number', 'SN-2')->exists())->toBeTrue();
});

test('received goods can be wrapped in a load unit with its SSCC', function (): void {
    $item = scanningItem('none');
    $bin = logisticsBin($this->warehouse, 'receiving', bin: 'DOCK');

    $response = $this->postJson(sprintf(SCAN_COMMIT, 'receiving'), [
        'scan' => '(01)'.SCAN_GTIN14.'(37)6',
        'device_uid' => 'TERM-01',
        'client_event_uuid' => 'EV-LU',
        'context' => ['bin_code' => $bin->barcode, 'create_load_unit' => true, 'container_type' => 'euro_pallet'],
    ])->assertOk();

    expect($response->json('data.result.data.load_unit.sscc'))->toHaveLength(18)
        ->and(wmsOnHand($bin, $item))->toBe('6.0000');
});

test('putaway suggests bins and refuses a destination it did not suggest', function (): void {
    $item = scanningItem('none');
    $source = logisticsBin($this->warehouse, 'receiving', bin: 'DOCK');
    $target = logisticsBin($this->warehouse, 'storage', 'A9', 'R1', 'B1');
    $shipping = logisticsBin($this->warehouse, 'shipping', 'S1', 'R1', 'B1');
    logisticsQuant($source, $item, '5');
    $context = ['stock_item_id' => $item->id, 'source_bin_code' => $source->barcode];

    $this->postJson(sprintf(SCAN_VERIFY, 'putaway'), ['scan' => SCAN_GTIN13, 'step' => 'source', 'quantity' => 5, 'context' => $context])
        ->assertOk()
        ->assertJsonPath('data.feedback.next_expected_scan', 'destination')
        ->assertJsonPath('data.data.suggestions.0.bin_id', $target->id);

    $destination = fn (string $scan) => $this->postJson(sprintf(SCAN_VERIFY, 'putaway'), ['scan' => $scan, 'step' => 'destination', 'quantity' => 5, 'context' => $context])->assertOk();
    $destination($shipping->barcode)->assertJsonPath('data.feedback.error_code', 'wrong_bin');
    $destination($source->barcode)->assertJsonPath('data.feedback.error_code', 'same_bin');
    $destination('NO-SUCH-BIN')->assertJsonPath('data.feedback.error_code', 'unknown_bin');
    $destination($target->barcode)->assertJsonPath('data.accepted', true);

    $this->postJson(sprintf(SCAN_COMMIT, 'putaway'), ['scan' => SCAN_GTIN13, 'quantity' => 5, 'device_uid' => 'TERM-01', 'client_event_uuid' => 'EV-PUT', 'context' => [...$context, 'destination_bin_code' => $target->barcode]])
        ->assertOk()
        ->assertJsonPath('data.result.feedback.code', 'putaway_done');

    expect(wmsOnHand($target, $item))->toBe('5.0000')
        ->and(wmsOnHand($source, $item))->toBe('0.0000');
});

test('packing opens a parcel with an SSCC, packs items, checks the weight and seals it', function (): void {
    $item = scanningItem('none', ['weight_kg' => 2, 'net_weight_kg' => 2]);
    $bin = logisticsBin($this->warehouse, 'shipping', bin: 'PACK');
    logisticsQuant($bin, $item, '10');
    $commit = fn (array $payload) => $this->postJson(sprintf(SCAN_COMMIT, 'packing'), ['device_uid' => 'TERM-01', ...$payload])->assertOk();

    $unit = $commit(['scan' => $bin->barcode, 'client_event_uuid' => 'EV-P1', 'context' => ['action' => 'open', 'bin_code' => $bin->barcode, 'container_type' => 'carton']])
        ->assertJsonPath('data.result.feedback.code', 'container_opened')
        ->json('data.result.data.load_unit');
    expect($unit['sscc'])->toHaveLength(18);

    $this->postJson(sprintf(SCAN_VERIFY, 'packing'), ['scan' => $unit['sscc'], 'step' => 'container'])->assertOk()->assertJsonPath('data.feedback.code', 'container_ok');
    $this->postJson(sprintf(SCAN_VERIFY, 'packing'), ['scan' => '(01)'.SCAN_GTIN14.'(37)99', 'step' => 'item', 'context' => ['load_unit_id' => $unit['id']]])->assertOk()->assertJsonPath('data.feedback.error_code', 'not_enough_stock');

    $commit(['scan' => '(01)'.SCAN_GTIN14.'(37)4', 'client_event_uuid' => 'EV-P2', 'context' => ['action' => 'pack', 'load_unit_id' => $unit['id']]])->assertJsonPath('data.result.feedback.code', 'packed');
    $this->postJson(sprintf(SCAN_VERIFY, 'packing'), ['scan' => $unit['sscc'], 'step' => 'weight', 'context' => ['load_unit_id' => $unit['id'], 'gross_weight_kg' => 60]])->assertOk()->assertJsonPath('data.feedback.error_code', 'weight_mismatch');
    $commit(['scan' => $unit['sscc'], 'client_event_uuid' => 'EV-P3', 'context' => ['action' => 'seal', 'load_unit_id' => $unit['id'], 'gross_weight_kg' => 8.5, 'seal_number' => 'SEAL-1']])
        ->assertJsonPath('data.result.data.ready_for_dispatch', true)
        ->assertJsonPath('data.result.data.load_unit.status', 'sealed');

    $this->postJson(sprintf(SCAN_VERIFY, 'packing'), ['scan' => '(01)'.SCAN_GTIN14, 'step' => 'item', 'context' => ['load_unit_id' => $unit['id']]])->assertOk()->assertJsonPath('data.feedback.error_code', 'container_closed');
});

test('an unknown workflow is a 404 and a commit needs a device and an event uuid', function (): void {
    $this->postJson('/api/v1/wms/scanning/workflows/teleport/verify', ['scan' => 'X'])->assertNotFound();
    $this->postJson(sprintf(SCAN_COMMIT, 'receiving'), ['scan' => 'X'])->assertStatus(422)->assertJsonValidationErrors(['device_uid', 'client_event_uuid']);
});
