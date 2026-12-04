<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Modules\Inventory\Models\CycleCountPlan;
use Modules\Inventory\Models\InventoryCountSession;

require_once __DIR__.'/wms_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse();
    $this->bin = logisticsBin($this->warehouse);
});

test('the nightly command opens the sessions of due plans on behalf of the plan owner and never overlaps', function (): void {
    $item = logisticsItem(['tracking_type' => 'none', 'current_moving_average_cost' => '2']);
    wmsReceive($this->bin, $item, '10');

    $plan = $this->postJson('/api/v1/inventory/cycle-count-plans', ['warehouse_id' => $this->warehouse->id, 'name' => 'Nightly', 'interval_days' => 7])
        ->assertCreated()->json();

    expect(Artisan::call('inventory:run-due-cycle-counts', ['--tenant' => [(string) $this->tenant->id]]))->toBe(0);

    $sessions = InventoryCountSession::query()->where('cycle_count_plan_id', $plan['id'])->get();
    expect($sessions)->toHaveCount(1)
        ->and((string) $sessions->first()->created_by)->toBe((string) $this->user->id);

    // The plan is no longer due and its count is still open: a second run opens nothing.
    Artisan::call('inventory:run-due-cycle-counts', ['--tenant' => [(string) $this->tenant->id]]);

    expect(InventoryCountSession::query()->where('cycle_count_plan_id', $plan['id'])->count())->toBe(1);
});

test('inactive plans are skipped by the nightly command', function (): void {
    $item = logisticsItem(['tracking_type' => 'none', 'current_moving_average_cost' => '2']);
    wmsReceive($this->bin, $item, '10');

    $plan = $this->postJson('/api/v1/inventory/cycle-count-plans', ['warehouse_id' => $this->warehouse->id, 'name' => 'Off', 'interval_days' => 7])
        ->assertCreated()->json();
    CycleCountPlan::query()->whereKey($plan['id'])->update(['is_active' => false]);

    Artisan::call('inventory:run-due-cycle-counts', ['--tenant' => [(string) $this->tenant->id]]);

    expect(InventoryCountSession::query()->where('cycle_count_plan_id', $plan['id'])->count())->toBe(0);
});
