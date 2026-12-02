<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Cmms\Models\CmmsMaintenancePlan;
use Modules\Cmms\Models\CmmsWorkOrder;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cmmsSetUp($this);
    $this->assetId = cmAsset($this, 'PM-ASSET', 'machine', null, ['meter_type' => 'operating_hours']);
});

test('a time plan derives its next due date from the start date', function (): void {
    $id = cmPlan($this, $this->assetId, ['time_interval' => 3, 'time_unit' => 'months', 'start_date' => '2028-01-31']);

    $this->getJson(CMMS_API."/plans/{$id}")->assertOk()
        ->assertJsonPath('data.next_due_date', '2028-04-30')
        ->assertJsonPath('data.next_due_reading', null);
});

test('a usage plan derives its next due reading from the meter of the asset', function (): void {
    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 120])->assertCreated();

    $id = cmPlan($this, $this->assetId, ['trigger_type' => 'usage', 'usage_interval' => 500, 'time_interval' => null, 'time_unit' => null]);

    $plan = $this->getJson(CMMS_API."/plans/{$id}")->assertOk()->assertJsonPath('data.next_due_date', null)->json('data');
    expect($plan['next_due_reading'])->toEqual(620);
});

test('a hybrid plan has both thresholds and a trigger without its interval is refused', function (): void {
    $id = cmPlan($this, $this->assetId, ['trigger_type' => 'hybrid', 'usage_interval' => 250, 'time_interval' => 6, 'time_unit' => 'months']);
    $plan = $this->getJson(CMMS_API."/plans/{$id}")->assertOk()->assertJsonPath('data.trigger_type', 'hybrid')->json('data');
    expect($plan['next_due_reading'])->toEqual(250)->and($plan['next_due_date'])->not->toBeNull();

    $this->postJson(CMMS_API.'/plans', ['code' => 'BAD', 'name' => 'Bad', 'asset_id' => $this->assetId, 'trigger_type' => 'usage'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'PLAN_TRIGGER_INCOMPLETE');
});

test('the checklist and the parts are stored with the plan and replaced on update', function (): void {
    $id = cmPlan($this, $this->assetId, [
        'safety_instructions' => 'Wear gloves',
        'loto_procedure' => 'Lock the main breaker',
        'required_skills' => ['electrician'],
        'tasks' => [
            ['title' => 'Check oil level', 'task_type' => 'boolean'],
            ['title' => 'Measure temperature', 'task_type' => 'measurement', 'unit' => 'C', 'min_value' => 10, 'max_value' => 70],
            ['title' => 'Notes', 'task_type' => 'text', 'is_required' => false],
        ],
        'parts' => [['product_id' => (string) $this->product->id, 'quantity' => 2]],
    ]);

    $plan = $this->getJson(CMMS_API."/plans/{$id}")->assertOk()->json('data');
    expect($plan['tasks'])->toHaveCount(3)
        ->and($plan['tasks'][1]['sequence'])->toBe(2)
        ->and($plan['parts'][0]['product']['sku'])->toBe('CM-BEARING')
        ->and($plan['required_skills'])->toBe(['electrician'])
        ->and($plan['loto_procedure'])->toBe('Lock the main breaker');

    $this->putJson(CMMS_API."/plans/{$id}", ['tasks' => [['title' => 'Only step', 'task_type' => 'boolean']], 'parts' => []])->assertOk()
        ->assertJsonCount(1, 'data.tasks')
        ->assertJsonCount(0, 'data.parts');
});

test('the scheduled command generates the preventive work order inside the advance notice and only once', function (): void {
    $id = cmPlan($this, $this->assetId, [
        'time_interval' => 1, 'time_unit' => 'months', 'advance_notice_days' => 5, 'start_date' => now()->subMonth()->addDays(3)->toDateString(),
        'tasks' => [['title' => 'Check oil level', 'task_type' => 'boolean']],
        'parts' => [['product_id' => (string) $this->product->id, 'quantity' => 2]],
    ]);

    $this->artisan('cmms:evaluate-maintenance-plans', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();
    $this->artisan('cmms:evaluate-maintenance-plans', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();

    $orders = CmmsWorkOrder::query()->where('plan_id', $id)->get();
    expect($orders)->toHaveCount(1)
        ->and($orders->first()->type->value)->toBe('preventive')
        ->and($orders->first()->status->value)->toBe('open');

    $detail = $this->getJson(CMMS_API."/work-orders/{$orders->first()->id}")->assertOk()->json('data');
    expect($detail['tasks'])->toHaveCount(1)->and($detail['parts'][0]['quantity_planned'])->toEqual(2);
});

test('a plan outside its advance notice generates nothing', function (): void {
    cmPlan($this, $this->assetId, ['time_interval' => 1, 'time_unit' => 'months', 'advance_notice_days' => 2, 'start_date' => now()->toDateString()]);

    $this->postJson(CMMS_API.'/plans/evaluate')->assertOk()->assertJsonPath('data.count', 0);
    expect(CmmsWorkOrder::query()->count())->toBe(0);
});

test('a meter reading over the threshold generates the work order of a usage plan at once', function (): void {
    $id = cmPlan($this, $this->assetId, ['trigger_type' => 'usage', 'usage_interval' => 500, 'time_interval' => null, 'time_unit' => null]);

    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 499])->assertCreated();
    expect(CmmsWorkOrder::query()->where('plan_id', $id)->count())->toBe(0);

    $this->postJson(CMMS_API.'/telemetry/readings', ['asset_code' => 'PM-ASSET', 'reading_value' => 505, 'source' => 'iot'])->assertCreated();
    expect(CmmsWorkOrder::query()->where('plan_id', $id)->count())->toBe(1);

    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 510])->assertCreated();
    expect(CmmsWorkOrder::query()->where('plan_id', $id)->count())->toBe(1);
});

