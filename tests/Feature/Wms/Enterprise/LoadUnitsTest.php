<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Picking\Support\Gs1;

uses(RefreshDatabase::class);

require_once __DIR__.'/enterprise_fixtures.php';

beforeEach(fn () => enterpriseSetUp());

afterEach(fn () => app(TenantContext::class)->clear());

test('a load unit gets a valid SSCC-18 with the load unit extension digit and a sequential LPN', function (): void {
    $bin = enterpriseBin();
    $first = enterpriseUnit($bin);
    $second = enterpriseUnit($bin, 'carton');

    expect(Gs1::isValidSscc($first['sscc']))->toBeTrue()
        ->and($first['sscc'][0])->toBe('3')
        ->and($first['sscc'])->not->toBe($second['sscc'])
        ->and($first['lpn'])->toBe('LPN-000001')
        ->and($second['lpn'])->toBe('LPN-000002')
        ->and($first['tare_weight_kg'])->toBe('25.000')
        ->and($second['tare_weight_kg'])->toBe('0.200')
        ->and($first['status'])->toBe('created');
});

test('load units are isolated by tenant', function (): void {
    $unit = enterpriseUnit(enterpriseBin());

    $this->getJson('/api/v1/wms/load-units?search='.$unit['sscc'])->assertOk()->assertJsonCount(1, 'data');

    // The company is resolved from the signed-in user and the tenant header of each request: sign in to another company.
    $other = Tenant::create(['name' => 'Altra Logistica', 'legal_name' => 'Altra Logistica SA', 'country' => 'IT', 'default_currency' => 'EUR']);
    $stranger = User::create(['name' => 'Stranger', 'email' => Str::random(10).'@wms-enterprise.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $stranger->tenants()->attach($other->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($other);
    Sanctum::actingAs($stranger);
    $this->withHeaders(['X-Tenant-Id' => (string) $other->id]);

    $this->getJson('/api/v1/wms/load-units')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/wms/load-units/'.$unit['id'])->assertNotFound();
});

test('packing needs stock in the bin that is not packed elsewhere, and rolls the weights up', function (): void {
    $bin = enterpriseBin();
    $item = enterpriseItem();
    wmsReceive($bin, $item, '10');
    $unit = enterpriseUnit($bin);

    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '6'])
        ->assertOk()
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.metrics.net_weight_kg', '12.000')
        ->assertJsonPath('data.metrics.gross_weight_kg', '37.000');

    $other = enterpriseUnit($bin);
    $this->postJson("/api/v1/wms/load-units/{$other['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '5'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$other['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '4'])->assertOk();

    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/unpack", ['stock_item_id' => $item->id, 'quantity' => '7'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/unpack", ['stock_item_id' => $item->id, 'quantity' => '6'])->assertOk()->assertJsonPath('data.metrics.item_lines', 0);
});

test('a pallet holds cartons: the nesting rolls their weight up and refuses loops and non carriers', function (): void {
    $bin = enterpriseBin();
    $item = enterpriseItem();
    wmsReceive($bin, $item, '10');
    $pallet = enterpriseUnit($bin);
    $carton = enterpriseUnit($bin, 'carton');
    $this->postJson("/api/v1/wms/load-units/{$carton['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '10'])->assertOk();

    $this->postJson("/api/v1/wms/load-units/{$carton['id']}/nest", ['target_load_unit_id' => $pallet['id']])->assertOk()->assertJsonPath('data.parent_load_unit_id', $pallet['id']);
    $this->getJson("/api/v1/wms/load-units/{$pallet['id']}")->assertJsonPath('data.metrics.gross_weight_kg', '45.200')->assertJsonPath('data.metrics.units', 2);
    $this->getJson("/api/v1/wms/load-units/{$pallet['id']}/tree")->assertOk()->assertJsonPath('data.children.0.lpn', $carton['lpn'])->assertJsonPath('data.children.0.items.0.quantity', '10.0000');

    $this->postJson("/api/v1/wms/load-units/{$pallet['id']}/nest", ['target_load_unit_id' => $carton['id']])->assertUnprocessable();
    $tote = enterpriseUnit($bin, 'tote');
    $this->postJson("/api/v1/wms/load-units/{$tote['id']}/nest", ['target_load_unit_id' => $carton['id']])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$carton['id']}/unnest")->assertOk()->assertJsonPath('data.parent_load_unit_id', null);
});

