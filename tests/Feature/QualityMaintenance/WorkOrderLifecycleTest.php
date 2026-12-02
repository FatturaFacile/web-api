<?php

declare(strict_types=1);

use App\Models\Product;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    qmcSetUp($this);
    $this->asset = qmcAsset($this, ['name' => 'Press']);
    $this->assetId = (string) $this->asset->id;
});

function qmcAssetStatus(string $assetId): string
{
    return (string) FixedAsset::query()->findOrFail($assetId)->status;
}

function qmcProfileStatus(object $test, string $assetId): string
{
    return (string) $test->getJson(QMC_API.'/assets/'.$assetId.'/profile')->assertOk()->json('data.operational_status');
}

test('a work order is opened with tasks and technicians and read back', function (): void {
    $workOrder = $this->postJson(QMC_API.'/work-orders', [
        'asset_id' => $this->assetId, 'kind' => 'corrective', 'title' => 'Replace the bearing', 'priority' => 'high', 'symptom' => 'Grinding noise', 'failure_code' => 'BRG-01',
        'scheduled_date' => now()->addDays(2)->toDateString(), 'technician_ids' => [(string) $this->actor->id],
        'tasks' => [['title' => 'Open the cover', 'is_required' => true], ['title' => 'Clean the housing', 'is_required' => false, 'notes' => 'Use solvent']],
    ])->assertCreated()
        ->assertJsonPath('data.kind', 'corrective')
        ->assertJsonPath('data.maintenance_type', 'corrective')
        ->assertJsonPath('data.status', 'scheduled')
        ->assertJsonPath('data.base_status', 'scheduled')
        ->assertJsonPath('data.priority', 'high')
        ->assertJsonPath('data.title', 'Replace the bearing')
        ->assertJsonPath('data.symptom', 'Grinding noise')
        ->assertJsonPath('data.failure_code', 'BRG-01')
        ->assertJsonPath('data.scheduled_date', now()->addDays(2)->toDateString())
        ->assertJsonPath('data.stops_asset', true)
        ->assertJsonPath('data.asset.id', $this->assetId)
        ->assertJsonPath('data.asset.name', 'Press')
        ->assertJsonPath('data.technicians.0.user_id', (string) $this->actor->id)
        ->assertJsonPath('data.tasks_total', 2)
        ->assertJsonPath('data.tasks_done', 0)
        ->assertJsonPath('data.required_tasks_pending', 1)
        ->assertJsonPath('data.tasks.1.notes', 'Use solvent')
        ->assertJsonPath('data.is_overdue', false)
        ->json('data');

    expect($workOrder['work_order_number'])->toStartWith('MWO-');

    // A corrective work order takes the asset out of service for the maintenance.
    expect(qmcAssetStatus($this->assetId))->toBe('under_maintenance');

    $this->getJson(QMC_API.'/work-orders/'.$workOrder['id'])->assertOk()->assertJsonPath('data.id', $workOrder['id'])->assertJsonCount(2, 'data.tasks');
    $this->getJson(QMC_API.'/work-orders/'.Str::uuid())->assertNotFound();
});

test('the work order is validated', function (): void {
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId]), 'kind');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId, 'kind' => 'magic']), 'kind');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['kind' => 'preventive']), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => (string) Str::uuid(), 'kind' => 'preventive']), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId, 'kind' => 'preventive', 'priority' => 'urgent']), 'priority');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId, 'kind' => 'preventive', 'tasks' => [['is_required' => true]]]), 'tasks.0.title');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId, 'kind' => 'preventive', 'technician_ids' => [(string) Str::uuid()]]), 'technician_ids.0');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId, 'kind' => 'preventive', 'plan_id' => (string) Str::uuid()]), 'plan_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $this->assetId, 'kind' => 'preventive', 'estimated_cost' => -1]), 'estimated_cost');

    expect(MaintenanceWorkOrder::query()->count())->toBe(0);
});

test('every kind maps to a maintenance type of the asset module', function (string $kind, string $type): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, $kind);

    expect($workOrder['kind'])->toBe($kind)->and($workOrder['maintenance_type'])->toBe($type);
})->with([
    'preventive' => ['preventive', 'preventive'],
    'predictive' => ['predictive', 'predictive'],
    'corrective' => ['corrective', 'corrective'],
    'breakdown' => ['breakdown', 'emergency'],
    'calibration' => ['calibration', 'calibration'],
    'safety and compliance' => ['safety_compliance', 'preventive'],
]);

