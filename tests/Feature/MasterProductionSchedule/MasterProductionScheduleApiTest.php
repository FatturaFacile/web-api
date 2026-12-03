<?php

declare(strict_types=1);

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Manufacturing\Models\MfgItem;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsLine;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsOverrideLog;
use Modules\MrpPlanning\Domain\Contracts\MasterScheduleGatewayInterface;

require_once __DIR__.'/../Manufacturing/ManufacturingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mfgSetUp($this);
    $this->contact = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    // A Monday: weekly buckets start on it, so bucket i starts 7 x i days later. Frozen 7 days = bucket 0, slushy 14 days = buckets 1 and 2.
    $this->anchor = CarbonImmutable::now()->startOfWeek()->addWeek();
});

/**
 * @param  array<string, mixed>  $attributes
 */
function mpsFeatureItem(object $test, string $code, array $attributes = []): MfgItem
{
    $productId = (string) Str::uuid7();
    DB::table('products')->insert(['id' => $productId, 'tenant_id' => $test->tenant->id, 'sku' => $code, 'name' => $code, 'created_at' => now(), 'updated_at' => now()]);

    return mfgItem($test, $code, 'finished_good', '5.00', ['product_id' => $productId, ...$attributes]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mpsFeatureHorizon(object $test, array $overrides = []): string
{
    return $test->postJson('/api/v1/mps/horizons', [
        'code' => 'MPS-1',
        'name' => 'Main horizon',
        'horizon_start' => $test->anchor->toDateString(),
        'anchor_date' => $test->anchor->toDateString(),
        'bucket_granularity' => 'Weekly',
        'frozen_time_fence_days' => 7,
        'slushy_time_fence_days' => 14,
        'liquid_time_fence_days' => 35,
        'net_demand_consumption_rule' => 'MaxOfForecastOrActual',
        ...$overrides,
    ])->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mpsFeatureSchedule(object $test, string $horizonId, MfgItem $item, array $overrides = []): string
{
    return $test->postJson("/api/v1/mps/horizons/{$horizonId}/schedules", [
        'mfg_item_id' => $item->id,
        'warehouse_id' => $test->warehouse->id,
        'lot_sizing_policy' => 'LotForLot',
        'safety_stock_qty' => 0,
        'initial_on_hand_qty' => 0,
        ...$overrides,
    ])->assertCreated()->json('data.id');
}

function mpsFeatureOrder(object $test, MfgItem $item, string $quantity, CarbonImmutable $due, string $status = 'confirmed'): void
{
    $orderId = (string) Str::uuid7();
    DB::table('sales_orders')->insert(['id' => $orderId, 'tenant_id' => $test->tenant->id, 'contact_id' => $test->contact->id, 'order_number' => 'SO-'.Str::random(6), 'date' => now()->toDateString(), 'due_date' => $due->toDateString(), 'status' => $status, 'created_at' => now(), 'updated_at' => now()]);
    DB::table('sales_order_items')->insert(['id' => (string) Str::uuid7(), 'sales_order_id' => $orderId, 'product_id' => $item->product_id, 'description' => 'Line', 'quantity' => $quantity, 'quantity_delivered' => 0, 'created_at' => now(), 'updated_at' => now()]);
}

function mpsFeatureForecast(object $test, MfgItem $item, CarbonImmutable $from, CarbonImmutable $to, string $quantity): void
{
    DB::table('sku_demand_forecasts')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $test->tenant->id, 'product_id' => $item->product_id, 'warehouse_id' => $test->warehouse->id,
        'forecast_period_start' => $from->toDateString(), 'forecast_period_end' => $to->toDateString(), 'predicted_demand_qty' => $quantity,
        'created_at' => now(), 'updated_at' => now(),
    ]);
}

/**
 * @return array<string, mixed>
 */
function mpsFeatureMatrix(object $test, string $horizonId): array
{
    return $test->getJson("/api/v1/mps/horizons/{$horizonId}/matrix")->assertOk()->json('data');
}

/**
 * A horizon with one item: forecast of 70 a week for four weeks, a firm order of 100 in bucket 1.
 *
 * @return array{horizon: string, schedule: string, item: MfgItem}
 */
function mpsFeaturePlan(object $test): array
{
    $item = mpsFeatureItem($test, 'FG-1');
    $horizon = mpsFeatureHorizon($test);
    $schedule = mpsFeatureSchedule($test, $horizon, $item);
    mpsFeatureForecast($test, $item, $test->anchor, $test->anchor->addDays(27), '280');
    mpsFeatureOrder($test, $item, '100', $test->anchor->addDays(8));
    $test->postJson("/api/v1/mps/horizons/{$horizon}/import", ['source' => 'AiForecast', 'sync_on_hand' => false])->assertOk();

    return ['horizon' => $horizon, 'schedule' => $schedule, 'item' => $item];
}

// ---------------------------------------------------------------- horizons and schedules

it('creates a horizon with the time fences and lists it', function (): void {
    $id = mpsFeatureHorizon($this);

    $this->getJson('/api/v1/mps/horizons')->assertOk()->assertJsonPath('data.0.id', $id)->assertJsonPath('data.0.frozen_time_fence_days', 7)->assertJsonPath('data.0.bucket_granularity', 'Weekly');
});

it('defaults the horizon end to the three time fences from the anchor date', function (): void {
    $id = mpsFeatureHorizon($this);

    $horizon = collect($this->getJson('/api/v1/mps/horizons')->json('data'))->firstWhere('id', $id);
    expect($horizon['horizon_end'])->toBe($this->anchor->addDays(7 + 14 + 35 - 1)->toDateString());
});

it('rejects a duplicate horizon code and an inverted window', function (): void {
    mpsFeatureHorizon($this);

    $this->postJson('/api/v1/mps/horizons', [
        'code' => 'MPS-1', 'name' => 'Again', 'horizon_start' => $this->anchor->toDateString(), 'anchor_date' => $this->anchor->toDateString(),
        'bucket_granularity' => 'Weekly', 'frozen_time_fence_days' => 7, 'slushy_time_fence_days' => 14, 'liquid_time_fence_days' => 35, 'net_demand_consumption_rule' => 'MaxOfForecastOrActual',
    ])->assertStatus(422);
    $this->postJson('/api/v1/mps/horizons', [
        'code' => 'MPS-2', 'name' => 'Inverted', 'horizon_start' => $this->anchor->toDateString(), 'horizon_end' => $this->anchor->subDay()->toDateString(), 'anchor_date' => $this->anchor->toDateString(),
        'bucket_granularity' => 'Weekly', 'frozen_time_fence_days' => 7, 'slushy_time_fence_days' => 14, 'liquid_time_fence_days' => 35, 'net_demand_consumption_rule' => 'MaxOfForecastOrActual',
    ])->assertStatus(422);
});

it('adds an item with a column per bucket, time fence zones and working days', function (): void {
    $item = mpsFeatureItem($this, 'FG-1');
    $horizon = mpsFeatureHorizon($this);
    mpsFeatureSchedule($this, $horizon, $item);

    $matrix = mpsFeatureMatrix($this, $horizon);

    expect($matrix['columns'])->toHaveCount(8)
        ->and(array_column($matrix['columns'], 'time_fence_zone'))->toBe(['Frozen', 'Slushy', 'Slushy', 'Liquid', 'Liquid', 'Liquid', 'Liquid', 'Liquid'])
        ->and($matrix['columns'][0]['working_days'])->toBe(5)
        ->and($matrix['rows'])->toHaveCount(1)
        ->and($matrix['rows'][0]['cells'])->toHaveCount(8)
        ->and($matrix['rows'][0]['schedule']['item_code'])->toBe('FG-1');
});

it('refuses a fixed order quantity policy without a quantity and a duplicate item', function (): void {
    $item = mpsFeatureItem($this, 'FG-1');
    $horizon = mpsFeatureHorizon($this);

    $this->postJson("/api/v1/mps/horizons/{$horizon}/schedules", ['mfg_item_id' => $item->id, 'lot_sizing_policy' => 'FixedOrderQty'])->assertStatus(422);
    $this->postJson("/api/v1/mps/horizons/{$horizon}/schedules", ['mfg_item_id' => $item->id, 'lot_sizing_policy' => 'FixedOrderQty', 'fixed_order_qty' => 0])->assertStatus(422);

    mpsFeatureSchedule($this, $horizon, $item, ['warehouse_id' => null]);
    $this->postJson("/api/v1/mps/horizons/{$horizon}/schedules", ['mfg_item_id' => $item->id, 'lot_sizing_policy' => 'LotForLot'])->assertStatus(422);
});

it('changes the lot sizing parameters of an item and removes it', function (): void {
    $item = mpsFeatureItem($this, 'FG-1');
    $horizon = mpsFeatureHorizon($this);
    $schedule = mpsFeatureSchedule($this, $horizon, $item);

    $updated = $this->putJson("/api/v1/mps/schedules/{$schedule}", ['mfg_item_id' => $item->id, 'warehouse_id' => $this->warehouse->id, 'lot_sizing_policy' => 'FixedOrderQty', 'fixed_order_qty' => 50, 'safety_stock_qty' => 5])
        ->assertOk()->assertJsonPath('data.lot_sizing_policy', 'FixedOrderQty');
    expect($updated->json('data.safety_stock_qty'))->toEqual(5)->and($updated->json('data.fixed_order_qty'))->toEqual(50);

    $this->deleteJson("/api/v1/mps/schedules/{$schedule}")->assertOk();
    expect(mpsFeatureMatrix($this, $horizon)['rows'])->toBeEmpty();
});

// ---------------------------------------------------------------- import and netting

it('imports the forecast and the confirmed orders and skips the forecast of frozen buckets', function (): void {
    $plan = mpsFeaturePlan($this);
    mpsFeatureOrder($this, $plan['item'], '30', $this->anchor->addDays(2));

    $summary = $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/import", ['source' => 'AiForecast', 'sync_on_hand' => false])->assertOk()->json('data.import');
    $cells = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'];

    // Bucket 0 is frozen: only its firm orders are refreshed, the 70 forecast of the week is not taken over.
    expect($summary['skipped_frozen_buckets'])->toBe(1)
        ->and($cells[0]['forecast_demand_qty'])->toEqual(0)->and($cells[0]['firm_sales_order_qty'])->toEqual(30)
        ->and($cells[1]['forecast_demand_qty'])->toEqual(70)->and($cells[1]['firm_sales_order_qty'])->toEqual(100)
        ->and($cells[4]['forecast_demand_qty'])->toEqual(0);
});

it('falls back to the sales quotas where the AI forecast is missing', function (): void {
    $item = mpsFeatureItem($this, 'FG-Q', ['exw_price' => '10.00']);
    $horizon = mpsFeatureHorizon($this);
    mpsFeatureSchedule($this, $horizon, $item, ['sales_quota_share_pct' => 50]);
    DB::table('crm_sales_quotas')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'user_id' => $this->owner->id,
        'period_start' => $this->anchor->addDays(14)->toDateString(), 'period_end' => $this->anchor->addDays(27)->toDateString(), 'target_amount' => '14000.00',
        'currency' => 'EUR', 'created_at' => now(), 'updated_at' => now(),
    ]);

    $result = $this->postJson("/api/v1/mps/horizons/{$horizon}/import", ['source' => 'Auto', 'sync_on_hand' => false])->assertOk()->json('data.import');
    $cells = mpsFeatureMatrix($this, $horizon)['rows'][0]['cells'];

    // 14 000 over two weeks x 50 % / 10 per unit = 350 units a week in buckets 2 and 3.
    expect($result['quota_fallback_buckets'])->toBe(2)->and($cells[2]['forecast_demand_qty'])->toEqual(350)->and($cells[3]['forecast_demand_qty'])->toEqual(350)->and($cells[1]['forecast_demand_qty'])->toEqual(0);
});

