<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsWorkOrder;
use Modules\Cmms\Models\CmmsWorkOrderPart;
use Modules\Logistics\Services\WarehouseStockService;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cmmsSetUp($this);
    $this->assetId = cmAsset($this, 'WO-ASSET', 'machine');
});

test('a reported breakdown is a corrective work order stamped with the failure', function (): void {
    $failedAt = now()->subHours(2)->toIso8601String();

    $response = $this->postJson(CMMS_API.'/work-orders/breakdown', [
        'asset_id' => $this->assetId, 'title' => 'Line stopped', 'symptom' => 'Grinding noise', 'failure_mode' => 'Bearing seized', 'failed_at' => $failedAt,
    ])->assertCreated();

    $response->assertJsonPath('data.type', 'corrective')
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.priority', 'high')
        ->assertJsonPath('data.failure_mode', 'Bearing seized')
        ->assertJsonPath('data.allowed_transitions', ['scheduled', 'in_progress', 'cancelled']);

    expect($response->json('data.number'))->toStartWith('WO-'.now()->format('Y').'-')
        ->and($response->json('data.failed_at'))->not->toBeNull();
});

test('the workflow follows the status graph and refuses a jump', function (): void {
    $id = (string) $this->postJson(CMMS_API.'/work-orders', ['asset_id' => $this->assetId, 'title' => 'Draft job', 'status' => 'draft', 'type' => 'predictive'])->assertCreated()->json('data.id');

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed'])->assertStatus(422)->assertJsonPath('code', 'WORK_ORDER_INVALID_TRANSITION');

    foreach (['open', 'scheduled', 'in_progress', 'waiting_parts', 'in_progress', 'completed', 'closed'] as $status) {
        $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => $status, 'notes' => 'waiting for the bearing'])->assertOk()->assertJsonPath('data.status', $status);
    }

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'open'])->assertStatus(422);
    $this->putJson(CMMS_API."/work-orders/{$id}", ['title' => 'Late change'])->assertStatus(422)->assertJsonPath('code', 'WORK_ORDER_NOT_EDITABLE');
});

test('only a draft work order is deleted', function (): void {
    $draft = (string) $this->postJson(CMMS_API.'/work-orders', ['asset_id' => $this->assetId, 'title' => 'Draft', 'status' => 'draft'])->assertCreated()->json('data.id');
    $open = (string) $this->postJson(CMMS_API.'/work-orders', ['asset_id' => $this->assetId, 'title' => 'Open'])->assertCreated()->json('data.id');

    $this->deleteJson(CMMS_API."/work-orders/{$open}")->assertStatus(422)->assertJsonPath('code', 'WORK_ORDER_NOT_DRAFT');
    $this->deleteJson(CMMS_API."/work-orders/{$draft}")->assertOk();
});

test('the downtime is the time from the failure to the restoration', function (): void {
    $failed = now()->subHours(5)->startOfMinute();
    $restored = $failed->copy()->addMinutes(150);

    $id = cmFailure($this, $this->assetId, $failed->toIso8601String(), $restored->toIso8601String());

    $order = CmmsWorkOrder::query()->findOrFail($id);
    expect($order->downtime_minutes)->toBe(150)
        ->and($order->restored_at->equalTo($restored))->toBeTrue()
        ->and($order->completed_at)->not->toBeNull()
        ->and($order->root_cause)->toBe('Worn bearing');

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'closed'])->assertOk()->assertJsonPath('data.status', 'closed');
});

test('a restoration before the failure is refused', function (): void {
    $id = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Stop', 'failed_at' => now()->subHour()->toIso8601String()])->json('data.id');
    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'in_progress'])->assertOk();

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed', 'restored_at' => now()->subHours(3)->toIso8601String()])
        ->assertStatus(422)
        ->assertJsonPath('code', 'WORK_ORDER_RESTORED_BEFORE_FAILURE');
});

test('the asset is in maintenance while the repair runs and active again at the end', function (): void {
    $id = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Stop'])->json('data.id');

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'in_progress'])->assertOk();
    expect(CmmsAsset::query()->findOrFail($this->assetId)->operational_status->value)->toBe('in_maintenance');

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed'])->assertOk();
    expect(CmmsAsset::query()->findOrFail($this->assetId)->operational_status->value)->toBe('active');
});

test('the mandatory checklist steps block the completion until they have a result', function (): void {
    $planId = cmPlan($this, $this->assetId, ['tasks' => [
        ['title' => 'Check oil', 'task_type' => 'boolean'],
        ['title' => 'Temperature', 'task_type' => 'measurement', 'unit' => 'C', 'min_value' => 10, 'max_value' => 70],
        ['title' => 'Remarks', 'task_type' => 'text', 'is_required' => false],
    ]]);
    $id = (string) $this->postJson(CMMS_API."/plans/{$planId}/generate")->assertCreated()->json('data.id');
    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'in_progress'])->assertOk();

    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed'])->assertStatus(422)->assertJsonPath('code', 'WORK_ORDER_CHECKLIST_INCOMPLETE');

    $tasks = $this->getJson(CMMS_API."/work-orders/{$id}")->json('data.tasks');
    $this->postJson(CMMS_API."/work-orders/{$id}/tasks/{$tasks[0]['id']}/result", ['result_boolean' => true])->assertOk();
    $this->postJson(CMMS_API."/work-orders/{$id}/tasks/{$tasks[1]['id']}/result", ['result_value' => 95.5, 'notes' => 'too hot'])->assertOk();

    $done = $this->getJson(CMMS_API."/work-orders/{$id}")->json('data.tasks');
    expect($done[0]['is_ok'])->toBeTrue()->and($done[1]['is_ok'])->toBeFalse()->and($done[2]['completed_at'])->toBeNull();

    $this->postJson(CMMS_API."/work-orders/{$id}/tasks/{$tasks[1]['id']}/result", [])->assertStatus(422)->assertJsonPath('code', 'TASK_RESULT_REQUIRED');
    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed'])->assertOk();
});