test('a hybrid plan fires on whichever threshold comes first', function (): void {
    $id = cmPlan($this, $this->assetId, ['trigger_type' => 'hybrid', 'usage_interval' => 100, 'time_interval' => 12, 'time_unit' => 'months']);

    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 100])->assertCreated();

    expect(CmmsWorkOrder::query()->where('plan_id', $id)->count())->toBe(1);
});

test('completing the preventive work order moves the plan to its next cycle', function (): void {
    $id = cmPlan($this, $this->assetId, ['trigger_type' => 'usage', 'usage_interval' => 100, 'time_interval' => null, 'time_unit' => null]);
    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 110])->assertCreated();

    $order = CmmsWorkOrder::query()->where('plan_id', $id)->firstOrFail();
    $this->postJson(CMMS_API."/work-orders/{$order->id}/transition", ['to' => 'in_progress'])->assertOk();
    $this->postJson(CMMS_API."/work-orders/{$order->id}/transition", ['to' => 'completed'])->assertOk();

    $plan = CmmsMaintenancePlan::query()->findOrFail($id);
    expect((float) $plan->next_due_reading)->toBe(210.0)->and((float) $plan->last_completed_reading)->toBe(110.0);

    // the next cycle is generated again at 210
    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 215])->assertCreated();
    expect(CmmsWorkOrder::query()->where('plan_id', $id)->count())->toBe(2);
});

test('a plan can be generated by hand once and not while an order is open', function (): void {
    $id = cmPlan($this, $this->assetId);

    $this->postJson(CMMS_API."/plans/{$id}/generate")->assertCreated()->assertJsonPath('data.type', 'preventive');
    $this->postJson(CMMS_API."/plans/{$id}/generate")->assertStatus(422)->assertJsonPath('code', 'PLAN_HAS_OPEN_WORK_ORDER');
    $this->deleteJson(CMMS_API."/plans/{$id}")->assertStatus(422)->assertJsonPath('code', 'PLAN_HAS_OPEN_WORK_ORDER');
});

test('the calendar lists the schedule with its state', function (): void {
    $due = cmPlan($this, $this->assetId, ['code' => 'PM-DUE', 'time_interval' => 1, 'time_unit' => 'months', 'advance_notice_days' => 5, 'start_date' => now()->subMonth()->addDays(2)->toDateString()]);
    cmPlan($this, $this->assetId, ['code' => 'PM-LATER', 'time_interval' => 1, 'time_unit' => 'months', 'start_date' => now()->toDateString()]);

    $items = $this->getJson(CMMS_API.'/plans/calendar?from='.now()->startOfMonth()->toDateString().'&to='.now()->addMonths(2)->toDateString())->assertOk()->json('data');

    $byCode = collect($items)->keyBy('plan_code');
    expect($byCode['PM-DUE']['state'])->toBe('due')
        ->and($byCode['PM-LATER']['state'])->toBe('upcoming');

    $this->postJson(CMMS_API."/plans/{$due}/generate")->assertCreated();
    $generated = collect($this->getJson(CMMS_API.'/plans/calendar?from='.now()->startOfMonth()->toDateString().'&to='.now()->addMonths(2)->toDateString())->json('data'))->keyBy('plan_code');
    expect($generated['PM-DUE']['state'])->toBe('generated');
});
