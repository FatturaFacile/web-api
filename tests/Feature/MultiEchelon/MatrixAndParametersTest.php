<?php

declare(strict_types=1);

use App\Models\Product;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockReorderRule;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;

require_once __DIR__.'/MultiEchelonSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    meioSetUp($this);
});

it('shows the nine quadrants with their service levels before anything was calculated', function (): void {
    $matrix = $this->getJson(MEIO_API.'/matrix')->assertOk()->json('data');

    expect($matrix['quadrants'])->toHaveCount(9)
        ->and(array_column($matrix['quadrants'], 'quadrant'))->toBe(['AX', 'AY', 'AZ', 'BX', 'BY', 'BZ', 'CX', 'CY', 'CZ'])
        ->and($matrix['calculated_at'])->toBeNull()
        ->and($matrix['period_year'])->toBeNull()
        ->and($matrix['totals']['items'])->toBe(0)
        ->and($matrix['quadrants'][0]['service_level_pct'])->toEqual(99)
        ->and($matrix['quadrants'][0]['z_score'])->toEqualWithDelta(2.32635, 1e-4)
        ->and($matrix['quadrants'][8]['service_level_pct'])->toEqual(85);
});

it('classifies the items of the company in the 9-quadrant matrix', function (): void {
    meioRecalculate($this);

    $matrix = $this->getJson(MEIO_API.'/matrix')->assertOk()->json('data');
    $byQuadrant = collect($matrix['quadrants'])->keyBy('quadrant');

    // FAST sells 100 a month without variation: A (all the revenue) and X. SLOW sells twice a year: C and Z, intermittent.
    expect($matrix['period_year'])->toBe(2026)
        ->and($matrix['period_month'])->toBe(6)
        ->and($matrix['calculated_at'])->not->toBeNull()
        ->and($matrix['totals']['items'])->toBe(2)
        ->and($matrix['totals']['intermittent_count'])->toBe(1)
        ->and($byQuadrant['AX']['item_count'])->toBe(1)
        ->and($byQuadrant['AX']['stock_value'])->toEqual(6050)
        ->and($byQuadrant['AX']['share_pct'])->toEqual(96.8)
        ->and($byQuadrant['AX']['service_level_pct'])->toEqual(99)
        ->and($byQuadrant['CZ']['item_count'])->toBe(1)
        ->and($byQuadrant['CZ']['stock_value'])->toEqual(200)
        ->and($byQuadrant['CZ']['intermittent_count'])->toBe(1)
        ->and($byQuadrant['CZ']['service_level_pct'])->toEqual(85)
        ->and($byQuadrant['BY']['item_count'])->toBe(0);
});

it('classifies inside one warehouse with its own stock value', function (): void {
    meioRecalculate($this);

    $branch = collect($this->getJson(MEIO_API.'/matrix?warehouse_id='.$this->branch->id)->assertOk()->json('data.quadrants'))->keyBy('quadrant');
    $hub = collect($this->getJson(MEIO_API.'/matrix?warehouse_id='.$this->hub->id)->assertOk()->json('data.quadrants'))->keyBy('quadrant');

    // The hub sells nothing: both items are CZ there.
    expect($branch['AX']['item_count'])->toBe(1)
        ->and($branch['AX']['stock_value'])->toEqual(50)
        ->and($branch['CZ']['item_count'])->toBe(1)
        ->and($hub['AX']['item_count'])->toBe(0)
        ->and($hub['CZ']['item_count'])->toBe(2)
        ->and($hub['CZ']['stock_value'])->toEqual(6200);
});

