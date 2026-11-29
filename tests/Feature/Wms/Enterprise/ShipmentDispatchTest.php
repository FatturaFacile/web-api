<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;

uses(RefreshDatabase::class);

require_once __DIR__.'/enterprise_fixtures.php';

beforeEach(fn () => enterpriseSetUp());

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * A staged pallet of ten units of a 2 kg item, ready to ship.
 *
 * @return array{unit: array<string, mixed>, item: StockItem, bin: WarehouseBin}
 */
function stagedPallet(?string $quantity = '10'): array
{
    $storage = enterpriseBin();
    $staging = enterpriseBin([], 'shipping');
    $item = enterpriseItem();
    wmsReceive($storage, $item, $quantity);
    $unit = enterpriseUnit($storage, 'euro_pallet', ['height_cm' => 100]);
    test()->postJson("/api/v1/wms/load-units/{$unit['id']}/pack", ['stock_item_id' => $item->id, 'quantity' => $quantity])->assertOk();
    test()->postJson("/api/v1/wms/load-units/{$unit['id']}/move", ['destination_bin_id' => $staging->id])->assertOk()->assertJsonPath('data.status', 'staged');

    return ['unit' => $unit, 'item' => $item, 'bin' => $staging];
}

/**
 * @return array<string, mixed>
 */
function shipmentPayload(string $serviceId, array $unitIds, array $extra = []): array
{
    return [
        'warehouse_id' => test()->warehouse->id,
        'carrier_service_id' => $serviceId,
        'load_unit_ids' => $unitIds,
        'recipient' => ['name' => 'Rossi SA', 'address' => 'Via Nassa 1', 'postal_code' => '6900', 'city' => 'Lugano'],
        'destination_country' => 'ch',
        'rate_zone' => 'CH',
        ...$extra,
    ];
}

test('a carrier service stores its cut-off, volumetric divisor and rate card and is not deletable once used', function (): void {
    $service = enterpriseService(enterpriseCarrier(), ['tracking_url_template' => 'https://track.example/{tracking_number}']);

    expect($service['cutoff_time'])->toBe('17:00')
        ->and($service['volumetric_divisor'])->toBe(5000)
        ->and($service['rate_card'])->toHaveCount(2);

    $this->putJson("/api/v1/wms/carrier-services/{$service['id']}", ['name' => 'PostPac Economy', 'code' => $service['code'], 'volumetric_divisor' => 6000, 'currency' => 'CHF'])->assertOk()->assertJsonPath('data.volumetric_divisor', 6000);

    $staged = stagedPallet();
    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->assertCreated();
    $this->deleteJson("/api/v1/wms/carrier-services/{$service['id']}")->assertUnprocessable();
});

test('a shipment charges the higher of real and volumetric weight and prices it from the rate card', function (): void {
    $service = enterpriseService(enterpriseCarrier());
    $staged = stagedPallet();

    // 10 x 2 kg + 25 kg tare = 45 kg real; 120 x 80 x 100 cm = 960000 cm3 / 5000 = 192 kg volumetric.
    $response = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))
        ->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.pallets_count', 1)
        ->assertJsonPath('data.parcels_count', 0)
        ->assertJsonPath('data.gross_weight_kg', '45.000')
        ->assertJsonPath('data.volumetric_weight_kg', '192.000')
        ->assertJsonPath('data.chargeable_weight_kg', '192.000')
        ->assertJsonPath('data.estimated_cost', '80.00')
        ->assertJsonPath('data.destination_country', 'CH')
        ->assertJsonPath('data.waybill_data.cross_border', false);

    expect($response->json('data.shipment_number'))->toStartWith('SHP-')
        ->and($response->json('data.waybill_data.goods.0.sscc'))->toBe($staged['unit']['sscc']);
});

test('a shipment across the border raises the customs waybill flag', function (): void {
    $service = enterpriseService(enterpriseCarrier());
    $staged = stagedPallet();

    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']], ['destination_country' => 'IT', 'rate_zone' => 'EU']))
        ->assertCreated()
        ->assertJsonPath('data.waybill_data.cross_border', true);
});

test('only staged units of the warehouse that are on no other shipment can be shipped', function (): void {
    $service = enterpriseService(enterpriseCarrier());
    $staged = stagedPallet();
    $stored = enterpriseUnit(enterpriseBin());

    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$stored['id']]))->assertUnprocessable();
    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->assertCreated();
    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->assertUnprocessable();
});

test('a service refuses a shipment heavier than its maximum chargeable weight', function (): void {
    $service = enterpriseService(enterpriseCarrier(), ['max_weight_kg' => 100]);
    $staged = stagedPallet();

    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->assertUnprocessable();
});

