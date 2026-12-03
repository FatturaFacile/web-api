<?php

declare(strict_types=1);

use App\Models\StockMovement;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\IndustrialEam\Models\EamCapacityBlock;
use Modules\IndustrialEam\Models\EamRegisterEntry;
use Modules\IndustrialEam\Models\EamWorkOrder;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
    $this->assetId = eamAsset($this, 'WO-1', 'machine', null, ['criticality_class' => 'B_Important']);
});

afterEach(function (): void {
    eamThaw();
});

function eamAssetStatus(object $test, ?string $assetId = null): string
{
    return (string) $test->getJson(EAM_API.'/assets/'.($assetId ?? $test->assetId))->assertOk()->json('data.status');
}

/**
 * @return list<EamCapacityBlock>
 */
function eamBlocksOf(string $workOrderId): array
{
    return EamCapacityBlock::query()->withoutGlobalScopes()->where('work_order_id', $workOrderId)->orderBy('starts_at')->get()->all();
}

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Workflow
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('walks a breakdown through the whole lifecycle', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $id = eamBreakdown($this, $this->assetId);

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'Open');

    $this->postJson(EAM_API."/work-orders/{$id}/assign", ['assigned_technician_id' => (string) $technician->id])->assertOk()
        ->assertJsonPath('data.status', 'Assigned')
        ->assertJsonPath('data.assigned_technician_name', $technician->name);

    eamFreeze('2027-07-01 08:05:00');
    eamSignLoto($this, $id)->assertJsonPath('data.status', 'LotoLocked');

    eamFreeze('2027-07-01 08:10:00');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk()->assertJsonPath('data.status', 'InProgress');

    $this->postJson(EAM_API."/work-orders/{$id}/pending-parts")->assertOk()->assertJsonPath('data.status', 'PendingParts');
    expect(eamAssetStatus($this))->toBe('breakdown_stopped');

    // The parts arrive: the work resumes where it was, with the first start stamp.
    eamFreeze('2027-07-01 09:00:00');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk()
        ->assertJsonPath('data.status', 'InProgress')
        ->assertJsonPath('data.started_at', CarbonImmutable::parse('2027-07-01 08:10:00')->toIso8601String());

    eamFreeze('2027-07-01 10:00:00');
    eamComplete($this, $id)->assertOk()->assertJsonPath('data.status', 'Completed');
    expect(eamAssetStatus($this))->toBe('operational');

    eamFreeze('2027-07-02 08:00:00');
    $this->postJson(EAM_API."/work-orders/{$id}/verify-close")->assertOk()
        ->assertJsonPath('data.status', 'VerifiedClosed')
        ->assertJsonPath('data.verified_at', CarbonImmutable::parse('2027-07-02 08:00:00')->toIso8601String());

    $order = EamWorkOrder::query()->withoutGlobalScopes()->findOrFail($id);
    expect($order->completed_at?->equalTo(CarbonImmutable::parse('2027-07-01 10:00:00')))->toBeTrue();
});

it('refuses transitions the status graph does not allow', function (): void {
    $open = eamManualOrder($this, $this->assetId);

    // Open cannot jump to the end or to the parts wait.
    $response = eamComplete($this, $open);
    eamAssertProblem($response, 409, 'invalid_transition');
    expect($response->json('context.from'))->toBe('Open')->and($response->json('context.to'))->toBe('Completed')
        ->and($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.invalid_transition', ['from' => 'Open', 'to' => 'Completed']));
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/pending-parts"), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/verify-close"), 409, 'invalid_transition');

    $this->postJson(EAM_API."/work-orders/{$open}/start")->assertOk();

    // In progress: no verification yet, no assignment, no second start.
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/verify-close"), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/assign", ['assigned_technician_id' => (string) $this->actor->id]), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/start"), 409, 'invalid_transition');

    eamComplete($this, $open)->assertOk();

    // Completed: only the verification follows.
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/start"), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/pending-parts"), 409, 'invalid_transition');
    eamAssertProblem(eamComplete($this, $open), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/cancel"), 409, 'invalid_transition');

    $this->postJson(EAM_API."/work-orders/{$open}/verify-close")->assertOk();

    // Verified and closed is final.
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/verify-close"), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/cancel"), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$open}/start"), 409, 'invalid_transition');

    // A cancelled order is final as well.
    $cancelled = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$cancelled}/cancel")->assertOk()->assertJsonPath('data.status', 'Cancelled');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$cancelled}/start"), 409, 'invalid_transition');
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$cancelled}/cancel"), 409, 'invalid_transition');
});