it('lists the classified items of a quadrant with their statistics, Croston included', function (): void {
    meioRecalculate($this);

    $items = $this->getJson(MEIO_API.'/matrix/items?quadrant=CZ&warehouse_id='.$this->branch->id)->assertOk()
        ->assertJsonPath('meta.total', 1)
        ->json('data');

    // Croston: demands of 5 after 102 days and 5 after 153 more, alpha 0.2: interval 0.2*153 + 0.8*102 = 112.2 days, 5 / 112.2 per day.
    expect($items[0]['sku'])->toBe('SLOW-1')
        ->and($items[0]['abc_class'])->toBe('C')
        ->and($items[0]['xyz_class'])->toBe('Z')
        ->and($items[0]['combined_quadrant'])->toBe('CZ')
        ->and($items[0]['is_intermittent_croston'])->toBeTrue()
        ->and($items[0]['croston_demand_rate'])->toEqualWithDelta(5 / 112.2, 1e-5)
        ->and($items[0]['target_service_level_pct'])->toEqual(85)
        ->and($items[0]['z_score'])->toEqualWithDelta(1.03643, 1e-4)
        ->and($items[0]['warehouse_name'])->toBe('Warehouse ROM');

    $fast = $this->getJson(MEIO_API.'/matrix/items?quadrant=AX&warehouse_id='.$this->branch->id)->assertOk()->json('data.0');

    expect($fast['sku'])->toBe('FAST-1')
        ->and($fast['mean_demand'])->toEqualWithDelta(100.0, 1e-6)
        ->and($fast['std_dev_demand'])->toEqualWithDelta(0.0, 1e-6)
        ->and($fast['coefficient_of_variation'])->toEqualWithDelta(0.0, 1e-6)
        ->and($fast['is_intermittent_croston'])->toBeFalse()
        ->and($fast['croston_demand_rate'])->toBeNull()
        ->and($fast['metric_value'])->toEqualWithDelta(12000.0, 1e-3);
});

it('filters and pages the classified items', function (): void {
    meioRecalculate($this);

    $this->getJson(MEIO_API.'/matrix/items?search=fast')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.sku', 'FAST-1');
    $this->getJson(MEIO_API.'/matrix/items?search=nothing')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(MEIO_API.'/matrix/items?per_page=1&page=2')->assertOk()
        ->assertJsonPath('meta.current_page', 2)
        ->assertJsonPath('meta.last_page', 2)
        ->assertJsonPath('meta.per_page', 1)
        ->assertJsonCount(1, 'data');
    $this->getJson(MEIO_API.'/matrix/items?quadrant=ZZ')->assertUnprocessable()->assertJsonValidationErrors('quadrant');
});

it('computes the dynamic safety stock, reorder point and EOQ of an item in a warehouse', function (): void {
    meioRecalculate($this);

    $row = meioParameter($this, 'FAST-1', $this->branch->id);

    // Mean demand 1200/365 a day, deviation 12.41 a day (24 days of 50), no lead time history: the policy's 14 days and no deviation.
    // SS = z(99 %) * sqrt(14) * 12.4095 = 108.02; ROP = 1200/365 * 14 + SS; EOQ = ceil(sqrt(2 * 1200 * 50 / (10 * 20 %))) = 245.
    expect($row['quadrant'])->toBe('AX')
        ->and($row['avg_daily_demand'])->toEqualWithDelta(1200 / 365, 1e-5)
        ->and($row['seasonal_daily_demand'])->toEqualWithDelta(1200 / 365, 1e-5)
        ->and($row['demand_std_dev'])->toEqualWithDelta(12.4095, 1e-3)
        ->and($row['avg_lead_time_days'])->toEqual(14)
        ->and($row['lead_time_std_dev_days'])->toEqual(0)
        ->and($row['target_service_level_pct'])->toEqual(99)
        ->and($row['z_score'])->toEqualWithDelta(2.32635, 1e-4)
        ->and($row['safety_stock_qty'])->toEqualWithDelta(108.02, 0.01)
        ->and($row['reorder_point_qty'])->toEqualWithDelta(154.05, 0.01)
        ->and($row['economic_order_quantity'])->toEqual(245)
        ->and($row['annual_demand'])->toEqualWithDelta(1200.0, 1e-3)
        ->and($row['ordering_cost'])->toEqual(50)
        ->and($row['unit_holding_cost'])->toEqual(2)
        ->and($row['current_stock_qty'])->toEqual(5)
        ->and($row['below_rop'])->toBeTrue()
        ->and($row['suggested_action'])->toBe('INTERNAL_TRANSFER')
        ->and($row['reorder_point_qty'])->toEqualWithDelta($row['seasonal_daily_demand'] * $row['avg_lead_time_days'] + $row['safety_stock_qty'], 1e-3);
});

