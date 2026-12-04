<?php

declare(strict_types=1);

use App\Models\SalesOrder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Models\WmsPalletBuild;
use Modules\Wms\Models\WmsPalletBuildParcel;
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
    $this->station = $this->postJson('/api/v1/wms/packing/stations', ['warehouse_id' => $this->warehouse->id, 'code' => 'PACK-1', 'name' => 'Workbench 1', 'scale_mode' => 'manual'])->assertCreated()->json('data');
});

/**
 * An order of 10 cm cubes of 0.5 kg for a destination and carrier, picked, cartonized into BOX-S parcels (25 x 20 x 10) and
 * closed, so that its parcels are ready for a pallet.
 *
 * @return array{order: SalesOrder, session: array<string, mixed>}
 */
function palletOrder(string $postal, string $carrier, string $quantity = '4', bool $stackable = true, string $street = 'Via Roma 1', string $country = 'IT'): array
{
    ['product' => $product, 'item' => $item] = wmsProduct('PB-'.Str::upper(Str::random(8)));
    $item->update(['weight_kg' => '0.5']);
    wmsReceive(test()->pickFace, $item, (string) ((int) $quantity + 5));
    $order = wmsSalesOrder([[$product, $quantity]]);
    $order->forceFill(['shipping_address' => json_encode(['country' => $country, 'postal_code' => $postal, 'street' => $street], JSON_THROW_ON_ERROR), 'shipping_method' => $carrier])->save();
    test()->putJson("/api/v1/wms/packing/item-profiles/{$item->id}", ['length_cm' => 10, 'width_cm' => 10, 'height_cm' => 10, 'is_stackable' => $stackable])->assertOk();

    $wave = pkWave([$order]);
    test()->postJson("/api/v1/wms/picking/waves/{$wave['id']}/release")->assertOk();

    foreach (pkLines($wave) as $line) {
        test()->postJson("/api/v1/wms/picking/task-lines/{$line['id']}/confirm")->assertOk();
    }

    $session = test()->postJson('/api/v1/wms/packing/scan', ['station_id' => test()->station['id'], 'barcode' => $wave['orders'][0]['tote_barcode']])->assertOk()->json('data');
    test()->postJson("/api/v1/wms/packing/sessions/{$session['id']}/cartonize", ['apply' => true, 'carton_codes' => ['BOX-S']])->assertOk();
    test()->postJson("/api/v1/wms/packing/sessions/{$session['id']}/close")->assertOk();

    return ['order' => $order, 'session' => $session];
}

/**
 * @param  array<string, mixed>  $extra
 */
function palletPlan(array $extra = []): TestResponse
{
    return test()->postJson('/api/v1/wms/pallet-builds/plan', ['warehouse_id' => test()->warehouse->id, ...$extra]);
}

test('the parcels of several orders for the same destination and carrier share a pallet, other ones do not', function (): void {
    $a = palletOrder('20100', 'DHL', '4');
    $b = palletOrder('20100', 'DHL', '2');
    palletOrder('20100', 'UPS');
    palletOrder('6900', 'DHL', country: 'CH');

    $plan = palletPlan()->assertOk()->assertJsonPath('data.summary.groups', 3)->assertJsonPath('data.summary.pallets', 3)->assertJsonPath('data.summary.parcels', 4)->assertJsonPath('data.summary.orders', 4)->json('data');
    $shared = collect($plan['groups'])->first(static fn (array $group): bool => $group['destination_key'] === 'IT-20100' && $group['carrier'] === 'DHL');

    expect($shared['parcels_count'])->toBe(2)
        ->and($shared['pallets'])->toHaveCount(1)
        ->and(array_column($shared['orders'], 'order_number'))->toEqualCanonicalizing([$a['order']->order_number, $b['order']->order_number])
        ->and($shared['pallets'][0]['orders_count'])->toBe(2)
        ->and($shared['pallets'][0]['parcels_weight_kg'])->toBe('3.300')
        ->and($shared['pallets'][0]['gross_weight_kg'])->toBe('28.300')
        ->and($shared['pallets'][0]['stack_height_cm'])->toBe('10.00')
        ->and($shared['unplaced'])->toBe([])
        ->and(WmsPalletBuild::query()->count())->toBe(0);
});