it('numbers the work orders in sequence per year', function (): void {
    eamFreeze('2027-07-01 08:00:00');

    $first = eamManualOrder($this, $this->assetId);
    $second = eamManualOrder($this, $this->assetId);

    $this->getJson(EAM_API."/work-orders/{$first}")->assertOk()->assertJsonPath('data.work_order_number', 'EAM-2027-000001');
    $this->getJson(EAM_API."/work-orders/{$second}")->assertOk()->assertJsonPath('data.work_order_number', 'EAM-2027-000002');

    eamFreeze('2028-01-03 08:00:00');
    $this->getJson(EAM_API.'/work-orders/'.eamManualOrder($this, $this->assetId))->assertOk()->assertJsonPath('data.work_order_number', 'EAM-2028-000001');
});

it('answers 404 to an unknown work order', function (): void {
    $this->getJson(EAM_API.'/work-orders/'.Str::uuid())->assertNotFound();
    $this->postJson(EAM_API.'/work-orders/'.Str::uuid().'/start')->assertNotFound();
    $this->getJson(EAM_API.'/work-orders/not-a-uuid')->assertNotFound();
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Spare parts
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('records spare parts only while the work is in progress', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $payload = ['parts' => [['warehouse_item_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'consumed_qty' => 3]]];

    $response = $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", $payload);
    eamAssertProblem($response, 422, 'work_order_not_in_progress');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.work_order_not_in_progress', ['status' => 'Open']));

    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", $payload)->assertOk()
        ->assertJsonCount(1, 'data.spare_parts')
        ->assertJsonPath('data.spare_parts.0.warehouse_item_id', (string) $this->product->id)
        ->assertJsonPath('data.spare_parts.0.consumed_qty', 3.0)
        ->assertJsonPath('data.spare_parts.0.reserved_qty', 0.0)
        ->assertJsonPath('data.spare_parts.0.unit_cost', 12.5)
        ->assertJsonPath('data.spare_parts.0.sku', 'EAM-BEARING')
        ->assertJsonPath('data.spare_parts_total_cost', 37.5);

    // It is also allowed while the order waits for parts.
    $this->postJson(EAM_API."/work-orders/{$id}/pending-parts")->assertOk();
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", $payload)->assertOk()
        ->assertJsonCount(1, 'data.spare_parts')
        ->assertJsonPath('data.spare_parts.0.consumed_qty', 6.0)
        ->assertJsonPath('data.spare_parts_total_cost', 75.0);

    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    eamComplete($this, $id)->assertOk();

    // The work is over: no more parts.
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$id}/consume-parts", $payload), 422, 'work_order_not_in_progress');
});

it('books the stock outbound movement when the order is completed, not before', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => [['warehouse_item_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'consumed_qty' => 5]]])->assertOk();

    expect(eamOnHand($this))->toBe(20.0)
        ->and(StockMovement::query()->withoutGlobalScopes()->where('reference_id', $id)->count())->toBe(0);

    $response = eamComplete($this, $id, ['internal_labor_hours' => 0])->assertOk()
        ->assertJsonPath('data.spare_parts_total_cost', 62.5)
        ->assertJsonPath('data.total_cost', 62.5);

    expect(eamOnHand($this))->toBe(15.0)
        ->and(StockMovement::query()->withoutGlobalScopes()->where('reference_id', $id)->count())->toBe(1);

    $row = DB::table('ieam_work_order_spare_parts')->where('work_order_id', $id)->first();
    expect($row->stock_movement_id)->not->toBeNull()
        ->and((float) $row->reserved_qty)->toBe(0.0)
        ->and((float) $row->consumed_qty)->toBe(5.0)
        ->and($response->json('data.spare_parts.0.consumed_qty'))->toBe(5.0);
});

it('takes an explicit unit cost over the cost of the product', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => [['warehouse_item_id' => (string) $this->product->id, 'consumed_qty' => 2, 'unit_cost' => 20]]])->assertOk()
        ->assertJsonPath('data.spare_parts.0.unit_cost', 20.0)
        ->assertJsonPath('data.spare_parts_total_cost', 40.0);
});

it('validates the consumed parts', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", [])->assertStatus(422)->assertJsonValidationErrors(['parts']);
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => [['warehouse_item_id' => (string) $this->product->id, 'consumed_qty' => 0]]])->assertStatus(422)->assertJsonValidationErrors(['parts.0.consumed_qty']);
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => [['warehouse_item_id' => 'bearing', 'consumed_qty' => 1]]])->assertStatus(422)->assertJsonValidationErrors(['parts.0.warehouse_item_id']);
});

