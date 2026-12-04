<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\StockItem;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Models\WmsCartonType;
use Modules\Wms\Models\WmsItemLogisticsProfile;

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
    $this->station = $this->postJson('/api/v1/wms/packing/stations', ['warehouse_id' => $this->warehouse->id, 'code' => 'PACK-1', 'name' => 'Workbench 1', 'scale_mode' => 'manual'])->assertCreated()->json('data');
});

/**
 * An order of one product, picked in full and opened at the packing workbench; the item gets the dimensions when given.
 *
 * @return array{session: array<string, mixed>, item: StockItem}
 */
function cartonSession(string $sku, string $quantity, ?string $dims = '10x10x10', string $weight = '0.5'): array
{
    ['product' => $product, 'item' => $item] = wmsProduct($sku);
    $item->update(['weight_kg' => $weight]);
    wmsReceive(test()->pickFace, $item, (string) ((int) $quantity + 5));
    $wave = pkWave([wmsSalesOrder([[$product, $quantity]])]);
    test()->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();

    foreach (pkLines($wave) as $line) {
        test()->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertOk();
    }

    if ($dims !== null) {
        [$length, $width, $height] = explode('x', $dims);
        test()->putJson("/api/v1/wms/packing/item-profiles/{$item->id}", ['length_cm' => $length, 'width_cm' => $width, 'height_cm' => $height])->assertOk();
    }

    $session = test()->postJson('/api/v1/wms/packing/scan', ['station_id' => test()->station['id'], 'barcode' => $wave['orders'][0]['tote_barcode']])->assertOk()->json('data');

    return ['session' => $session, 'item' => $item];
}

test('a carton type is created, validated, listed, changed and deleted', function (): void {
    $payload = ['code' => 'CRATE-1', 'name' => 'Wooden crate', 'length_cm' => 80, 'width_cm' => 60, 'height_cm' => 50, 'tare_weight_kg' => 4.5, 'max_weight_kg' => 40, 'unit_cost' => 3.2];

    $id = $this->postJson('/api/v1/wms/packing/carton-types', $payload)->assertCreated()
        ->assertJsonPath('data.code', 'CRATE-1')->assertJsonPath('data.length_cm', '80.00')->assertJsonPath('data.tare_weight_kg', '4.500')->assertJsonPath('data.is_active', true)->json('data.id');

    $this->postJson('/api/v1/wms/packing/carton-types', $payload)->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson('/api/v1/wms/packing/carton-types', [...$payload, 'code' => 'BAD CODE'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson('/api/v1/wms/packing/carton-types', [...$payload, 'code' => 'CRATE-2', 'length_cm' => 0])->assertUnprocessable()->assertJsonValidationErrors(['length_cm']);
    $this->postJson('/api/v1/wms/packing/carton-types', [...$payload, 'code' => 'CRATE-2', 'max_weight_kg' => 4])->assertUnprocessable()->assertJsonValidationErrors(['max_weight_kg']);

    $this->putJson("/api/v1/wms/packing/carton-types/{$id}", ['max_weight_kg' => 4])->assertUnprocessable()->assertJsonValidationErrors(['max_weight_kg']);
    $this->putJson("/api/v1/wms/packing/carton-types/{$id}", ['name' => 'Big crate', 'is_active' => false])->assertOk()->assertJsonPath('data.name', 'Big crate')->assertJsonPath('data.is_active', false);

    $this->getJson('/api/v1/wms/packing/carton-types?search=big')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/wms/packing/carton-types?is_active=1')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson("/api/v1/wms/packing/carton-types/{$id}")->assertOk()->assertJsonPath('data.code', 'CRATE-1');

    $this->deleteJson("/api/v1/wms/packing/carton-types/{$id}")->assertNoContent();
    expect(WmsCartonType::query()->count())->toBe(0);
});

test('the carton types of another company are invisible and cannot be changed', function (): void {
    $id = $this->postJson('/api/v1/wms/packing/carton-types', ['code' => 'MINE', 'name' => 'Mine', 'length_cm' => 10, 'width_cm' => 10, 'height_cm' => 10, 'tare_weight_kg' => 0.1])->assertCreated()->json('data.id');

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);

    $this->getJson("/api/v1/wms/packing/carton-types/{$id}")->assertNotFound();
    $this->putJson("/api/v1/wms/packing/carton-types/{$id}", ['name' => 'Stolen'])->assertNotFound();
    $this->deleteJson("/api/v1/wms/packing/carton-types/{$id}")->assertNotFound();
    $this->getJson('/api/v1/wms/packing/carton-types')->assertOk()->assertJsonCount(0, 'data');
    // The same code is free in the other company.
    $this->postJson('/api/v1/wms/packing/carton-types', ['code' => 'MINE', 'name' => 'Theirs', 'length_cm' => 10, 'width_cm' => 10, 'height_cm' => 10, 'tare_weight_kg' => 0.1])->assertCreated();
});

test('the dimensions and stackability of an item are kept in its logistic profile', function (): void {
    ['item' => $item] = wmsProduct('CT-PROFILE');
    $path = "/api/v1/wms/packing/item-profiles/{$item->id}";

    $this->putJson($path, ['length_cm' => 10, 'width_cm' => 5])->assertUnprocessable()->assertJsonValidationErrors(['length_cm']);
    $this->putJson($path, ['length_cm' => 0, 'width_cm' => 5, 'height_cm' => 5])->assertUnprocessable()->assertJsonValidationErrors(['length_cm']);

    $this->getJson('/api/v1/wms/packing/item-profiles?missing=1')->assertOk()->assertJsonPath('data.0.sku', 'CT-PROFILE')->assertJsonPath('data.0.has_dimensions', false);

    $this->putJson($path, ['length_cm' => 30, 'width_cm' => 20, 'height_cm' => 10, 'is_stackable' => false])->assertOk()
        ->assertJsonPath('data.length_cm', '30.00')->assertJsonPath('data.is_stackable', false)->assertJsonPath('data.has_dimensions', true);
    $this->putJson($path, ['length_cm' => 31, 'width_cm' => 20, 'height_cm' => 10])->assertOk()->assertJsonPath('data.length_cm', '31.00')->assertJsonPath('data.is_stackable', true);
    expect(WmsItemLogisticsProfile::query()->where('stock_item_id', $item->id)->count())->toBe(1);

    $this->getJson('/api/v1/wms/packing/item-profiles?missing=1&search=CT-PROFILE')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/wms/packing/item-profiles?search=ct-profile')->assertOk()->assertJsonCount(1, 'data');

    $this->deleteJson($path)->assertNoContent();
    expect(WmsItemLogisticsProfile::query()->count())->toBe(0);
});

test('the profile of an item of another company cannot be read or written', function (): void {
    ['item' => $item] = wmsProduct('CT-FOREIGN');

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);

    $this->putJson("/api/v1/wms/packing/item-profiles/{$item->id}", ['length_cm' => 1, 'width_cm' => 1, 'height_cm' => 1])->assertNotFound();
    $this->deleteJson("/api/v1/wms/packing/item-profiles/{$item->id}")->assertNotFound();
    $this->getJson('/api/v1/wms/packing/item-profiles')->assertOk()->assertJsonCount(0, 'data');
});