test('a plan is narrowed by carrier and orders and refuses nonsense', function (): void {
    $a = palletOrder('20100', 'DHL');
    palletOrder('20100', 'UPS');

    palletPlan(['carrier' => 'dhl'])->assertOk()->assertJsonPath('data.summary.parcels', 1);
    palletPlan(['sales_order_ids' => [$a['order']->id]])->assertOk()->assertJsonPath('data.summary.orders', 1);
    palletPlan(['destination_keys' => ['IT-99999']])->assertOk()->assertJsonPath('data.summary.pallets', 0);

    palletPlan(['container_type' => 'carton'])->assertUnprocessable()->assertJsonValidationErrors(['container_type']);
    palletPlan(['max_weight_kg' => 0])->assertUnprocessable()->assertJsonValidationErrors(['max_weight_kg']);
    $this->postJson('/api/v1/wms/pallet-builds/plan', [])->assertUnprocessable()->assertJsonValidationErrors(['warehouse_id']);
    $this->postJson('/api/v1/wms/pallet-builds/plan', ['warehouse_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors(['warehouse_id']);
});

test('the same postal code is one destination, unless the plan groups by the whole address', function (): void {
    palletOrder('20100', 'DHL', street: 'Via Roma 1');
    palletOrder('20100', 'DHL', street: 'Via Milano 9');

    palletPlan()->assertOk()->assertJsonPath('data.summary.groups', 1);
    palletPlan(['group_by' => 'address'])->assertOk()->assertJsonPath('data.summary.groups', 2);
});

test('the weight limit of the pallet leaves a heavy parcel unplaced with its reason', function (): void {
    palletOrder('20100', 'DHL', '4');
    palletOrder('20100', 'DHL', '2');

    // A pallet of 25 kg takes 2 kg more at most: the 2.15 kg parcel does not fit, the 1.15 kg one does.
    $plan = palletPlan(['max_weight_kg' => 27])->assertOk()->assertJsonPath('data.summary.pallets', 1)->assertJsonPath('data.summary.unplaced', 1)->json('data');

    expect($plan['groups'][0]['unplaced'][0]['reason'])->toBe('weight');
});

test('a parcel with an item that must not be stacked on keeps the top layer of its pallet', function (): void {
    palletOrder('20100', 'DHL', '4', true);
    palletOrder('20100', 'DHL', '4', false);

    $pallet = palletPlan()->assertOk()->assertJsonPath('data.summary.pallets', 1)->json('data.groups.0.pallets.0');

    expect($pallet['is_capped'])->toBeTrue()->and($pallet['parcels_count'])->toBe(2);
});

test('building the pallets creates load units, pins the parcels and never palletizes a parcel twice', function (): void {
    palletOrder('20100', 'DHL', '4');
    palletOrder('20100', 'DHL', '2');
    palletOrder('20100', 'UPS');

    $builds = $this->postJson('/api/v1/wms/pallet-builds', ['warehouse_id' => $this->warehouse->id, 'carrier' => 'DHL', 'bin_id' => $this->staging->id])->assertCreated()->assertJsonCount(1, 'data')->json('data');
    $build = $builds[0];

    expect($build['status'])->toBe('built')
        ->and($build['parcels_count'])->toBe(2)
        ->and($build['orders_count'])->toBe(2)
        ->and($build['gross_weight_kg'])->toBe('28.300')
        ->and($build['container_type'])->toBe('euro_pallet')
        ->and($build['lpn'])->toStartWith('LPN-')
        ->and(Gs1::isValidSscc((string) $build['sscc']))->toBeTrue()
        ->and($build['parcels'])->toHaveCount(2)
        ->and(array_column($build['parcels'], 'layer_number'))->toBe([1, 1])
        ->and(WmsLoadUnit::query()->findOrFail($build['load_unit_id'])->status)->toBe('open')
        ->and(WmsPalletBuildParcel::query()->count())->toBe(2);

    // Only the UPS parcel is still free.
    palletPlan()->assertOk()->assertJsonPath('data.summary.parcels', 1);
    $this->postJson('/api/v1/wms/pallet-builds', ['warehouse_id' => $this->warehouse->id, 'carrier' => 'DHL'])->assertUnprocessable();

    $this->getJson('/api/v1/wms/pallet-builds?status=built')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson("/api/v1/wms/pallet-builds/{$build['id']}")->assertOk()->assertJsonCount(2, 'data.parcels')->assertJsonPath('data.parcels.0.layer_number', 1);
    $this->getJson('/api/v1/wms/pallet-builds?search=dhl')->assertOk()->assertJsonCount(1, 'data');
});

test('a dissolved pallet gives its parcels back and removes its load unit', function (): void {
    palletOrder('20100', 'DHL');
    $build = $this->postJson('/api/v1/wms/pallet-builds', ['warehouse_id' => $this->warehouse->id])->assertCreated()->json('data.0');

    $this->postJson("/api/v1/wms/pallet-builds/{$build['id']}/dissolve")->assertOk()->assertJsonPath('data.status', 'dissolved');
    expect(WmsLoadUnit::query()->whereKey($build['load_unit_id'])->exists())->toBeFalse()
        ->and(WmsPalletBuildParcel::query()->count())->toBe(0);

    $this->postJson("/api/v1/wms/pallet-builds/{$build['id']}/dissolve")->assertUnprocessable();
    palletPlan()->assertOk()->assertJsonPath('data.summary.parcels', 1);
});

test('a pallet whose load unit is already staged cannot be dissolved', function (): void {
    palletOrder('20100', 'DHL');
    $build = $this->postJson('/api/v1/wms/pallet-builds', ['warehouse_id' => $this->warehouse->id])->assertCreated()->json('data.0');
    WmsLoadUnit::query()->whereKey($build['load_unit_id'])->update(['status' => 'staged']);

    $this->postJson("/api/v1/wms/pallet-builds/{$build['id']}/dissolve")->assertUnprocessable();
    expect(WmsPalletBuild::query()->findOrFail($build['id'])->status)->toBe('built');
});

test('another company sees no parcels, no pallets and cannot dissolve one', function (): void {
    palletOrder('20100', 'DHL');
    $build = $this->postJson('/api/v1/wms/pallet-builds', ['warehouse_id' => $this->warehouse->id])->assertCreated()->json('data.0');

    $other = wmsInOtherTenant(static fn ($tenant) => $tenant);
    logisticsUser($other);
    $foreign = logisticsWarehouse(['is_primary' => false]);

    $this->postJson('/api/v1/wms/pallet-builds/plan', ['warehouse_id' => $this->warehouse->id])->assertUnprocessable()->assertJsonValidationErrors(['warehouse_id']);
    $this->postJson('/api/v1/wms/pallet-builds/plan', ['warehouse_id' => $foreign->id])->assertOk()->assertJsonPath('data.summary.parcels', 0);
    $this->getJson("/api/v1/wms/pallet-builds/{$build['id']}")->assertNotFound();
    $this->postJson("/api/v1/wms/pallet-builds/{$build['id']}/dissolve")->assertNotFound();
    $this->getJson('/api/v1/wms/pallet-builds')->assertOk()->assertJsonCount(0, 'data');
});