test('moving a unit posts one ledger movement per content line, nested units included, atomically', function (): void {
    $source = enterpriseBin();
    $destination = enterpriseBin();
    $item = enterpriseItem();
    wmsReceive($source, $item, '10');
    $pallet = enterpriseUnit($source);
    $carton = enterpriseUnit($source, 'carton');
    $this->postJson("/api/v1/wms/load-units/{$carton['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '10'])->assertOk();
    $this->postJson("/api/v1/wms/load-units/{$carton['id']}/nest", ['target_load_unit_id' => $pallet['id']])->assertOk();

    $this->postJson("/api/v1/wms/load-units/{$pallet['id']}/move", ['destination_bin_id' => $destination->id, 'scanned_source_barcode' => 'WRONG'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$carton['id']}/move", ['destination_bin_id' => $destination->id])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$pallet['id']}/move", ['destination_bin_id' => $destination->id, 'scanned_source_barcode' => $source->barcode])->assertOk()->assertJsonPath('data.bin_id', $destination->id);

    expect(wmsOnHand($source, $item))->toBe('0.0000')
        ->and(wmsOnHand($destination, $item))->toBe('10.0000')
        ->and(DB::table('stock_movements')->where('origin_document_type', 'wms_load_unit')->where('origin_document_id', $pallet['id'])->count())->toBe(1)
        ->and(WmsLoadUnit::query()->findOrFail($carton['id'])->bin_id)->toBe($destination->id);
});

test('a bin refuses a unit that breaks its limits: lock, hazmat, weight, footprint, handling units', function (): void {
    $source = enterpriseBin();
    $unit = enterpriseUnit($source, 'euro_pallet', ['is_hazmat' => true]);

    $locked = enterpriseBin(['is_locked' => true]);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $locked->id])->assertUnprocessable();

    $noHazmat = enterpriseBin(['is_hazmat_allowed' => false]);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $noHazmat->id])->assertUnprocessable();

    $light = enterpriseBin(['is_hazmat_allowed' => true, 'max_weight_kg' => 10]);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $light->id])->assertUnprocessable();

    $small = enterpriseBin(['is_hazmat_allowed' => true, 'length_cm' => 60, 'width_cm' => 40]);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $small->id])->assertUnprocessable();

    $single = enterpriseBin(['is_hazmat_allowed' => true, 'max_handling_units' => 1]);
    enterpriseUnit($single);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $single->id])->assertUnprocessable();

    $fits = enterpriseBin(['is_hazmat_allowed' => true, 'max_weight_kg' => 500, 'length_cm' => 130, 'width_cm' => 100, 'height_cm' => 200]);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $fits->id])->assertOk();
});

test('moving a unit to a staging bin stages it', function (): void {
    $source = enterpriseBin();
    $staging = enterpriseBin([], 'shipping');
    $unit = enterpriseUnit($source);

    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $staging->id])->assertOk()->assertJsonPath('data.status', 'staged');
});