it('reads the on-hand stock of the warehouse into the opening balance', function (): void {
    $item = mpsFeatureItem($this, 'FG-S');
    mfgStock($item, $this->warehouse, '40', '5.00');
    $horizon = mpsFeatureHorizon($this);
    mpsFeatureSchedule($this, $horizon, $item, ['initial_on_hand_qty' => null]);

    expect(mpsFeatureMatrix($this, $horizon)['rows'][0]['schedule']['initial_on_hand_qty'])->toEqual(40);
});

it('nets the forecast with the max rule, suggests a lot-for-lot receipt and projects PAB and ATP', function (): void {
    $plan = mpsFeaturePlan($this);
    $cells = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'];

    // Bucket 1: forecast 70, firm 100 -> net 100 (max), 70 consumed; nothing on hand, so the plan suggests and confirms 100.
    expect($cells[1]['consumed_forecast_qty'])->toEqual(70)->and($cells[1]['net_demand_qty'])->toEqual(100)
        ->and($cells[1]['suggested_mps_receipt_qty'])->toEqual(100)->and($cells[1]['confirmed_mps_receipt_qty'])->toEqual(100)
        ->and($cells[1]['projected_available_balance_pab'])->toEqual(0)->and($cells[1]['available_to_promise_atp'])->toEqual(0)
        ->and($cells[2]['net_demand_qty'])->toEqual(70)->and($cells[2]['suggested_mps_receipt_qty'])->toEqual(70)
        ->and($cells[0]['net_demand_qty'])->toEqual(0);
});

