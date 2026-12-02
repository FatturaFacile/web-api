<?php

declare(strict_types=1);

use App\Models\Product;
use App\Models\User;
use App\Models\Warehouse as AppWarehouse;
use App\Services\Inventory\StockService;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\CmmsTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Str;
use Modules\Cmms\Models\CmmsSparePart;
use Modules\Logistics\Services\WarehouseStockService;

require_once __DIR__.'/../Logistics/fixtures.php';

const CMMS_API = '/api/v1/cmms';

/**
 * Builders of the CMMS tests (issue 202): an Italian company with an administrator, the dictionaries, a warehouse with 20 pieces of a spare part, and assets,
 * plans and work orders driven through the API.
 */
function cmmsSetUp(object $test, string $role = 'admin'): void
{
    $test->seed(TranslationSeeder::class);
    (new CmmsTranslationsSeeder)->run();

    $test->tenant = logisticsTenant('Manutenzione Alfa');
    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);

    $test->warehouse = tfrWarehouse((string) $test->tenant->id, 'MAIN');
    $test->product = tfrProduct((string) $test->tenant->id, 'CM-BEARING', 12.5, 30);
    app(WarehouseStockService::class)->receiveOpeningStock((string) $test->warehouse->id, (string) $test->product->id, 20);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function cmAsset(object $test, string $code, string $level = 'machine', ?string $parentId = null, array $overrides = []): string
{
    $response = $test->postJson(CMMS_API.'/assets', array_merge([
        'code' => $code,
        'name' => 'Asset '.$code,
        'asset_level' => $level,
        'parent_id' => $parentId,
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * A plant > line > machine > sub-assembly > component chain; returns the ids by level.
 *
 * @return array{plant: string, production_line: string, machine: string, sub_assembly: string, component: string}
 */
function cmChain(object $test, string $prefix = 'T'): array
{
    $plant = cmAsset($test, $prefix.'-PLANT', 'plant');
    $line = cmAsset($test, $prefix.'-LINE', 'production_line', $plant);
    $machine = cmAsset($test, $prefix.'-MACH', 'machine', $line);
    $sub = cmAsset($test, $prefix.'-SUB', 'sub_assembly', $machine);
    $component = cmAsset($test, $prefix.'-COMP', 'component', $sub);

    return ['plant' => $plant, 'production_line' => $line, 'machine' => $machine, 'sub_assembly' => $sub, 'component' => $component];
}

/**
 * @param  array<string, mixed>  $overrides
 */
function cmPlan(object $test, string $assetId, array $overrides = []): string
{
    $response = $test->postJson(CMMS_API.'/plans', array_merge([
        'code' => 'PM-'.Str::upper(Str::random(5)),
        'name' => 'Lubrication',
        'asset_id' => $assetId,
        'trigger_type' => 'time',
        'time_interval' => 1,
        'time_unit' => 'months',
        'advance_notice_days' => 3,
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * Reports a breakdown and walks the work order to completion with the given failure and restoration stamps.
 *
 * @return string id of the work order
 */
function cmFailure(object $test, string $assetId, string $failedAt, string $restoredAt, array $extra = []): string
{
    $id = (string) $test->postJson(CMMS_API.'/work-orders/breakdown', array_merge([
        'asset_id' => $assetId,
        'title' => 'Breakdown',
        'failed_at' => $failedAt,
    ], $extra))->assertCreated()->json('data.id');

    $test->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'in_progress'])->assertOk();
    $test->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed', 'restored_at' => $restoredAt, 'root_cause' => $extra['root_cause'] ?? 'Worn bearing'])->assertOk();

    return $id;
}

function cmSparePart(object $test, string $assetId, array $overrides = []): string
{
    $response = $test->postJson(CMMS_API."/assets/{$assetId}/spare-parts", array_merge([
        'product_id' => (string) $test->product->id,
        'warehouse_id' => (string) $test->warehouse->id,
        'is_critical' => true,
        'recommended_quantity' => 4,
        'lead_time_days' => 10,
        'reorder_point' => 10,
        'min_stock' => 8,
        'safety_stock' => 3,
        'reorder_quantity' => 25,
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

function cmOtherUser(object $test, string $role = 'technician'): User
{
    return tfrUserWithRole((string) $test->tenant->id, $role);
}

function cmLowerStockTo(object $test, float $onHand): void
{
    $take = app(WarehouseStockService::class)->onHand((string) $test->warehouse->id, (string) $test->product->id) - $onHand;

    if ($take > 0) {
        app(StockService::class)->record((string) $test->product->id, 'out', $take, null, AppWarehouse::query()->findOrFail((string) $test->warehouse->id));
    }
}

function cmSpareRow(string $sparePartId): CmmsSparePart
{
    return CmmsSparePart::query()->findOrFail($sparePartId);
}

function cmProduct(object $test, string $sku): Product
{
    return tfrProduct((string) $test->tenant->id, $sku, 5.0, 9.0);
}