test('a breakdown is critical by default and puts the plant asset in the breakdown status until it is repaired', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'breakdown', ['symptom' => 'Hydraulic leak']);

    expect($workOrder['priority'])->toBe('critical')->and($workOrder['stops_asset'])->toBeTrue();
    expect(qmcProfileStatus($this, $this->assetId))->toBe('breakdown')->and(qmcAssetStatus($this->assetId))->toBe('under_maintenance');

    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start')->assertOk()->assertJsonPath('data.status', 'in_progress');
    expect(qmcProfileStatus($this, $this->assetId))->toBe('breakdown');
});

test('a work order is started once, its tasks are completed and the work order is completed with its costs and failure analysis', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'corrective', [
        'tasks' => [['title' => 'Open the cover', 'is_required' => true], ['title' => 'Clean the housing', 'is_required' => false]],
    ]);
    $id = $workOrder['id'];

    $this->postJson(QMC_API.'/work-orders/'.$id.'/start')->assertOk()->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.base_status', 'in_progress');
    expect(MaintenanceWorkOrder::query()->findOrFail($id)->started_at)->not->toBeNull()->and(qmcProfileStatus($this, $this->assetId))->toBe('under_maintenance');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/start'), 'status');

    // The required task is still open: completion is refused (also when the optional one is done) and nothing changes.
    $tasks = $this->getJson(QMC_API.'/work-orders/'.$id)->assertOk()->json('data.tasks');
    $required = collect($tasks)->firstWhere('is_required', true);
    $optional = collect($tasks)->firstWhere('is_required', false);

    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/complete', ['downtime_hours' => 1]), 'tasks');
    $this->postJson(QMC_API.'/work-orders/'.$id.'/tasks/'.$optional['id'].'/toggle')->assertOk()->assertJsonPath('data.tasks_done', 1)->assertJsonPath('data.required_tasks_pending', 1);
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/complete', ['downtime_hours' => 1]), 'tasks');
    $this->getJson(QMC_API.'/work-orders/'.$id)->assertOk()->assertJsonPath('data.status', 'in_progress');

    // A task toggles back when it is marked twice.
    $this->postJson(QMC_API.'/work-orders/'.$id.'/tasks/'.$optional['id'].'/toggle', ['notes' => 'Not needed'])->assertOk()->assertJsonPath('data.tasks_done', 0);
    $done = $this->postJson(QMC_API.'/work-orders/'.$id.'/tasks/'.$required['id'].'/toggle', ['notes' => 'Cover removed'])->assertOk()
        ->assertJsonPath('data.tasks_done', 1)->assertJsonPath('data.required_tasks_pending', 0)->json('data.tasks');
    expect(collect($done)->firstWhere('id', $required['id'])['done_by'])->toBe((string) $this->actor->id)
        ->and(collect($done)->firstWhere('id', $required['id'])['notes'])->toBe('Cover removed');

    $completed = $this->postJson(QMC_API.'/work-orders/'.$id.'/complete', [
        'labor_cost' => 100, 'parts_cost' => 40, 'external_service_cost' => 10, 'downtime_hours' => 2, 'cause' => 'Worn bearing', 'remedy' => 'Bearing replaced', 'failure_code' => 'BRG-02',
        'resolution_notes' => 'Replaced and tested',
    ])->assertOk()
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.base_status', 'completed')
        ->assertJsonPath('data.cause', 'Worn bearing')
        ->assertJsonPath('data.remedy', 'Bearing replaced')
        ->assertJsonPath('data.failure_code', 'BRG-02')
        ->assertJsonPath('data.resolution_notes', 'Replaced and tested')
        ->json('data');

    expect($completed['completed_at'])->not->toBeNull()
        ->and($completed['downtime_hours'])->toEqual(2.0)
        ->and($completed['labor_cost'])->toEqual(100.0)
        ->and($completed['parts_cost'])->toEqual(40.0)
        ->and($completed['external_service_cost'])->toEqual(10.0)
        ->and($completed['total_cost'])->toEqual(150.0);

    // The asset is back in service and the plant profile operational.
    expect(qmcAssetStatus($this->assetId))->toBe('active')->and(qmcProfileStatus($this, $this->assetId))->toBe('operational');

    // A completed work order takes no more work.
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/complete'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/start'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/tasks/'.$optional['id'].'/toggle'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/downtime', ['minutes' => 10]), 'status');
    qmcAssertInvalid($this->putJson(QMC_API.'/work-orders/'.$id.'/details', ['cause' => 'Changed']), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/cancel'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/wait-parts'), 'status');
});