it('consumes from the reservation of a plan and releases what was not used', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    eamPlan($this, $this->assetId, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 4)]);
    eamSpare($this, $this->assetId, ['min_stock_threshold' => 5]);

    eamFreeze('2027-03-02 09:00:00');
    $id = (string) $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated')->json('data.generated.0.id');

    $this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonPath('data.0.reserved_qty', 4.0)->assertJsonPath('data.0.available_qty', 16.0)->assertJsonPath('data.0.on_hand', 20.0);

    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => [['warehouse_item_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'consumed_qty' => 1]]])->assertOk()
        ->assertJsonCount(1, 'data.spare_parts')
        ->assertJsonPath('data.spare_parts.0.reserved_qty', 4.0)
        ->assertJsonPath('data.spare_parts.0.consumed_qty', 1.0);

    eamComplete($this, $id, ['failure_code_iso14224' => null])->assertOk()
        ->assertJsonPath('data.spare_parts.0.reserved_qty', 0.0)
        ->assertJsonPath('data.spare_parts.0.consumed_qty', 1.0)
        ->assertJsonPath('data.spare_parts_total_cost', 12.5);

    expect(eamOnHand($this))->toBe(19.0);
    $this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonPath('data.0.reserved_qty', 0.0)->assertJsonPath('data.0.available_qty', 19.0)->assertJsonPath('data.0.on_hand', 19.0);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Completion
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('computes the downtime from the machine stop to the restart', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);

    eamFreeze('2027-07-01 08:10:00');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamFreeze('2027-07-01 10:15:00');
    $response = eamComplete($this, $id)->assertOk()
        ->assertJsonPath('data.actual_downtime_minutes', 135)
        ->assertJsonPath('data.running_downtime_minutes', 135)
        ->assertJsonPath('data.machine_restarted_at', CarbonImmutable::parse('2027-07-01 10:15:00')->toIso8601String());

    expect($response->json('data.machine_stopped_at'))->toBe(CarbonImmutable::parse('2027-07-01 08:00:00')->toIso8601String());
});

it('takes the restart stamp given by the technician', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamFreeze('2027-07-01 10:15:00');
    $restart = CarbonImmutable::parse('2027-07-01 09:30:00');
    eamComplete($this, $id, ['machine_restarted_at' => $restart->toIso8601String()])->assertOk()
        ->assertJsonPath('data.actual_downtime_minutes', 90)
        ->assertJsonPath('data.machine_restarted_at', $restart->toIso8601String());

    // The capacity block ends at the restart, not at the moment the paperwork was done.
    $block = eamBlocksOf($id)[0];
    expect($block->released_at?->equalTo($restart))->toBeTrue()->and($block->ends_at?->equalTo($restart))->toBeTrue();
});

it('rounds a partial minute of downtime up', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamFreeze('2027-07-01 08:01:30');
    eamComplete($this, $id)->assertOk()->assertJsonPath('data.actual_downtime_minutes', 2);
});

it('counts the downtime of a preventive order from its start', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamManualOrder($this, $this->assetId);

    eamFreeze('2027-07-01 08:10:00');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk()->assertJsonPath('data.machine_stopped_at', CarbonImmutable::parse('2027-07-01 08:10:00')->toIso8601String());
    expect(eamAssetStatus($this))->toBe('under_maintenance');

    eamFreeze('2027-07-01 09:00:00');
    eamComplete($this, $id)->assertOk()->assertJsonPath('data.actual_downtime_minutes', 50);
    expect(eamAssetStatus($this))->toBe('operational');
});

it('refuses a restart earlier than the machine stop', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamFreeze('2027-07-01 10:00:00');
    eamAssertProblem(eamComplete($this, $id, ['machine_restarted_at' => '2027-07-01T07:00:00+00:00']), 422, 'restart_before_stop');

    // Nothing was written: the work goes on.
    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'InProgress')->assertJsonPath('data.machine_restarted_at', null)->assertJsonPath('data.completed_at', null);
    expect(EamRegisterEntry::query()->withoutGlobalScopes()->count())->toBe(0);
});