it('adds the orders to the forecast under the forecast plus actual rule', function (): void {
    $plan = mpsFeaturePlan($this);
    $horizon = $this->getJson('/api/v1/mps/horizons')->json('data.0');
    $this->putJson("/api/v1/mps/horizons/{$plan['horizon']}", [...$horizon, 'net_demand_consumption_rule' => 'ForecastPlusActual'])->assertOk();

    $cells = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'];

    expect($cells[1]['net_demand_qty'])->toEqual(170)->and($cells[1]['consumed_forecast_qty'])->toEqual(0);
});

it('filters the matrix by item search and warehouse', function (): void {
    $horizon = mpsFeatureHorizon($this);
    mpsFeatureSchedule($this, $horizon, mpsFeatureItem($this, 'FG-ALPHA'));
    mpsFeatureSchedule($this, $horizon, mpsFeatureItem($this, 'FG-BETA'), ['warehouse_id' => null]);

    expect($this->getJson("/api/v1/mps/horizons/{$horizon}/matrix?search=alpha")->json('data.rows'))->toHaveCount(1)
        ->and($this->getJson("/api/v1/mps/horizons/{$horizon}/matrix?warehouse_id={$this->warehouse->id}")->json('data.rows'))->toHaveCount(1)
        ->and($this->getJson("/api/v1/mps/horizons/{$horizon}/matrix")->json('data.rows'))->toHaveCount(2);
});