test('a task of another work order cannot be toggled', function (): void {
    $first = qmcWorkOrder($this, $this->assetId, 'preventive', ['tasks' => [['title' => 'One']]]);
    $second = qmcWorkOrder($this, $this->assetId, 'preventive', ['tasks' => [['title' => 'Two']]]);
    $taskOfSecond = $this->getJson(QMC_API.'/work-orders/'.$second['id'])->assertOk()->json('data.tasks.0.id');

    $this->postJson(QMC_API.'/work-orders/'.$first['id'].'/tasks/'.$taskOfSecond.'/toggle')->assertNotFound();
});

test('a completed work order is verified once', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'preventive');
    $id = $workOrder['id'];

    // Only a completed work order can be verified.
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/verify'), 'status');

    $this->postJson(QMC_API.'/work-orders/'.$id.'/start', ['stops_asset' => false])->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$id.'/complete', ['downtime_hours' => 0])->assertOk()->assertJsonPath('data.status', 'completed')->assertJsonPath('data.verified_at', null);

    $this->postJson(QMC_API.'/work-orders/'.$id.'/verify')->assertOk()
        ->assertJsonPath('data.status', 'verified')
        ->assertJsonPath('data.base_status', 'completed')
        ->assertJsonPath('data.verified_by', (string) $this->actor->id);

    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/verify'), 'status');
    $this->getJson(QMC_API.'/work-orders?status=verified')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/work-orders?status=completed')->assertOk()->assertJsonCount(0, 'data');
});

test('a breakdown records the measured downtime and the repair puts the asset back in operation', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'breakdown', ['symptom' => 'Hydraulic leak']);
    $id = $workOrder['id'];

    $this->postJson(QMC_API.'/work-orders/'.$id.'/start')->assertOk();

    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/downtime', ['minutes' => 0]), 'minutes');
    $this->postJson(QMC_API.'/work-orders/'.$id.'/downtime', ['minutes' => 90])->assertOk()->assertJsonPath('data.manual_downtime_minutes', 90);
    $this->postJson(QMC_API.'/work-orders/'.$id.'/downtime', ['minutes' => 30])->assertOk()->assertJsonPath('data.manual_downtime_minutes', 120);

    // No explicit downtime: the greater of the elapsed time and the measured log (here 120 minutes) is recorded.
    $this->postJson(QMC_API.'/work-orders/'.$id.'/complete', ['cause' => 'Seal worn out', 'remedy' => 'Seal replaced', 'failure_code' => 'HYD-SEAL'])->assertOk()
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.downtime_hours', 2.0)
        ->assertJsonPath('data.cause', 'Seal worn out');

    expect(qmcAssetStatus($this->assetId))->toBe('active')->and(qmcProfileStatus($this, $this->assetId))->toBe('operational');
});

test('the elapsed time of a stopping work order counts as downtime when it is greater than the measured log', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'breakdown');
    $id = $workOrder['id'];

    $this->postJson(QMC_API.'/work-orders/'.$id.'/start')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$id.'/downtime', ['minutes' => 30])->assertOk();

    $this->travel(300)->minutes();

    $this->postJson(QMC_API.'/work-orders/'.$id.'/complete')->assertOk()->assertJsonPath('data.downtime_hours', 5.0);
});

test('an explicit downtime replaces the measured log', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'breakdown');
    $id = $workOrder['id'];

    $this->postJson(QMC_API.'/work-orders/'.$id.'/start')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$id.'/downtime', ['minutes' => 120])->assertOk();

    $this->postJson(QMC_API.'/work-orders/'.$id.'/complete', ['downtime_hours' => 1.5])->assertOk()->assertJsonPath('data.downtime_hours', 1.5);
});