it('prices the internal labor with the configured hourly rate', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamComplete($this, $id, ['internal_labor_hours' => 2.5, 'external_vendor_cost' => 200])->assertOk()
        ->assertJsonPath('data.internal_labor_hours', 2.5)
        ->assertJsonPath('data.internal_labor_cost', 112.5)
        ->assertJsonPath('data.external_vendor_cost', 200.0)
        ->assertJsonPath('data.total_cost', 312.5);
});

it('follows a changed hourly rate', function (): void {
    config(['eam.labor_rate_per_hour' => 60.0]);
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamComplete($this, $id, ['internal_labor_hours' => 2.5])->assertOk()->assertJsonPath('data.internal_labor_cost', 150.0);
});

it('takes an explicit labor cost over the hourly rate', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamComplete($this, $id, ['internal_labor_hours' => 2.5, 'internal_labor_cost' => 80])->assertOk()
        ->assertJsonPath('data.internal_labor_hours', 2.5)
        ->assertJsonPath('data.internal_labor_cost', 80.0)
        ->assertJsonPath('data.total_cost', 80.0);
});

it('needs a known ISO 14224 failure code to close a breakdown', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    $response = eamComplete($this, $id, ['failure_code_iso14224' => null]);
    eamAssertProblem($response, 422, 'failure_code_required');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.failure_code_required'));

    $response = eamComplete($this, $id, ['failure_code_iso14224' => 'FM-XXX']);
    eamAssertProblem($response, 422, 'failure_code_unknown');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.failure_code_unknown', ['code' => 'FM-XXX']));

    // Both refusals rolled everything back.
    $order = EamWorkOrder::query()->withoutGlobalScopes()->findOrFail($id);
    expect($order->status->value)->toBe('InProgress')->and($order->completed_at)->toBeNull()->and($order->operator_signature_hash)->toBeNull();
    expect(eamAssetStatus($this))->toBe('breakdown_stopped');

    eamComplete($this, $id, ['failure_code_iso14224' => 'FM-FTS'])->assertOk()->assertJsonPath('data.failure_code_iso14224', 'FM-FTS');
});

it('keeps the failure code given when the breakdown was reported', function (): void {
    $id = eamBreakdown($this, $this->assetId, ['failure_code_iso14224' => 'FM-ELF']);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamComplete($this, $id, ['failure_code_iso14224' => null])->assertOk()->assertJsonPath('data.failure_code_iso14224', 'FM-ELF');
});

it('does not need a failure code to close a preventive order but refuses an unknown one', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamAssertProblem(eamComplete($this, $id, ['failure_code_iso14224' => 'NOPE']), 422, 'failure_code_unknown');
    eamComplete($this, $id, ['failure_code_iso14224' => null])->assertOk()->assertJsonPath('data.failure_code_iso14224', null);
});

it('stores the operator and technician signatures as distinct sha-256 hashes', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    $response = eamComplete($this, $id, ['operator_signature' => 'Anna Verdi', 'technician_signature' => 'Luca Bianchi'])->assertOk();

    $operator = (string) $response->json('data.operator_signature_hash');
    $technician = (string) $response->json('data.technician_signature_hash');
    expect($operator)->toMatch('/^[a-f0-9]{64}$/')
        ->and($technician)->toMatch('/^[a-f0-9]{64}$/')
        ->and($operator)->not->toBe($technician);
    expect(json_encode($response->json('data')))->not->toContain('Anna Verdi')->not->toContain('Luca Bianchi');
});

it('validates the completion payload', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    $this->postJson(EAM_API."/work-orders/{$id}/complete", [])->assertStatus(422)->assertJsonValidationErrors(['internal_labor_hours', 'operator_signature', 'technician_signature']);
    $this->postJson(EAM_API."/work-orders/{$id}/complete", ['internal_labor_hours' => -1, 'operator_signature' => 'A', 'technician_signature' => 'B'])->assertStatus(422)
        ->assertJsonValidationErrors(['internal_labor_hours', 'operator_signature', 'technician_signature']);
    $this->postJson(EAM_API."/work-orders/{$id}/complete", ['internal_labor_hours' => 1, 'operator_signature' => 'AA', 'technician_signature' => 'BB', 'inspection_outcome' => 'Fine'])->assertStatus(422)
        ->assertJsonValidationErrors(['inspection_outcome']);

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'InProgress');
});