// ---------------------------------------------------------------- time fence governance

it('refuses an edit of a frozen bucket without the management override', function (): void {
    $plan = mpsFeaturePlan($this);
    $frozen = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][0];

    $this->patchJson("/api/v1/mps/buckets/{$frozen['id']}", ['field' => 'confirmed_mps_receipt_qty', 'value' => 40])->assertStatus(422)->assertJsonPath('title', 'Time Fence Violation');
});

it('accepts a frozen edit through the override with an audit note, logs it and recalculates the PAB', function (): void {
    $plan = mpsFeaturePlan($this);
    $frozen = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][0];

    $this->patchJson("/api/v1/mps/buckets/{$frozen['id']}/override", ['field' => 'confirmed_mps_receipt_qty', 'value' => 40])->assertStatus(422);

    $response = $this->patchJson("/api/v1/mps/buckets/{$frozen['id']}/override", ['field' => 'confirmed_mps_receipt_qty', 'value' => 40, 'note' => 'Urgent customer escalation'])->assertOk();

    expect($response->json('data.warnings'))->toContain('frozen_zone_management_override')
        ->and($response->json('data.bucket.confirmed_mps_receipt_qty'))->toEqual(40)
        ->and($response->json('data.bucket.projected_available_balance_pab'))->toEqual(40)
        ->and(MpsOverrideLog::query()->where('mps_time_bucket_id', $frozen['id'])->where('management_override', true)->where('reason', 'Urgent customer escalation')->count())->toBe(1);
});

it('warns on a slushy edit, keeps the planner value on recalculation and reflects it in the PAB', function (): void {
    $plan = mpsFeaturePlan($this);
    $slushy = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][1];

    $response = $this->patchJson("/api/v1/mps/buckets/{$slushy['id']}", ['field' => 'confirmed_mps_receipt_qty', 'value' => 120])->assertOk();
    expect($response->json('data.warnings'))->toBe(['slushy_zone_capacity_check'])->and($response->json('data.bucket.confirmed_is_manual'))->toBeTrue();

    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertOk();
    $cells = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'];

    expect($cells[1]['confirmed_mps_receipt_qty'])->toEqual(120)->and($cells[1]['projected_available_balance_pab'])->toEqual(20);
});

it('edits a liquid bucket freely and gives a manual forecast priority over the next import', function (): void {
    $plan = mpsFeaturePlan($this);
    $liquid = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][3];

    $response = $this->patchJson("/api/v1/mps/buckets/{$liquid['id']}", ['field' => 'forecast_demand_qty', 'value' => 999])->assertOk();
    expect($response->json('data.warnings'))->toBe([]);

    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/import", ['source' => 'AiForecast', 'sync_on_hand' => false])->assertOk();

    expect(mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][3]['forecast_demand_qty'])->toEqual(999);
});