test('another work order that keeps the asset stopped keeps its status until it is done too', function (): void {
    $first = qmcWorkOrder($this, $this->assetId, 'breakdown');
    $second = qmcWorkOrder($this, $this->assetId, 'corrective');

    $this->postJson(QMC_API.'/work-orders/'.$first['id'].'/start')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$first['id'].'/complete', ['downtime_hours' => 1])->assertOk();

    // The corrective work order is still open and stops the asset.
    expect(qmcAssetStatus($this->assetId))->toBe('under_maintenance');

    $this->postJson(QMC_API.'/work-orders/'.$second['id'].'/cancel')->assertOk();
    expect(qmcAssetStatus($this->assetId))->toBe('active')->and(qmcProfileStatus($this, $this->assetId))->toBe('operational');
});

test('a work order waits for spare parts, resumes when a part is issued and cannot be cancelled afterwards', function (): void {
    $product = Product::create(['sku' => 'SP-'.Str::random(6), 'name' => 'Seal kit', 'unit_measure' => 'PZ']);
    $product->forceFill(['track_inventory' => false, 'cost_price' => 12.5])->save();

    $workOrder = qmcWorkOrder($this, $this->assetId, 'corrective');
    $id = $workOrder['id'];

    // Only a work order in progress can wait.
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/wait-parts'), 'status');

    $this->postJson(QMC_API.'/work-orders/'.$id.'/start')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$id.'/wait-parts')->assertOk()->assertJsonPath('data.status', 'waiting_parts')->assertJsonPath('data.base_status', 'in_progress');
    expect($this->getJson(QMC_API.'/work-orders/'.$id)->json('data.waiting_parts_since'))->not->toBeNull();

    $this->getJson(QMC_API.'/work-orders?status=waiting_parts')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/work-orders?status=in_progress')->assertOk()->assertJsonCount(0, 'data');

    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/parts', []), 'product_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/parts', ['product_id' => (string) $product->id, 'quantity' => 0]), 'quantity');

    $issued = $this->postJson(QMC_API.'/work-orders/'.$id.'/parts', ['product_id' => (string) $product->id, 'quantity' => 2])->assertCreated()
        ->assertJsonPath('data.status', 'in_progress')
        ->assertJsonPath('data.waiting_parts_since', null)
        ->assertJsonCount(1, 'data.parts')
        ->assertJsonPath('data.parts.0.product_id', (string) $product->id)
        ->assertJsonPath('data.parts.0.product_name', 'Seal kit')
        ->json('data');

    expect($issued['parts'][0]['quantity'])->toEqual(2.0)->and($issued['parts'][0]['total_cost'])->toEqual(25.0)->and($issued['parts_cost'])->toEqual(25.0);

    // A work order with issued parts is completed, not cancelled.
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$id.'/cancel'), 'status');

    $this->postJson(QMC_API.'/work-orders/'.$id.'/complete', ['labor_cost' => 75, 'downtime_hours' => 1])->assertOk()->assertJsonPath('data.status', 'completed')->assertJsonPath('data.total_cost', 100.0);
});

test('a work order can be completed while it waits for parts', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'corrective');
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/wait-parts')->assertOk();

    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/complete', ['downtime_hours' => 1])->assertOk()->assertJsonPath('data.status', 'completed')->assertJsonPath('data.waiting_parts_since', null);
});

test('a cancelled work order releases the asset and takes no more work', function (): void {
    $workOrder = qmcWorkOrder($this, $this->assetId, 'corrective');
    expect(qmcAssetStatus($this->assetId))->toBe('under_maintenance');

    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/cancel', ['reason' => 'Duplicate request'])->assertOk()
        ->assertJsonPath('data.status', 'cancelled')->assertJsonPath('data.resolution_notes', 'Duplicate request');

    expect(qmcAssetStatus($this->assetId))->toBe('active')->and(qmcProfileStatus($this, $this->assetId))->toBe('operational');

    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/cancel'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/complete'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start'), 'status');
    $this->getJson(QMC_API.'/work-orders?status=cancelled')->assertOk()->assertJsonCount(1, 'data');
});