test('the timer books labour time and the cost uses the hourly rate', function (): void {
    config(['cmms.default_hourly_labor_rate' => 60]);
    $id = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Stop'])->json('data.id');

    $this->postJson(CMMS_API."/work-orders/{$id}/timer/start")->assertOk();
    expect(CmmsWorkOrder::query()->findOrFail($id)->status->value)->toBe('in_progress');
    $this->postJson(CMMS_API."/work-orders/{$id}/timer/start")->assertStatus(422)->assertJsonPath('code', 'TIMER_ALREADY_RUNNING');

    $this->travel(90)->minutes();
    $this->postJson(CMMS_API."/work-orders/{$id}/timer/stop")->assertOk();
    $this->postJson(CMMS_API."/work-orders/{$id}/timer/stop")->assertStatus(422)->assertJsonPath('code', 'TIMER_NOT_RUNNING');

    $this->postJson(CMMS_API."/work-orders/{$id}/time-logs", ['started_at' => now()->subMinutes(30)->toIso8601String(), 'ended_at' => now()->toIso8601String(), 'notes' => 'Cleaning'])->assertCreated();

    $order = CmmsWorkOrder::query()->findOrFail($id);
    expect($order->labor_minutes)->toBe(120)
        ->and($order->labor_cost)->toEqual(120.0)
        ->and($order->total_cost)->toEqual(120.0);

    $this->postJson(CMMS_API."/work-orders/{$id}/time-logs", ['started_at' => now()->toIso8601String(), 'ended_at' => now()->subHour()->toIso8601String()])->assertStatus(422);
});

test('the completion stops a running timer', function (): void {
    $id = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Stop'])->json('data.id');
    $this->postJson(CMMS_API."/work-orders/{$id}/timer/start")->assertOk();

    $this->travel(30)->minutes();
    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'completed'])->assertOk();

    expect(CmmsWorkOrder::query()->findOrFail($id)->labor_minutes)->toBe(30);
});

test('the consumption of a part reduces the stock and costs the work order', function (): void {
    $id = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Stop'])->json('data.id');

    $this->postJson(CMMS_API."/work-orders/{$id}/parts", ['product_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'quantity' => 3])->assertCreated();
    $part = CmmsWorkOrderPart::query()->where('work_order_id', $id)->firstOrFail();

    $this->postJson(CMMS_API."/work-orders/{$id}/parts/{$part->id}/consume", ['quantity' => 2])->assertOk();
    $this->postJson(CMMS_API."/work-orders/{$id}/parts/{$part->id}/consume")->assertOk();

    $part->refresh();
    $order = CmmsWorkOrder::query()->findOrFail($id);

    expect((float) $part->quantity_consumed)->toBe(3.0)
        ->and($part->stock_movement_id)->not->toBeNull()
        ->and((float) $order->parts_cost)->toBe(37.5)
        ->and((float) $order->total_cost)->toBe(37.5);

    $stock = app(WarehouseStockService::class)->onHand((string) $this->warehouse->id, (string) $this->product->id);
    expect($stock)->toBe(17.0);

    $this->postJson(CMMS_API."/work-orders/{$id}/parts/{$part->id}/consume")->assertStatus(422)->assertJsonPath('code', 'PART_QUANTITY_INVALID');
});

test('a work order can be assigned and scheduled', function (): void {
    $technician = cmOtherUser($this);
    $id = (string) $this->postJson(CMMS_API.'/work-orders', ['asset_id' => $this->assetId, 'title' => 'Plan this'])->json('data.id');

    $this->postJson(CMMS_API."/work-orders/{$id}/assign", ['assigned_to_user_id' => (string) $technician->id, 'scheduled_for' => now()->addDay()->toIso8601String()])->assertOk()
        ->assertJsonPath('data.status', 'scheduled')
        ->assertJsonPath('data.assigned_to_user_id', (string) $technician->id);

    $this->getJson(CMMS_API.'/work-orders?assigned_to_user_id='.$technician->id.'&status=scheduled')->assertOk()->assertJsonPath('meta.total', 1);
});

test('the list filters by type, status, priority and overdue', function (): void {
    $this->postJson(CMMS_API.'/work-orders', ['asset_id' => $this->assetId, 'title' => 'A', 'type' => 'preventive', 'priority' => 'low', 'due_date' => now()->subDays(2)->toDateString()])->assertCreated();
    $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'B', 'priority' => 'emergency'])->assertCreated();

    $this->getJson(CMMS_API.'/work-orders?type=preventive')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CMMS_API.'/work-orders?priority=emergency')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CMMS_API.'/work-orders?overdue=1')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.title', 'A');
    $this->getJson(CMMS_API.'/work-orders')->assertOk()->assertJsonPath('data.0.title', 'B');
});