test('the cartonization proposes the parcels of a session and creates them on request', function (): void {
    ['session' => $session] = cartonSession('CT-AUTO', '6');
    $path = "/api/v1/wms/packing/sessions/{$session['id']}/cartonize";

    // BOX-S (25 x 20 x 10) takes four of these 10 cm cubes: 4 + 2.
    $preview = $this->postJson($path, ['carton_codes' => ['BOX-S']])->assertOk()
        ->assertJsonPath('data.applied', false)->assertJsonPath('data.plan.summary.parcel_count', 2)->assertJsonPath('data.plan.unpackable', [])->json('data');
    expect(array_column($preview['plan']['parcels'], 'gross_weight_kg'))->toBe(['2.150', '1.150'])
        ->and(array_column($preview['plan']['parcels'], 'carton_code'))->toBe(['BOX-S', 'BOX-S'])
        ->and($preview['parcels'])->toBe([])
        ->and(ShipmentParcel::query()->count())->toBe(0);

    $applied = $this->postJson($path, ['apply' => true, 'carton_codes' => ['BOX-S']])->assertOk()->assertJsonPath('data.applied', true)->assertJsonCount(2, 'data.parcels')->json('data');
    expect(array_column($applied['parcels'], 'theoretical_weight_kg'))->toBe(['2.150', '1.150'])
        ->and(array_column($applied['parcels'], 'packaging_type_code'))->toBe(['BOX-S', 'BOX-S'])
        ->and($applied['parcels'][0]['items'][0]['quantity'])->toBe('4.0000')
        ->and(ShipmentParcel::query()->count())->toBe(2);
    $this->getJson("/api/v1/wms/packing/sessions/{$session['id']}")->assertOk()->assertJsonPath('data.lines.0.remaining', '0.0000')->assertJsonCount(2, 'data.parcels');

    // Everything is packed already; replacing the open parcels packs the same content again.
    $this->postJson($path, ['apply' => true])->assertUnprocessable();
    $this->postJson($path, ['apply' => true, 'replace_open' => true, 'carton_codes' => ['BOX-S']])->assertOk()->assertJsonCount(2, 'data.parcels');
    expect(ShipmentParcel::query()->count())->toBe(2);

    // The cartonized parcels close the order like any other.
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertOk()->assertJsonPath('data.session.status', 'closed')->assertJsonPath('data.packing_list.parcel_count', 2);
    $this->postJson($path)->assertUnprocessable();
});

