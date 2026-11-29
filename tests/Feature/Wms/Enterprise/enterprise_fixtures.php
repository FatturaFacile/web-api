<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockItemCategory;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseAisle;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Models\WarehouseRack;
use Modules\Inventory\Models\WarehouseZone;

require_once __DIR__.'/../../Inventory/Wms/wms_fixtures.php';

/**
 * Signs in an owner of a fresh company and creates its warehouse (`$this->tenant`, `$this->warehouse`).
 */
function enterpriseSetUp(): void
{
    test()->tenant = Tenant::create(['name' => 'Enterprise '.Str::random(4), 'legal_name' => 'Enterprise Wms SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $user = User::create(['name' => 'Operator '.Str::random(4), 'email' => Str::random(10).'@wms-enterprise.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $user->tenants()->attach(test()->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant(test()->tenant);
    Sanctum::actingAs($user);
    test()->withHeaders(['X-Tenant-Id' => (string) test()->tenant->id]);
    test()->warehouse = Warehouse::factory()->create(['tenant_id' => test()->tenant->id, 'country' => 'CH']);
}

/**
 * A bin in a new zone of the warehouse, with the given attributes (physical limits, type...).
 *
 * @param  array<string, mixed>  $attributes
 */
function enterpriseBin(array $attributes = [], string $zoneType = 'storage'): WarehouseBin
{
    $tenantId = test()->tenant->id;
    $zone = WarehouseZone::factory()->create(['tenant_id' => $tenantId, 'warehouse_id' => test()->warehouse->id, 'zone_type' => $zoneType]);
    $aisle = WarehouseAisle::factory()->create(['tenant_id' => $tenantId, 'warehouse_zone_id' => $zone->id]);
    $rack = WarehouseRack::factory()->create(['tenant_id' => $tenantId, 'warehouse_aisle_id' => $aisle->id]);

    return WarehouseBin::factory()->create([
        'tenant_id' => $tenantId,
        'warehouse_rack_id' => $rack->id,
        'bin_type' => $zoneType === 'shipping' ? 'shipping' : 'storage',
        ...$attributes,
    ]);
}

/**
 * @param  array<string, mixed>  $attributes
 */
function enterpriseItem(array $attributes = []): StockItem
{
    $category = StockItemCategory::factory()->create(['tenant_id' => test()->tenant->id]);

    return StockItem::factory()->create(['tenant_id' => test()->tenant->id, 'category_id' => $category->id, 'weight_kg' => 2, 'net_weight_kg' => 2, 'volume_m3' => 0.01, ...$attributes]);
}

/**
 * A load unit created through the API.
 *
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function enterpriseUnit(?WarehouseBin $bin, string $type = 'euro_pallet', array $extra = []): array
{
    return test()->postJson('/api/v1/wms/load-units', [
        'warehouse_id' => test()->warehouse->id,
        'bin_id' => $bin?->id,
        'container_type' => $type,
        ...$extra,
    ])->assertCreated()->json('data');
}

function enterpriseCarrier(): ShippingCarrier
{
    return ShippingCarrier::factory()->create(['tenant_id' => test()->tenant->id]);
}

/**
 * A carrier service created through the API.
 *
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function enterpriseService(ShippingCarrier $carrier, array $extra = []): array
{
    return test()->postJson('/api/v1/wms/carrier-services', [
        'shipping_carrier_id' => $carrier->id,
        'code' => 'POSTPAC-'.Str::upper(Str::random(4)),
        'name' => 'PostPac Priority',
        'cutoff_time' => '17:00',
        'volumetric_divisor' => 5000,
        'currency' => 'CHF',
        'rate_card' => [['zone' => 'CH', 'max_weight_kg' => 30, 'price' => 12.5], ['zone' => 'CH', 'max_weight_kg' => 1000, 'price' => 80]],
        ...$extra,
    ])->assertCreated()->json('data');
}