it('freezes a bucket by hand and refuses a plain edit afterwards', function (): void {
    $plan = mpsFeaturePlan($this);
    $liquid = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][4];

    $this->patchJson("/api/v1/mps/buckets/{$liquid['id']}", ['field' => 'is_manually_locked', 'locked' => true])->assertOk()->assertJsonPath('data.bucket.is_frozen', true);
    $this->patchJson("/api/v1/mps/buckets/{$liquid['id']}", ['field' => 'confirmed_mps_receipt_qty', 'value' => 10])->assertStatus(422);
    $this->patchJson("/api/v1/mps/buckets/{$liquid['id']}", ['field' => 'is_manually_locked', 'locked' => false])->assertOk()->assertJsonPath('data.bucket.is_frozen', false);
});

it('rejects a negative quantity', function (): void {
    $plan = mpsFeaturePlan($this);
    $liquid = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][3];

    $this->patchJson("/api/v1/mps/buckets/{$liquid['id']}", ['field' => 'confirmed_mps_receipt_qty', 'value' => -1])->assertStatus(422);
});

it('keeps the confirmed receipt of a frozen bucket when the plan is recalculated', function (): void {
    $plan = mpsFeaturePlan($this);
    $frozen = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][0];
    $this->patchJson("/api/v1/mps/buckets/{$frozen['id']}/override", ['field' => 'confirmed_mps_receipt_qty', 'value' => 40, 'note' => 'Planned maintenance buffer'])->assertOk();

    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertOk();
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/import", ['source' => 'AiForecast', 'sync_on_hand' => false])->assertOk();

    expect(mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][0]['confirmed_mps_receipt_qty'])->toEqual(40);
});

// ---------------------------------------------------------------- RCCP

it('computes the rough-cut load of a critical work centre and flags the overload', function (): void {
    $plan = mpsFeaturePlan($this);
    $workCenter = mfgWorkCenter($this, 'WC-PRESS', '30', '10');
    $this->postJson('/api/v1/manufacturing/routings', ['mfg_item_id' => $plan['item']->id, 'name' => 'FG-1', 'operations' => [['operation_code' => 'OP10', 'name' => 'Press', 'work_center_id' => $workCenter->id, 'setup_time_minutes' => '60', 'run_time_minutes_per_unit' => '30']]])->assertCreated();
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertOk();

    $rccp = $this->getJson("/api/v1/mps/horizons/{$plan['horizon']}/rccp")->assertOk()->json('data');
    $bucket = $rccp['work_centers'][0]['buckets'][1];

    // 100 units x 0.5 h + 1 h setup = 51 h against 5 days x 8 h = 40 h.
    expect($rccp['work_centers'][0]['work_center_name'])->toBe('WC-PRESS')
        ->and($bucket['required_hours'])->toEqual(51)->and($bucket['available_hours'])->toEqual(40)->and($bucket['load_pct'])->toEqual(127.5)->and($bucket['is_overloaded'])->toBeTrue()
        ->and($rccp['overloaded_buckets'])->toBeGreaterThanOrEqual(1);
    expect(mpsFeatureMatrix($this, $plan['horizon'])['rccp']['overloaded_buckets'])->toBe($rccp['overloaded_buckets']);
});

// ---------------------------------------------------------------- release to MRP

it('validates a clean plan and releases the confirmed receipts to MRP as independent demand', function (): void {
    $plan = mpsFeaturePlan($this);
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertOk();

    $validation = $this->getJson("/api/v1/mps/horizons/{$plan['horizon']}/release-validation")->assertOk()->json('data');
    expect($validation['can_release'])->toBeTrue()->and($validation['requires_acknowledgement'])->toBeFalse()->and($validation['receipts']['buckets'])->toBe(3);

    $released = $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release")->assertOk()->json('data');
    expect($released['released_buckets'])->toBe(3)->and($released['released_quantity'])->toEqual(240);

    $lines = MpsLine::query()->orderBy('due_date')->get();
    expect($lines)->toHaveCount(3)->and((float) $lines[0]->quantity)->toBe(100.0)->and($lines[0]->due_date->toDateString())->toBe($this->anchor->addDays(7)->toDateString())
        ->and($lines[0]->mfg_item_id)->toBe($plan['item']->id);

    $demand = app(MasterScheduleGatewayInterface::class)->demandBetween($this->tenant->id, $this->anchor, $this->anchor->addDays(60));
    expect($demand)->toHaveCount(3)->and($demand[0]->itemId)->toBe($plan['item']->id);

    $cells = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'];
    expect($cells[1]['is_frozen'])->toBeTrue()->and($cells[1]['released_at'])->not->toBeNull()
        ->and(mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['schedule']['status'])->toBe('ReleasedToMrp');
});