it('writes one safety register entry when the order is completed', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    expect(EamRegisterEntry::query()->withoutGlobalScopes()->count())->toBe(0);

    eamComplete($this, $id)->assertOk();

    $entries = EamRegisterEntry::query()->withoutGlobalScopes()->get();
    expect($entries)->toHaveCount(1)
        ->and((string) $entries[0]->work_order_id)->toBe($id)
        ->and((string) $entries[0]->asset_id)->toBe($this->assetId)
        ->and($entries[0]->jurisdiction->value)->toBe('IT_DLGS81')
        ->and($entries[0]->entry_hash)->toMatch('/^[a-f0-9]{64}$/')
        ->and($entries[0]->previous_hash)->toBeNull();

    $this->getJson(EAM_API.'/safety-register?jurisdiction=IT_DLGS81')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.work_order_id', $id);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Capacity and asset status
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('releases the capacity block and restores the asset when a breakdown is completed', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $workCenterId = (string) Str::uuid();
    $assetId = eamAsset($this, 'WO-CAP', 'machine', null, ['work_center_id' => $workCenterId]);
    $id = eamBreakdown($this, $assetId);

    $block = eamBlocksOf($id)[0];
    expect($block->released_at)->toBeNull()->and($block->ends_at)->toBeNull();
    expect(eamAssetStatus($this, $assetId))->toBe('breakdown_stopped');

    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    expect(eamAssetStatus($this, $assetId))->toBe('breakdown_stopped');

    eamFreeze('2027-07-01 09:00:00');
    eamComplete($this, $id)->assertOk();

    $blocks = eamBlocksOf($id);
    expect($blocks)->toHaveCount(1)
        ->and($blocks[0]->released_at?->equalTo(CarbonImmutable::parse('2027-07-01 09:00:00')))->toBeTrue()
        ->and($blocks[0]->ends_at?->equalTo(CarbonImmutable::parse('2027-07-01 09:00:00')))->toBeTrue()
        ->and($blocks[0]->work_center_id)->toBe($workCenterId);
    expect(eamAssetStatus($this, $assetId))->toBe('operational');
});

it('blocks the work center while a manual order runs and releases it at the end', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamManualOrder($this, $this->assetId);
    expect(eamBlocksOf($id))->toHaveCount(0);

    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    $blocks = eamBlocksOf($id);
    expect($blocks)->toHaveCount(1)->and($blocks[0]->kind->value)->toBe('planned_maintenance')->and($blocks[0]->ends_at)->toBeNull();

    eamFreeze('2027-07-01 08:45:00');
    eamComplete($this, $id)->assertOk();
    $released = eamBlocksOf($id);
    expect($released)->toHaveCount(1)->and($released[0]->released_at)->not->toBeNull()->and($released[0]->ends_at?->equalTo(CarbonImmutable::parse('2027-07-01 08:45:00')))->toBeTrue();
});