test('a draft work order is shown as a draft until it is started and its details can be changed while it is open', function (): void {
    $draft = qmcWorkOrder($this, $this->assetId, 'preventive', ['draft' => true, 'title' => 'Draft job']);

    expect($draft['status'])->toBe('draft')->and($draft['base_status'])->toBe('scheduled');
    $this->getJson(QMC_API.'/work-orders?status=draft')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/work-orders?status=scheduled')->assertOk()->assertJsonCount(0, 'data');

    $this->putJson(QMC_API.'/work-orders/'.$draft['id'].'/details', [
        'title' => 'Renamed job', 'priority' => 'low', 'cause' => 'Planned', 'technician_ids' => [(string) $this->actor->id], 'problem_description' => 'Routine',
    ])->assertOk()
        ->assertJsonPath('data.title', 'Renamed job')
        ->assertJsonPath('data.priority', 'low')
        ->assertJsonPath('data.cause', 'Planned')
        ->assertJsonPath('data.problem_description', 'Routine')
        ->assertJsonPath('data.technicians.0.user_id', (string) $this->actor->id);

    // The asset and the kind of an existing work order are fixed.
    qmcAssertInvalid($this->putJson(QMC_API.'/work-orders/'.$draft['id'].'/details', ['asset_id' => (string) Str::uuid()]), 'asset_id');
    qmcAssertInvalid($this->putJson(QMC_API.'/work-orders/'.$draft['id'].'/details', ['kind' => 'breakdown']), 'kind');
    qmcAssertInvalid($this->putJson(QMC_API.'/work-orders/'.$draft['id'].'/details', ['priority' => 'urgent']), 'priority');

    $this->postJson(QMC_API.'/work-orders/'.$draft['id'].'/start', ['stops_asset' => false])->assertOk()->assertJsonPath('data.status', 'in_progress');
});

test('the board groups the work orders by their effective status', function (): void {
    $draft = qmcWorkOrder($this, $this->assetId, 'preventive', ['draft' => true]);
    $scheduled = qmcWorkOrder($this, $this->assetId, 'preventive');
    $running = qmcWorkOrder($this, $this->assetId, 'preventive');
    $waiting = qmcWorkOrder($this, $this->assetId, 'preventive');
    $completed = qmcWorkOrder($this, $this->assetId, 'preventive');
    $verified = qmcWorkOrder($this, $this->assetId, 'preventive');
    $cancelled = qmcWorkOrder($this, $this->assetId, 'preventive');

    foreach ([$running, $waiting, $completed, $verified] as $workOrder) {
        $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start', ['stops_asset' => false])->assertOk();
    }

    $this->postJson(QMC_API.'/work-orders/'.$waiting['id'].'/wait-parts')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$completed['id'].'/complete', ['downtime_hours' => 0])->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$verified['id'].'/complete', ['downtime_hours' => 0])->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$verified['id'].'/verify')->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$cancelled['id'].'/cancel')->assertOk();

    $board = $this->getJson(QMC_API.'/work-orders?group_by=status')->assertOk()->json('data');

    expect(array_keys($board))->toBe(['draft', 'scheduled', 'in_progress', 'waiting_parts', 'completed', 'verified', 'cancelled']);

    foreach ([['draft', $draft], ['scheduled', $scheduled], ['in_progress', $running], ['waiting_parts', $waiting], ['completed', $completed], ['verified', $verified], ['cancelled', $cancelled]] as [$status, $workOrder]) {
        expect(array_column($board[$status], 'id'))->toBe([$workOrder['id']]);
    }

    qmcAssertInvalid($this->getJson(QMC_API.'/work-orders?group_by=asset'), 'group_by');
});