it('forecasts an intermittent item with Croston and sizes its safety stock on the quadrant service level', function (): void {
    meioRecalculate($this);

    $row = meioParameter($this, 'SLOW-1', $this->branch->id);

    expect($row['quadrant'])->toBe('CZ')
        ->and($row['avg_daily_demand'])->toEqualWithDelta(5 / 112.2, 1e-5)
        ->and($row['target_service_level_pct'])->toEqual(85)
        ->and($row['safety_stock_qty'])->toEqualWithDelta(1.43, 0.01)
        ->and($row['reorder_point_qty'])->toEqualWithDelta(2.06, 0.01)
        ->and($row['economic_order_quantity'])->toEqual(29)
        ->and($row['below_rop'])->toBeTrue();
});

it('gives no reorder point to a warehouse that never sells an item and marks it as fine', function (): void {
    meioRecalculate($this);

    $row = meioParameter($this, 'FAST-1', $this->hub->id);

    expect($row['reorder_point_qty'])->toEqual(0)
        ->and($row['safety_stock_qty'])->toEqual(0)
        ->and($row['below_rop'])->toBeFalse()
        ->and($row['suggested_action'])->toBe('OK')
        ->and($row['quadrant'])->toBe('CZ');
});

it('filters the parameters by warehouse, quadrant, reorder status and suggested action', function (): void {
    meioRecalculate($this);

    $count = fn (string $query): int => (int) $this->getJson(MEIO_API.'/parameters?'.$query)->assertOk()->json('meta.total');

    expect($count(''))->toBe(4)
        ->and($count('warehouse_id='.$this->branch->id))->toBe(2)
        ->and($count('warehouse_id='.$this->branch->id.'&reorder_status=below_rop'))->toBe(2)
        ->and($count('warehouse_id='.$this->hub->id.'&reorder_status=ok'))->toBe(2)
        ->and($count('reorder_status=below_rop'))->toBe(2)
        ->and($count('quadrant=AX'))->toBe(1)
        ->and($count('quadrant=CZ'))->toBe(3)
        ->and($count('suggested_action=INTERNAL_TRANSFER'))->toBe(2)
        ->and($count('suggested_action=EXTERNAL_PO'))->toBe(0)
        ->and($count('search=slow'))->toBe(2);

    // The items under their reorder point come first.
    $rows = $this->getJson(MEIO_API.'/parameters?per_page=100')->json('data');
    expect(array_column(array_slice($rows, 0, 2), 'below_rop'))->toBe([true, true]);
});

it('shows one calculation with its twelve seasonal indices and the lead time breakdown', function (): void {
    meioRecalculate($this);

    $id = meioParameter($this, 'FAST-1', $this->branch->id)['id'];
    $detail = $this->getJson(MEIO_API.'/parameters/'.$id)->assertOk()->json('data');

    expect($detail['sku'])->toBe('FAST-1')
        ->and($detail['warehouse_name'])->toBe('Warehouse ROM')
        ->and($detail['seasonality'])->toHaveCount(12)
        ->and(array_column($detail['seasonality'], 'month'))->toBe(range(1, 12))
        ->and($detail['lead_time']['source'])->toBe('policy')
        ->and($detail['lead_time']['sample_size'])->toBe(0)
        ->and($detail['lead_time']['mean_days'])->toEqual(14)
        ->and($detail['lead_time']['samples'])->toBe([]);

    $this->getJson(MEIO_API.'/parameters/'.Str::uuid())->assertNotFound();
});