it('keeps the asset stopped while another breakdown order is still open', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $breakdown = eamBreakdown($this, $this->assetId);
    $manual = eamManualOrder($this, $this->assetId);

    $this->postJson(EAM_API."/work-orders/{$manual}/start")->assertOk();
    eamComplete($this, $manual)->assertOk();

    // The preventive work is done but the breakdown is not: the machine is not "operational" yet.
    expect(eamAssetStatus($this))->toBe('breakdown_stopped');

    $this->postJson(EAM_API."/work-orders/{$breakdown}/cancel")->assertOk();
    expect(eamAssetStatus($this))->toBe('operational');
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Cancellation
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('cancels a breakdown, releases the block and restores the asset', function (): void {
    eamFreeze('2027-07-01 08:00:00');
    $id = eamBreakdown($this, $this->assetId);
    expect(eamAssetStatus($this))->toBe('breakdown_stopped');

    eamFreeze('2027-07-01 08:20:00');
    $this->postJson(EAM_API."/work-orders/{$id}/cancel", ['reason' => 'False alarm: emergency stop was pressed'])->assertOk()->assertJsonPath('data.status', 'Cancelled');

    $order = EamWorkOrder::query()->withoutGlobalScopes()->findOrFail($id);
    expect($order->cancel_reason)->toBe('False alarm: emergency stop was pressed')
        ->and($order->cancelled_at?->equalTo(CarbonImmutable::parse('2027-07-01 08:20:00')))->toBeTrue();
    expect(eamAssetStatus($this))->toBe('operational');

    $blocks = eamBlocksOf($id);
    expect($blocks)->toHaveCount(1)->and($blocks[0]->released_at?->equalTo(CarbonImmutable::parse('2027-07-01 08:20:00')))->toBeTrue();

    // A cancelled breakdown no longer counts as open.
    $this->getJson(EAM_API."/assets/{$this->assetId}")->assertOk()->assertJsonPath('data.open_work_orders', 0);
    eamBreakdown($this, $this->assetId);
});

it('cancels a running preventive order and releases its reservation', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    eamPlan($this, $this->assetId, ['calendar_interval_days' => 1, 'estimated_downtime_minutes' => 60, 'required_spare_parts_kit' => eamKit($this, 4)]);
    eamSpare($this, $this->assetId, ['min_stock_threshold' => 1]);

    eamFreeze('2027-03-02 09:00:00');
    $id = (string) $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->json('data.generated.0.id');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    expect(eamAssetStatus($this))->toBe('under_maintenance');
    $this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonPath('data.0.reserved_qty', 4.0);

    $this->postJson(EAM_API."/work-orders/{$id}/cancel")->assertOk()->assertJsonPath('data.spare_parts.0.reserved_qty', 0.0);

    expect(eamAssetStatus($this))->toBe('operational')
        ->and(array_filter(eamBlocksOf($id), static fn (EamCapacityBlock $block): bool => $block->released_at === null))->toBe([]);
    $this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonPath('data.0.reserved_qty', 0.0)->assertJsonPath('data.0.available_qty', 20.0);
    expect(eamOnHand($this))->toBe(20.0);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Assign and update
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('needs an assignee to assign', function (): void {
    $id = eamManualOrder($this, $this->assetId);

    $response = $this->postJson(EAM_API."/work-orders/{$id}/assign", []);
    eamAssertProblem($response, 422, 'assignee_required');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.assignee_required'));

    $this->postJson(EAM_API."/work-orders/{$id}/assign", ['assigned_technician_id' => 'nobody'])->assertStatus(422)->assertJsonValidationErrors(['assigned_technician_id']);
    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'Open');
});

it('assigns a technician or an external vendor and allows reassignment', function (): void {
    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $other = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $vendorId = (string) Str::uuid();
    $id = eamManualOrder($this, $this->assetId);

    $this->postJson(EAM_API."/work-orders/{$id}/assign", ['external_vendor_id' => $vendorId])->assertOk()
        ->assertJsonPath('data.status', 'Assigned')
        ->assertJsonPath('data.external_vendor_id', $vendorId)
        ->assertJsonPath('data.assigned_technician_id', null);

    $this->postJson(EAM_API."/work-orders/{$id}/assign", ['assigned_technician_id' => (string) $technician->id])->assertOk()
        ->assertJsonPath('data.status', 'Assigned')
        ->assertJsonPath('data.assigned_technician_id', (string) $technician->id)
        ->assertJsonPath('data.external_vendor_id', $vendorId);

    $this->postJson(EAM_API."/work-orders/{$id}/assign", ['assigned_technician_id' => (string) $other->id])->assertOk()->assertJsonPath('data.assigned_technician_id', (string) $other->id);
});

it('opens a manual order straight as assigned when it names an assignee', function (): void {
    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');

    $id = eamManualOrder($this, $this->assetId, ['assigned_technician_id' => (string) $technician->id, 'priority' => 'High']);

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'Assigned')->assertJsonPath('data.priority', 'High')->assertJsonPath('data.reported_via', 'manual');
});