test('splitting moves content to a new unit and merging brings it back', function (): void {
    $bin = enterpriseBin();
    $item = enterpriseItem();
    wmsReceive($bin, $item, '10');
    $unit = enterpriseUnit($bin);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '10'])->assertOk();

    $new = $this->postJson("/api/v1/wms/load-units/{$unit['id']}/split", ['container_type' => 'carton', 'lines' => [['stock_item_id' => $item->id, 'quantity' => '4']]])
        ->assertCreated()
        ->assertJsonPath('data.metrics.quantity', '4.0000')
        ->json('data');
    $this->getJson("/api/v1/wms/load-units/{$unit['id']}")->assertJsonPath('data.metrics.quantity', '6.0000');

    $this->postJson("/api/v1/wms/load-units/{$new['id']}/merge", ['target_load_unit_id' => $unit['id']])->assertOk()->assertJsonPath('data.metrics.quantity', '10.0000');
    expect(WmsLoadUnit::query()->findOrFail($new['id'])->status)->toBe('consumed');
});

test('a unit is sealed only with content and reopened; an empty unit is deletable', function (): void {
    $bin = enterpriseBin();
    $item = enterpriseItem();
    wmsReceive($bin, $item, '3');
    $unit = enterpriseUnit($bin);

    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/seal", ['seal_number' => 'S-1'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '3'])->assertOk();
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/seal", ['seal_number' => 'S-1'])->assertOk()->assertJsonPath('data.status', 'sealed')->assertJsonPath('data.seal_number', 'S-1');
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '1'])->assertUnprocessable();
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/reopen")->assertOk()->assertJsonPath('data.status', 'open');
    $this->deleteJson("/api/v1/wms/load-units/{$unit['id']}")->assertUnprocessable();

    $empty = enterpriseUnit($bin);
    $this->deleteJson("/api/v1/wms/load-units/{$empty['id']}")->assertNoContent();
});

test('the pallet label carries the SSCC as a GS1-128 barcode in ZPL and HTML', function (): void {
    $unit = enterpriseUnit(enterpriseBin());

    $zpl = $this->get("/api/v1/wms/load-units/{$unit['id']}/label")->assertOk()->getContent();
    expect($zpl)->toContain('^XA')->toContain('>;>800'.$unit['sscc'])->toContain($unit['lpn']);

    $this->getJson("/api/v1/wms/load-units/{$unit['id']}/label?format=html")->assertOk()->assertJsonPath('data.payload.sscc', $unit['sscc']);
});

test('directed putaway keeps the bins that can take the unit and explains the score', function (): void {
    $receiving = enterpriseBin([], 'receiving');
    $item = enterpriseItem(['abc_class' => 'A']);
    wmsReceive($receiving, $item, '5');
    $good = enterpriseBin(['abc_velocity_class' => 'A', 'max_weight_kg' => 1000, 'coord_x' => 1, 'coord_y' => 1]);
    $tooLight = enterpriseBin(['abc_velocity_class' => 'A', 'max_weight_kg' => 5]);
    $locked = enterpriseBin(['is_locked' => true]);
    $unit = enterpriseUnit($receiving);
    $this->postJson("/api/v1/wms/load-units/{$unit['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => '5'])->assertOk();

    $response = $this->getJson("/api/v1/wms/load-units/{$unit['id']}/putaway-suggestions")->assertOk();
    $ids = array_column($response->json('data'), 'bin_id');

    expect($ids)->not->toContain($tooLight->id)->not->toContain($locked->id)->not->toContain($receiving->id);

    foreach ($response->json('data') as $suggestion) {
        expect(array_keys($suggestion['breakdown']))->toBe(['velocity', 'capacity', 'consolidation', 'distance'])
            ->and($suggestion['score'])->toBeGreaterThanOrEqual(0.0)->toBeLessThanOrEqual(100.0);
    }

    if (in_array($good->id, $ids, true)) {
        $row = collect($response->json('data'))->firstWhere('bin_id', $good->id);
        expect($row['breakdown']['velocity'])->toEqual(30.0);
    }
});

test('an empty unit has nothing to put away', function (): void {
    $unit = enterpriseUnit(enterpriseBin());

    $this->getJson("/api/v1/wms/load-units/{$unit['id']}/putaway-suggestions")->assertUnprocessable();
});