it('derives the seasonal indices from a full year of history and keeps 1.0 where it has less', function (): void {
    meioRecalculate($this);

    $fast = $this->getJson(MEIO_API.'/seasonal-indices?stock_item_id='.$this->fast->id.'&warehouse_id='.$this->branch->id)->assertOk()->json('data');
    $slow = $this->getJson(MEIO_API.'/seasonal-indices?stock_item_id='.$this->slow->id.'&warehouse_id='.$this->branch->id)->assertOk()->json('data');

    // FAST sells 100 in every month of the year: every index is 1 and they are real (not the default); SLOW has 9 months of history: the default.
    expect($fast)->toHaveCount(12)
        ->and(array_values(array_unique(array_column($fast, 'seasonality_index'))))->toEqual([1.0])
        ->and($fast[0]['is_default'])->toBeFalse()
        ->and($fast[0]['historical_avg_demand'])->toEqualWithDelta(100.0, 1e-6)
        ->and($slow)->toHaveCount(12)
        ->and($slow[0]['is_default'])->toBeTrue()
        ->and(array_sum(array_column($fast, 'seasonality_index')))->toEqualWithDelta(12.0, 1e-3);
});

it('scales the reorder point with the seasonal index of the months of the lead time', function (): void {
    // Double the demand of the summer months of FAST: June-August 2025 sell 200 a month.
    foreach (['2025-06-12', '2025-07-12', '2025-08-12'] as $date) {
        meioIssue($this->tenant, $this->fast, $this->branchBin, 100, $date);
    }

    meioRecalculate($this);

    $indices = collect($this->getJson(MEIO_API.'/seasonal-indices?stock_item_id='.$this->fast->id.'&warehouse_id='.$this->branch->id)->json('data'))->keyBy('month');
    $row = meioParameter($this, 'FAST-1', $this->branch->id);

    // The lead time (14 days from 15 June) lies in June, a summer month: index 200 / 125 = 1.6 over the monthly mean; winter months 100 / 125 = 0.8.
    expect($indices[6]['seasonality_index'])->toBeGreaterThan(1.0)
        ->and($indices[7]['seasonality_index'])->toBeGreaterThan(1.0)
        ->and($indices[11]['seasonality_index'])->toBeLessThan(1.0)
        ->and(array_sum(array_column($indices->all(), 'seasonality_index')))->toEqualWithDelta(12.0, 1e-3)
        ->and($row['seasonal_daily_demand'])->toBeGreaterThan($row['avg_daily_demand'])
        ->and($row['seasonal_daily_demand'])->toEqualWithDelta($row['avg_daily_demand'] * $indices[6]['seasonality_index'], 0.01);
});