test('the preview of the cartonization changes nothing, even when it replaces the open parcels', function (): void {
    ['session' => $session] = cartonSession('CT-PREVIEW', '3');
    $path = "/api/v1/wms/packing/sessions/{$session['id']}/cartonize";
    $this->postJson($path, ['apply' => true, 'carton_codes' => ['BOX-S']])->assertOk()->assertJsonCount(1, 'data.parcels');
    $before = ShipmentParcel::query()->pluck('id')->all();

    $this->postJson($path, ['replace_open' => true, 'carton_codes' => ['BOX-S']])->assertOk()->assertJsonPath('data.applied', false)->assertJsonPath('data.plan.summary.parcel_count', 1);

    expect(ShipmentParcel::query()->pluck('id')->all())->toBe($before);
});

test('an item without dimensions is reported and an item with a catalogue volume is taken as a cube', function (): void {
    ['session' => $ghost] = cartonSession('CT-GHOST', '2', null);
    $this->postJson("/api/v1/wms/packing/sessions/{$ghost['id']}/cartonize")->assertOk()
        ->assertJsonPath('data.plan.missing_dimensions.0', 'CT-GHOST')->assertJsonPath('data.plan.summary.parcel_count', 1);

    ['session' => $cube, 'item' => $item] = cartonSession('CT-CUBE', '2', null);
    $item->update(['volume_m3' => '0.001']);
    $this->postJson("/api/v1/wms/packing/sessions/{$cube['id']}/cartonize")->assertOk()
        ->assertJsonPath('data.plan.missing_dimensions', [])->assertJsonPath('data.plan.parcels.0.content_volume_cm3', '2000.00');
});

test('an item that fits no carton is listed as unpackable and the rest is still proposed', function (): void {
    ['session' => $session] = cartonSession('CT-HUGE', '1', '300x200x100');

    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/cartonize", ['apply' => true])->assertOk()
        ->assertJsonPath('data.plan.unpackable.0.sku', 'CT-HUGE')->assertJsonPath('data.plan.unpackable.0.reason', 'dimensions')->assertJsonCount(0, 'data.parcels');
    expect(ShipmentParcel::query()->count())->toBe(0);
});

test('a carton type of the company wins over the default of the same code and an inactive one is not offered', function (): void {
    $this->postJson('/api/v1/wms/packing/carton-types', ['code' => 'BOX-S', 'name' => 'Own small box', 'length_cm' => 30, 'width_cm' => 20, 'height_cm' => 10, 'tare_weight_kg' => 0.2])->assertCreated();
    $crate = $this->postJson('/api/v1/wms/packing/carton-types', ['code' => 'CRATE', 'name' => 'Crate', 'length_cm' => 90, 'width_cm' => 60, 'height_cm' => 60, 'tare_weight_kg' => 3, 'is_active' => false])->assertCreated()->json('data');
    ['session' => $session] = cartonSession('CT-MASTER', '2');

    $types = collect($this->getJson("/api/v1/wms/packing/sessions/{$session['id']}")->assertOk()->json('data.packaging_types'))->keyBy('code');
    expect($types['BOX-S']['source'])->toBe('master')->and($types['BOX-S']['length_cm'])->toBe(30.0)->and($types->has('CRATE'))->toBeFalse()->and($types->has('BOX-M'))->toBeTrue();

    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels", ['packaging_type_code' => 'BOX-S'])->assertCreated()
        ->assertJsonPath('data.length_cm', '30.00')->assertJsonPath('data.theoretical_weight_kg', '0.200');
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels", ['packaging_type_code' => 'CRATE'])->assertUnprocessable()->assertJsonValidationErrors(['packaging_type_code']);
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/cartonize", ['carton_codes' => ['CRATE']])->assertUnprocessable()->assertJsonValidationErrors(['carton_codes.0']);

    $this->putJson("/api/v1/wms/packing/carton-types/{$crate['id']}", ['is_active' => true])->assertOk();
    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/parcels", ['packaging_type_code' => 'CRATE'])->assertCreated();
});

test('the cartonization of a session of another company is refused', function (): void {
    ['session' => $session] = cartonSession('CT-OTHER', '2');

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);

    $this->postJson("/api/v1/wms/packing/sessions/{$session['id']}/cartonize")->assertNotFound();
});