it('updates the open fields of an order and ignores the others', function (): void {
    $id = eamManualOrder($this, $this->assetId);

    $this->putJson(EAM_API."/work-orders/{$id}", [
        'priority' => 'High',
        'failure_description' => 'Noise from the gearbox',
        'scheduled_for' => '2027-08-01T06:00:00+00:00',
        'status' => 'Completed',
        'maintenance_type' => 'CorrectiveBreakdown',
    ])->assertOk()
        ->assertJsonPath('data.priority', 'High')
        ->assertJsonPath('data.failure_description', 'Noise from the gearbox')
        ->assertJsonPath('data.scheduled_for', CarbonImmutable::parse('2027-08-01 06:00:00')->toIso8601String())
        ->assertJsonPath('data.status', 'Open')
        ->assertJsonPath('data.maintenance_type', 'Preventive');

    $this->putJson(EAM_API."/work-orders/{$id}", ['priority' => 'Extreme'])->assertStatus(422)->assertJsonValidationErrors(['priority']);
});

it('refuses to change a completed or closed order', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    eamComplete($this, $id)->assertOk();

    $response = $this->putJson(EAM_API."/work-orders/{$id}", ['priority' => 'Low']);
    eamAssertProblem($response, 409, 'work_order_closed');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.work_order_closed'));

    $this->postJson(EAM_API."/work-orders/{$id}/verify-close")->assertOk();
    eamAssertProblem($this->putJson(EAM_API."/work-orders/{$id}", ['priority' => 'Low']), 409, 'work_order_closed');
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// List
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('lists the work orders by priority, newest first, with the filters', function (): void {
    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $classA = eamAsset($this, 'WO-LIST-A', 'machine', null, ['criticality_class' => 'A_CriticalBottleneck']);

    eamFreeze('2027-07-01 08:00:00');
    $medium = eamManualOrder($this, $this->assetId, ['failure_description' => 'Lubrication of the main shaft']);
    eamFreeze('2027-07-05 08:00:00');
    $low = eamManualOrder($this, $this->assetId, ['maintenance_type' => 'SafetyInspection', 'priority' => 'Low', 'failure_description' => 'Guard check', 'assigned_technician_id' => (string) $technician->id]);
    $critical = eamBreakdown($this, $classA);

    $response = $this->getJson(EAM_API.'/work-orders')->assertOk()->assertJsonPath('meta.total', 3);
    expect(array_column($response->json('data'), 'id'))->toBe([$critical, $medium, $low]);

    $ids = static fn ($response): array => array_column($response->json('data'), 'id');

    expect($ids($this->getJson(EAM_API.'/work-orders?status=Open')))->toBe([$critical, $medium])
        ->and($ids($this->getJson(EAM_API.'/work-orders?status=Assigned')))->toBe([$low])
        ->and($ids($this->getJson(EAM_API.'/work-orders?maintenance_type=SafetyInspection')))->toBe([$low])
        ->and($ids($this->getJson(EAM_API.'/work-orders?priority=Medium')))->toBe([$medium])
        ->and($ids($this->getJson(EAM_API."/work-orders?asset_id={$classA}")))->toBe([$critical])
        ->and($ids($this->getJson(EAM_API."/work-orders?assigned_technician_id={$technician->id}")))->toBe([$low])
        ->and($ids($this->getJson(EAM_API.'/work-orders?q=MAIN%20SHAFT')))->toBe([$medium])
        ->and($ids($this->getJson(EAM_API.'/work-orders?q=eam-2027-000002')))->toBe([$low])
        ->and($ids($this->getJson(EAM_API.'/work-orders?from=2027-07-03')))->toBe([$critical, $low])
        ->and($ids($this->getJson(EAM_API.'/work-orders?to=2027-07-03')))->toBe([$medium])
        ->and($ids($this->getJson(EAM_API.'/work-orders?from=2027-07-02&to=2027-07-04')))->toBe([]);

    $this->getJson(EAM_API.'/work-orders?per_page=2')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.last_page', 2)->assertJsonPath('meta.total', 3);
    $this->getJson(EAM_API.'/work-orders?status=Teleported')->assertStatus(422)->assertJsonValidationErrors(['status']);
    $this->getJson(EAM_API.'/work-orders?from=2027-07-05&to=2027-07-01')->assertStatus(422)->assertJsonValidationErrors(['to']);
});

it('lists the parts of an order with the item name', function (): void {
    $id = eamManualOrder($this, $this->assetId);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    $this->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => [['warehouse_item_id' => (string) $this->product->id, 'consumed_qty' => 1]]])->assertOk();

    $this->getJson(EAM_API.'/work-orders')->assertOk()->assertJsonPath('data.0.spare_parts.0.name', 'Product EAM-BEARING')->assertJsonPath('data.0.asset.asset_code', 'WO-1');
});