it('takes the supplier lead time and its variability from the purchase orders and goods receipts', function (): void {
    $product = billingInTenant($this->tenant, fn () => Product::factory()->create(['tenant_id' => $this->tenant->id, 'sale_price' => 20, 'cost_price' => 10]));
    billingInTenant($this->tenant, fn () => StockItem::query()->whereKey($this->fast->id)->update(['product_id' => $product->id]));
    $supplier = billingInTenant($this->tenant, fn () => Supplier::factory()->create(['tenant_id' => $this->tenant->id]));

    // Ordered and received 10, 14 and 18 days apart: mean 14, sample deviation 4.
    foreach ([['2026-01-10', '2026-01-20'], ['2026-02-10', '2026-02-24'], ['2026-03-10', '2026-03-28']] as $index => [$ordered, $received]) {
        $order = billingInTenant($this->tenant, fn () => PurchaseOrder::factory()->create(['tenant_id' => $this->tenant->id, 'supplier_id' => $supplier->id, 'date' => $ordered, 'order_number' => 'PO-MEIO-'.$index]));
        $receiptId = (string) Str::uuid();
        DB::table('goods_receipts')->insert(['id' => $receiptId, 'tenant_id' => $this->tenant->id, 'supplier_id' => $supplier->id, 'purchase_order_id' => $order->id, 'receipt_number' => 'GR-MEIO-'.$index, 'date' => $received, 'created_at' => now(), 'updated_at' => now()]);
        DB::table('goods_receipt_items')->insert(['id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'goods_receipt_id' => $receiptId, 'product_id' => $product->id, 'description' => 'FAST', 'quantity' => 100, 'unit_cost' => 10, 'created_at' => now(), 'updated_at' => now()]);
    }

    meioRecalculate($this);

    $row = meioParameter($this, 'FAST-1', $this->branch->id);
    $detail = $this->getJson(MEIO_API.'/parameters/'.$row['id'])->assertOk()->json('data.lead_time');

    // SS = z * sqrt(LT * sigma_D^2 + D^2 * sigma_LT^2) with LT 14 and sigma_LT 4.
    $expected = $row['z_score'] * sqrt(14 * $row['demand_std_dev'] ** 2 + $row['seasonal_daily_demand'] ** 2 * 16);

    expect($row['avg_lead_time_days'])->toEqualWithDelta(14.0, 1e-3)
        ->and($row['lead_time_std_dev_days'])->toEqualWithDelta(4.0, 1e-3)
        ->and($row['safety_stock_qty'])->toEqualWithDelta($expected, 0.01)
        ->and($row['safety_stock_qty'])->toBeGreaterThan(108.1)
        ->and($detail['source'])->toBe('history')
        ->and($detail['sample_size'])->toBe(3)
        ->and($detail['samples'])->toHaveCount(3)
        ->and(array_column($detail['samples'], 'days'))->toBe([18, 14, 10])
        ->and($detail['samples'][0]['ordered_on'])->toBe('2026-03-10')
        ->and($detail['samples'][0]['received_on'])->toBe('2026-03-28');
});

it('falls back to the configured lead time and no variability with fewer than two receipts', function (): void {
    billingInTenant($this->tenant, fn () => StockReorderRule::query()->create([
        'tenant_id' => $this->tenant->id,
        'company_id' => $this->tenant->id,
        'warehouse_id' => $this->branch->id,
        'stock_item_id' => $this->fast->id,
        'min_stock_level' => 0,
        'max_stock_level' => 0,
        'reorder_point' => 0,
        'lead_time_days' => 21,
    ]));

    meioRecalculate($this);

    $row = meioParameter($this, 'FAST-1', $this->branch->id);
    $detail = $this->getJson(MEIO_API.'/parameters/'.$row['id'])->json('data.lead_time');

    expect($row['avg_lead_time_days'])->toEqual(21)
        ->and($row['lead_time_std_dev_days'])->toEqual(0)
        ->and($detail['source'])->toBe('catalog');
});

it('takes the reserved stock off the available stock the reorder point is compared with', function (): void {
    DB::table('stock_quants')->where('stock_item_id', $this->fast->id)->where('warehouse_bin_id', $this->branchBin->id)->update(['quantity_on_hand' => 400, 'quantity_reserved' => 300]);

    meioRecalculate($this);

    $row = meioParameter($this, 'FAST-1', $this->branch->id);

    // 400 on hand, 300 reserved: 100 available, still under the reorder point of 154.
    expect($row['current_stock_qty'])->toEqual(400)
        ->and($row['below_rop'])->toBeTrue();

    DB::table('stock_quants')->where('stock_item_id', $this->fast->id)->where('warehouse_bin_id', $this->branchBin->id)->update(['quantity_on_hand' => 400, 'quantity_reserved' => 100]);
    $this->travelTo('2026-06-16 07:00:00');
    meioRecalculate($this);

    expect(meioParameter($this, 'FAST-1', $this->branch->id)['below_rop'])->toBeFalse();
});