test('the label allocates a numeric tracking number once and renders ZPL', function (): void {
    $service = enterpriseService(enterpriseCarrier(), ['tracking_url_template' => 'https://track.example/{tracking_number}']);
    $staged = stagedPallet();
    $shipment = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->json('data');

    $zpl = $this->get("/api/v1/wms/shipments/{$shipment['id']}/label")->assertOk()->getContent();
    $tracking = $this->getJson("/api/v1/wms/shipments/{$shipment['id']}")->assertJsonPath('data.status', 'labelled')->json('data.tracking_number');

    expect($tracking)->toMatch('/^\d{14}$/')->and($zpl)->toContain('^BC')->toContain($tracking);
    $this->get("/api/v1/wms/shipments/{$shipment['id']}/label")->assertOk();
    $this->getJson("/api/v1/wms/shipments/{$shipment['id']}")->assertJsonPath('data.tracking_number', $tracking)->assertJsonPath('data.tracking_url', 'https://track.example/'.$tracking);
});

test('the end-of-day manifest collects the labelled shipments of one carrier', function (): void {
    $carrier = enterpriseCarrier();
    $service = enterpriseService($carrier);
    $first = stagedPallet();
    $second = stagedPallet();
    $unlabelled = stagedPallet();
    $a = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$first['unit']['id']]))->json('data.id');
    $b = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$second['unit']['id']]))->json('data.id');
    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$unlabelled['unit']['id']]))->assertCreated();
    $this->get("/api/v1/wms/shipments/$a/label")->assertOk();
    $this->get("/api/v1/wms/shipments/$b/label")->assertOk();

    $manifest = $this->postJson('/api/v1/wms/manifests/close', ['warehouse_id' => $this->warehouse->id, 'shipping_carrier_id' => $carrier->id])
        ->assertCreated()
        ->assertJsonPath('data.shipments_count', 2)
        ->assertJsonPath('data.parcels_count', 2)
        ->assertJsonPath('data.total_weight_kg', '90.000')
        ->json('data');

    expect($manifest['manifest_number'])->toStartWith('MAN-');
    $this->getJson("/api/v1/wms/shipments/$a")->assertJsonPath('data.status', 'manifested')->assertJsonPath('data.manifest_id', $manifest['id']);
    $this->postJson('/api/v1/wms/manifests/close', ['warehouse_id' => $this->warehouse->id, 'shipping_carrier_id' => $carrier->id])->assertUnprocessable();
    $this->postJson("/api/v1/wms/shipments/$a/cancel")->assertUnprocessable();
    $this->getJson("/api/v1/wms/manifests/{$manifest['id']}/document?format=html")->assertOk()->assertJsonPath('data.html', fn (string $html): bool => str_contains($html, $manifest['manifest_number']));
});

test('dispatch takes the staged stock out of the warehouse and ships the units', function (): void {
    $carrier = enterpriseCarrier();
    $service = enterpriseService($carrier);
    $staged = stagedPallet();
    $shipment = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->json('data');

    $this->postJson("/api/v1/wms/shipments/{$shipment['id']}/dispatch")->assertUnprocessable();
    $this->get("/api/v1/wms/shipments/{$shipment['id']}/label")->assertOk();
    $this->postJson("/api/v1/wms/shipments/{$shipment['id']}/dispatch")->assertOk()->assertJsonPath('data.status', 'dispatched');

    expect(wmsOnHand($staged['bin'], $staged['item']))->toBe('0.0000')
        ->and(DB::table('stock_movements')->where('origin_document_type', 'wms_shipment')->where('origin_document_id', $shipment['id'])->count())->toBe(1)
        ->and(WmsLoadUnit::query()->findOrFail($staged['unit']['id'])->status)->toBe('shipped');
    $this->postJson("/api/v1/wms/shipments/{$shipment['id']}/dispatch")->assertUnprocessable();
});

test('dispatching a manifest dispatches all its shipments', function (): void {
    $carrier = enterpriseCarrier();
    $service = enterpriseService($carrier);
    $first = stagedPallet();
    $second = stagedPallet();
    $ids = [];

    foreach ([$first, $second] as $staged) {
        $id = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->json('data.id');
        $this->get("/api/v1/wms/shipments/$id/label")->assertOk();
        $ids[] = $id;
    }

    $manifest = $this->postJson('/api/v1/wms/manifests/close', ['warehouse_id' => $this->warehouse->id, 'shipping_carrier_id' => $carrier->id])->json('data');
    $this->postJson("/api/v1/wms/manifests/{$manifest['id']}/dispatch")->assertOk();

    foreach ($ids as $id) {
        $this->getJson("/api/v1/wms/shipments/$id")->assertJsonPath('data.status', 'dispatched');
    }
});

test('a cancelled shipment frees its units for another shipment', function (): void {
    $service = enterpriseService(enterpriseCarrier());
    $staged = stagedPallet();
    $shipment = $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->json('data.id');

    $this->postJson("/api/v1/wms/shipments/$shipment/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson('/api/v1/wms/shipments', shipmentPayload($service['id'], [$staged['unit']['id']]))->assertCreated();
});