test('work orders are listed with filters and the overdue ones are flagged', function (): void {
    $late = qmcWorkOrder($this, $this->assetId, 'preventive', ['title' => 'Greasing', 'scheduled_date' => now()->subDays(2)->toDateString(), 'priority' => 'low']);
    $planned = qmcWorkOrder($this, $this->assetId, 'corrective', [
        'title' => 'Motor swap', 'scheduled_date' => now()->addDays(5)->toDateString(), 'priority' => 'high', 'technician_ids' => [(string) $this->actor->id], 'problem_description' => 'Overheating',
    ]);
    $otherAsset = qmcAsset($this, ['name' => 'Lathe']);
    $elsewhere = qmcWorkOrder($this, (string) $otherAsset->id, 'calibration', ['title' => 'Calibrate the lathe', 'scheduled_date' => now()->addDays(10)->toDateString()]);

    $this->getJson(QMC_API.'/work-orders')->assertOk()->assertJsonCount(3, 'data')->assertJsonPath('meta.total', 3)->assertJsonPath('data.0.id', $late['id'])->assertJsonPath('data.0.is_overdue', true);
    $this->getJson(QMC_API.'/work-orders?overdue=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $late['id']);
    $this->getJson(QMC_API.'/work-orders?kind=corrective')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $planned['id']);
    $this->getJson(QMC_API.'/work-orders?kind=calibration')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $elsewhere['id']);
    $this->getJson(QMC_API.'/work-orders?priority=high')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $planned['id']);
    $this->getJson(QMC_API.'/work-orders?asset_id='.$otherAsset->id)->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $elsewhere['id']);
    $this->getJson(QMC_API.'/work-orders?assignee_id='.$this->actor->id)->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $planned['id']);
    $this->getJson(QMC_API.'/work-orders?from='.now()->addDay()->toDateString().'&to='.now()->addDays(7)->toDateString())->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $planned['id']);
    $this->getJson(QMC_API.'/work-orders?q=motor')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/work-orders?q=overheating')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/work-orders?status=scheduled')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(QMC_API.'/work-orders?per_page=2')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.last_page', 2);
});

test('completing the work order of a plan moves the plan to its next due date', function (): void {
    $plan = qmcMaintenancePlan($this, $this->assetId, ['recurrence_unit' => 'monthly', 'next_due_date' => now()->subDay()->toDateString(), 'checklist' => [['title' => 'Grease the guides', 'required' => true]]]);

    $workOrder = $this->postJson(QMC_API.'/plans/'.$plan['id'].'/generate-work-order')->assertCreated()->json('data');
    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()->assertJsonPath('data.is_due', true)->assertJsonPath('data.has_open_work_order', true);

    qmcDoTasks($this, $workOrder['id']);
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start', ['stops_asset' => false])->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/complete', ['downtime_hours' => 0])->assertOk()->assertJsonPath('data.status', 'completed');

    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()
        ->assertJsonPath('data.last_executed_date', now()->toDateString())
        ->assertJsonPath('data.next_due_date', now()->addDays(30)->toDateString())
        ->assertJsonPath('data.is_due', false)
        ->assertJsonPath('data.has_open_work_order', false);

    expect(MaintenancePlan::query()->findOrFail($plan['id'])->last_executed_date->toDateString())->toBe(now()->toDateString());
});

test('completing the work order of a meter plan moves the next due meter and records the meter reading', function (): void {
    $this->postJson(QMC_API.'/assets/'.$this->assetId.'/meter', ['operating_hours' => 100])->assertOk();
    $plan = qmcMaintenancePlan($this, $this->assetId, ['trigger_type' => 'meter', 'meter_code' => 'hours', 'meter_interval_units' => 500, 'checklist' => [['title' => 'Change the oil', 'required' => true]]]);
    expect($plan['next_due_meter'])->toEqual(600.0);

    $workOrder = $this->postJson(QMC_API.'/plans/'.$plan['id'].'/generate-work-order')->assertCreated()->json('data');
    qmcDoTasks($this, $workOrder['id']);
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/start', ['stops_asset' => false])->assertOk();

    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/complete', ['downtime_hours' => 0, 'meter_reading' => -1]), 'meter_reading');
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/complete', ['downtime_hours' => 0, 'meter_reading' => 650])->assertOk();

    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()
        ->assertJsonPath('data.last_meter_reading', 650.0)
        ->assertJsonPath('data.next_due_meter', 1150.0)
        ->assertJsonPath('data.current_meter', 650.0)
        ->assertJsonPath('data.is_due', false);
});

test('the work order of a plan of the asset module without extension is shown and listed too', function (): void {
    // A work order opened by the asset module itself (no quality-maintenance detail) still shows in the list with the kind of its maintenance type.
    $plain = MaintenanceWorkOrder::factory()->create(['tenant_id' => $this->tenant->id, 'asset_id' => $this->assetId, 'maintenance_type' => 'emergency', 'status' => 'scheduled', 'priority' => 'critical']);

    $this->getJson(QMC_API.'/work-orders?kind=breakdown')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $plain->id)->assertJsonPath('data.0.kind', 'breakdown')->assertJsonPath('data.0.status', 'scheduled');
});
