<?php

declare(strict_types=1);

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockMovement;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseAisle;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Models\WarehouseRack;
use Modules\Inventory\Models\WarehouseZone;

require_once __DIR__.'/../Invoicing/InvoicingBillingSupport.php';

const MEIO_API = '/api/v1/inventory-optimization';

/**
 * Two companies, an administrator signed in on the first (the accountant of billingSetUp is `$test->accountant`) and, on the first company, a central hub
 * (primary warehouse) and a branch with two items. The clock stands on Monday 15 June 2026, so the last twelve complete months are June 2025 to May 2026.
 *
 * - FAST (cost 10.00): the branch issues 50 units on the 5th and on the 20th of each of those months (regular demand: 1200 a year, class AX). The branch has 5
 *   in stock, the hub 600 that nobody issues.
 * - SLOW (cost 10.00): the branch issued 5 units on 10 September 2025 and 5 on 10 February 2026 (intermittent, class CZ, Croston). The branch has none, the hub 20.
 */
function meioSetUp(object $test): void
{
    $test->travelTo('2026-06-15 07:00:00');
    billingSetUp($test);
    $test->admin = billingActor($test, 'admin');

    [$test->hub, $test->hubBin] = meioWarehouse($test->tenant, 'HUB', true);
    [$test->branch, $test->branchBin] = meioWarehouse($test->tenant, 'ROM', false);
    $test->fast = meioItem($test->tenant, 'FAST-1', 10.0);
    $test->slow = meioItem($test->tenant, 'SLOW-1', 10.0);

    meioStock($test->tenant, $test->fast, $test->branchBin, 5);
    meioStock($test->tenant, $test->fast, $test->hubBin, 600);
    meioStock($test->tenant, $test->slow, $test->hubBin, 20);

    for ($month = 0; $month < 12; $month++) {
        $first = CarbonImmutable::parse('2025-06-01')->addMonthsNoOverflow($month);
        meioIssue($test->tenant, $test->fast, $test->branchBin, 50, $first->setDay(5)->toDateString());
        meioIssue($test->tenant, $test->fast, $test->branchBin, 50, $first->setDay(20)->toDateString());
    }

    meioIssue($test->tenant, $test->slow, $test->branchBin, 5, '2025-09-10');
    meioIssue($test->tenant, $test->slow, $test->branchBin, 5, '2026-02-10');
}

/**
 * @return array{0: Warehouse, 1: WarehouseBin}
 */
function meioWarehouse(Tenant $tenant, string $code, bool $primary): array
{
    return billingInTenant($tenant, static function () use ($tenant, $code, $primary): array {
        $warehouse = Warehouse::create(['tenant_id' => $tenant->id, 'company_id' => $tenant->id, 'code' => $code, 'name' => 'Warehouse '.$code, 'warehouse_type' => 'standard', 'is_active' => true, 'is_primary' => $primary]);
        $zone = WarehouseZone::create(['tenant_id' => $tenant->id, 'warehouse_id' => $warehouse->id, 'code' => 'Z1', 'name' => 'Storage', 'zone_type' => 'storage']);
        $aisle = WarehouseAisle::create(['tenant_id' => $tenant->id, 'warehouse_zone_id' => $zone->id, 'code' => 'A1']);
        $rack = WarehouseRack::create(['tenant_id' => $tenant->id, 'warehouse_aisle_id' => $aisle->id, 'code' => 'R1']);
        $bin = WarehouseBin::create(['tenant_id' => $tenant->id, 'warehouse_rack_id' => $rack->id, 'code' => 'BIN-'.$code, 'barcode' => 'MEIO-'.$code.'-'.Str::upper(Str::random(6)), 'bin_type' => 'standard', 'is_locked' => false]);

        return [$warehouse, $bin];
    });
}

function meioItem(Tenant $tenant, string $sku, float $cost): StockItem
{
    return billingInTenant($tenant, static fn (): StockItem => StockItem::factory()->create([
        'tenant_id' => $tenant->id,
        'company_id' => $tenant->id,
        'sku' => $sku,
        'name' => 'Item '.$sku,
        'uom' => 'EA',
        'standard_cost' => $cost,
        'current_moving_average_cost' => $cost,
        'units_per_carton' => null,
        'is_active' => true,
    ]));
}

function meioStock(Tenant $tenant, StockItem $item, WarehouseBin $bin, float $quantity, float $reserved = 0.0): StockQuant
{
    return billingInTenant($tenant, static fn (): StockQuant => StockQuant::create([
        'tenant_id' => $tenant->id,
        'company_id' => $tenant->id,
        'warehouse_bin_id' => $bin->id,
        'stock_item_id' => $item->id,
        'quantity_on_hand' => $quantity,
        'quantity_reserved' => $reserved,
    ]));
}

/**
 * A sales issue booked on a past day (a movement that leaves the bin and goes nowhere), valued at the item cost.
 */
function meioIssue(Tenant $tenant, StockItem $item, WarehouseBin $bin, float $quantity, string $date): StockMovement
{
    return billingInTenant($tenant, static fn (): StockMovement => StockMovement::create([
        'tenant_id' => $tenant->id,
        'company_id' => $tenant->id,
        'stock_item_id' => $item->id,
        'source_location_id' => $bin->id,
        'destination_location_id' => null,
        'movement_type' => 'sales_issue',
        'quantity' => $quantity,
        'unit_cost' => $item->standard_cost,
        'total_valuation' => $quantity * (float) $item->standard_cost,
        'executed_at' => $date.' 10:00:00',
    ]));
}

/**
 * Runs the optimization as the signed in user and returns the summary.
 *
 * @return array<string, mixed>
 */
function meioRecalculate(object $test, ?string $warehouseId = null): array
{
    return $test->postJson(MEIO_API.'/recalculate', $warehouseId === null ? [] : ['warehouse_id' => $warehouseId])->assertOk()->json('data');
}

/**
 * @return array<string, mixed>
 */
function meioParameter(object $test, string $sku, string $warehouseId): array
{
    $rows = $test->getJson(MEIO_API.'/parameters?warehouse_id='.$warehouseId.'&search='.$sku)->assertOk()->json('data');
    expect($rows)->toHaveCount(1);

    return $rows[0];
}

/**
 * The transfer suggestions of a status, by SKU.
 *
 * @return array<string, array<string, mixed>>
 */
function meioTransfers(object $test, string $status = 'PENDING'): array
{
    $rows = $test->getJson(MEIO_API.'/transfers?status='.$status)->assertOk()->json('data');

    return collect($rows)->keyBy('sku')->all();
}

/**
 * Runs a model query inside a company: every request clears the tenant context, and a model query without one sees nothing.
 *
 * @template TReturn
 *
 * @param  callable(): TReturn  $callback
 * @return TReturn
 */
function meioIn(object $test, callable $callback, ?Tenant $tenant = null): mixed
{
    return billingInTenant($tenant ?? $test->tenant, $callback);
}

function meioRowCount(string $table): int
{
    return DB::table($table)->whereNull('deleted_at')->count();
}