it('keeps the released lines in step with an override of a released bucket', function (): void {
    $plan = mpsFeaturePlan($this);
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release")->assertOk();
    $bucket = mpsFeatureMatrix($this, $plan['horizon'])['rows'][0]['cells'][1];

    $this->patchJson("/api/v1/mps/buckets/{$bucket['id']}", ['field' => 'confirmed_mps_receipt_qty', 'value' => 90])->assertStatus(422);
    $this->patchJson("/api/v1/mps/buckets/{$bucket['id']}/override", ['field' => 'confirmed_mps_receipt_qty', 'value' => 90, 'note' => 'Customer cut the order'])->assertOk();

    expect((float) MpsLine::query()->where('mps_time_bucket_id', $bucket['id'])->value('quantity'))->toBe(90.0);
});

it('blocks the release on a negative balance until the planner acknowledges it', function (): void {
    $plan = mpsFeaturePlan($this);
    // A firm order due inside the frozen bucket that no confirmed receipt covers leaves a negative balance.
    mpsFeatureOrder($this, $plan['item'], '30', $this->anchor->addDays(2));
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/import", ['source' => 'AiForecast', 'sync_on_hand' => false])->assertOk();

    $validation = $this->getJson("/api/v1/mps/horizons/{$plan['horizon']}/release-validation")->assertOk()->json('data');
    expect($validation['negative_pab'])->not->toBeEmpty()->and($validation['requires_acknowledgement'])->toBeTrue();

    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release")->assertStatus(422);
    expect(MpsLine::query()->count())->toBe(0);

    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release", ['acknowledge_warnings' => true])->assertOk();
    expect(MpsLine::query()->count())->toBeGreaterThan(0);
});

it('blocks the release of a plan without any confirmed receipt', function (): void {
    $horizon = mpsFeatureHorizon($this);
    mpsFeatureSchedule($this, $horizon, mpsFeatureItem($this, 'FG-1'));

    $this->postJson("/api/v1/mps/horizons/{$horizon}/release")->assertStatus(422);
    expect($this->getJson("/api/v1/mps/horizons/{$horizon}/release-validation")->json('data.blocking'))->toContain('nothing_to_release');
});

it('warns about an RCCP overload in the released buckets and releases only when acknowledged', function (): void {
    $plan = mpsFeaturePlan($this);
    $workCenter = mfgWorkCenter($this, 'WC-PRESS', '30', '10');
    $this->postJson('/api/v1/manufacturing/routings', ['mfg_item_id' => $plan['item']->id, 'name' => 'FG-1', 'operations' => [['operation_code' => 'OP10', 'name' => 'Press', 'work_center_id' => $workCenter->id, 'setup_time_minutes' => '60', 'run_time_minutes_per_unit' => '30']]])->assertCreated();
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertOk();

    $validation = $this->getJson("/api/v1/mps/horizons/{$plan['horizon']}/release-validation")->json('data');
    expect($validation['rccp_overloads'])->not->toBeEmpty()->and($validation['requires_acknowledgement'])->toBeTrue();

    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release")->assertStatus(422);
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release", ['acknowledge_warnings' => true])->assertOk();
});

it('lets a released horizon keep its items and refuses to remove a released one', function (): void {
    $plan = mpsFeaturePlan($this);
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release")->assertOk();

    $this->deleteJson("/api/v1/mps/schedules/{$plan['schedule']}")->assertStatus(422);
});

// ---------------------------------------------------------------- permissions and isolation

it('lets every member read the plan but only planners write and only release roles release', function (): void {
    $plan = mpsFeaturePlan($this);

    mfgActAs($this, $this->member);
    $this->getJson('/api/v1/mps/horizons')->assertOk();
    $this->getJson("/api/v1/mps/horizons/{$plan['horizon']}/matrix")->assertOk();
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertForbidden();
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/release")->assertForbidden();

    mfgActAs($this, $this->production);
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertOk();
});

it('does not show a horizon of another company', function (): void {
    $plan = mpsFeaturePlan($this);

    $stranger = mfgUser($this, 'owner', $this->otherTenant);
    mfgActAs($this, $stranger, $this->otherTenant);

    $this->getJson("/api/v1/mps/horizons/{$plan['horizon']}/matrix")->assertNotFound();
    $this->postJson("/api/v1/mps/horizons/{$plan['horizon']}/recalculate")->assertNotFound();
    expect($this->getJson('/api/v1/mps/horizons')->json('data'))->toBeEmpty();
});
