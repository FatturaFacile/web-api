<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\NcrDetail;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    qmcSetUp($this);
    $this->plan = qmcPlan($this);
});

test('an inspection starts from an active plan with one pending result per characteristic', function (): void {
    $this->postJson(QMC_API.'/inspections', ['plan_id' => $this->plan['id'], 'lot_number' => 'LOT-77', 'reference_type' => 'supplier', 'reference_label' => 'Acme Steel', 'quantity_inspected' => 50])
        ->assertCreated()
        ->assertJsonPath('data.status', 'pending')
        ->assertJsonPath('data.type', 'incoming')
        ->assertJsonPath('data.plan_id', $this->plan['id'])
        ->assertJsonPath('data.plan_revision', 1)
        ->assertJsonPath('data.lot_number', 'LOT-77')
        ->assertJsonPath('data.reference_type', 'supplier')
        ->assertJsonPath('data.auto_ncr', true)
        ->assertJsonPath('data.summary.total', 3)
        ->assertJsonPath('data.summary.recorded', 0)
        ->assertJsonCount(3, 'data.results')
        ->assertJsonPath('data.results.0.characteristic_code', 'DIAM')
        ->assertJsonPath('data.results.0.outcome', null);

    expect(Inspection::query()->first()->number)->toStartWith('INSP-'.now()->format('Y').'-');
});

test('an inspection cannot start from a draft plan, an unknown plan or a plan of another company', function (): void {
    $draft = qmcPlan($this, [], false);
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', ['plan_id' => $draft['id']]), 'plan_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', ['plan_id' => (string) Str::uuid()]), 'plan_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', []), 'plan_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', ['plan_id' => $this->plan['id'], 'reference_type' => 'galaxy']), 'reference_type');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', ['plan_id' => $this->plan['id'], 'quantity_inspected' => -1]), 'quantity_inspected');
});

test('results are evaluated against the specification and recording them twice leaves the same state', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);

    $first = qmcRecord($this, $inspection['id'], qmcGoodResults())->assertOk()
        ->assertJsonPath('data.status', 'in_progress')
        ->assertJsonPath('data.summary.recorded', 3)
        ->assertJsonPath('data.summary.failed', 0)
        ->assertJsonPath('data.results.0.outcome', 'pass')
        ->assertJsonPath('data.results.1.outcome', 'pass')
        ->assertJsonPath('data.results.2.outcome', 'pass')
        ->json('data');

    $second = qmcRecord($this, $inspection['id'], qmcGoodResults())->assertOk()->json('data');

    expect(array_column($second['results'], 'outcome'))->toBe(array_column($first['results'], 'outcome'))
        ->and(array_column($second['results'], 'measured_value'))->toBe(array_column($first['results'], 'measured_value'))
        ->and($second['status'])->toBe('in_progress');
    expect($first['results'][0]['measured_value'])->toEqual(20.0)->and($first['results'][2]['defect_count'])->toBe(0);

    // A later reading replaces the earlier one.
    qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.5]])->assertOk()
        ->assertJsonPath('data.results.0.outcome', 'fail')
        ->assertJsonPath('data.summary.failed', 1);
});

test('the results are validated and a characteristic outside the plan is refused', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);

    qmcAssertInvalid(qmcRecord($this, $inspection['id'], []), 'results');
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], [['characteristic_code' => 'SURF', 'qualitative_result' => 'maybe']]), 'results.0.qualitative_result');
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], [['characteristic_code' => 'CRACK', 'defect_count' => -1]]), 'results.0.defect_count');
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 'abc']]), 'results.0.measured_value');
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20], ['characteristic_code' => 'DIAM', 'measured_value' => 21]]), 'results.0.characteristic_code');
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], [['characteristic_code' => 'GHOST', 'measured_value' => 1]]), 'results');
});

test('a measured value near a limit is reported as near the limit', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);

    // The band is 19.9 .. 20.1 (width 0.2): 10% of it is 0.02.
    qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 19.91]])->assertOk()
        ->assertJsonPath('data.results.0.outcome', 'warning_near_limit')
        ->assertJsonPath('data.summary.near_limit', 1);
});

test('a complete inspection without any deviation is passed and opens no non-conformity', function (): void {
    $inspection = qmcInspection($this, $this->plan['id'], ['quantity_inspected' => 40]);
    qmcRecord($this, $inspection['id'], qmcGoodResults())->assertOk();

    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['quantity_rejected' => 0])->assertOk()
        ->assertJsonPath('data.status', 'passed')
        ->assertJsonPath('data.computed_status', 'passed')
        ->assertJsonPath('data.ncr_id', null)
        ->assertJsonPath('data.overridden_by', null);

    expect(QmsNonconformity::query()->count())->toBe(0);

    // A closed inspection takes no more results and cannot be completed again.
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], qmcGoodResults()), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete'), 'status');
});

test('completing without a mandatory result is refused and keeps the inspection open', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.0]])->assertOk();

    qmcAssertInvalid($this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete'), 'results');
    $this->getJson(QMC_API.'/inspections/'.$inspection['id'])->assertOk()->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.completed_at', null);

    // A pending inspection without any result cannot be completed either.
    $untouched = qmcInspection($this, $this->plan['id']);
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections/'.$untouched['id'].'/complete'), 'results');
});

test('a characteristic that is not mandatory may stay without result', function (): void {
    $items = qmcPlanPayload()['items'];
    $items[1]['is_mandatory'] = false;
    $plan = qmcPlan($this, ['items' => $items]);
    $inspection = qmcInspection($this, $plan['id']);

    qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.0], ['characteristic_code' => 'CRACK', 'defect_count' => 0]])->assertOk();

    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'passed');
});

test('a failed major characteristic rejects the inspection and opens exactly one non-conformity', function (): void {
    $inspection = qmcInspection($this, $this->plan['id'], ['lot_number' => 'LOT-9', 'reference_type' => 'supplier', 'quantity_inspected' => 100]);
    qmcRecord($this, $inspection['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();

    $completed = $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['quantity_rejected' => 12])->assertOk()
        ->assertJsonPath('data.status', 'rejected')
        ->assertJsonPath('data.auto_ncr', true)
        ->json('data');

    expect($completed['ncr_id'])->not->toBeNull()->and($completed['quantity_rejected'])->toEqual(12.0);

    $this->getJson(QMC_API.'/ncrs/'.$completed['ncr_id'])->assertOk()
        ->assertJsonPath('data.severity', 'major')
        ->assertJsonPath('data.source', 'supplier')
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.extended_status', 'open')
        ->assertJsonPath('data.inspection_id', $inspection['id'])
        ->assertJsonPath('data.inspection_number', $inspection['number'])
        ->assertJsonPath('data.lot_number', 'LOT-9');

    $detail = NcrDetail::query()->where('ncr_id', $completed['ncr_id'])->firstOrFail();
    expect((float) $detail->quantity_affected)->toBe(100.0)->and((float) $detail->quantity_defective)->toBe(12.0);

    // Asking for the non-conformity again returns the same one (never two per inspection).
    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/ncr')->assertOk()->assertJsonPath('data.id', $completed['ncr_id']);
    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/ncr')->assertOk()->assertJsonPath('data.id', $completed['ncr_id']);

    expect(QmsNonconformity::query()->count())->toBe(1)->and(NcrDetail::query()->count())->toBe(1);
});

test('the non-conformity takes the worst severity of the failed characteristics', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $inspection['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'fail'], ['characteristic_code' => 'CRACK', 'defect_count' => 2],
    ])->assertOk();

    $ncrId = $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'rejected')->json('data.ncr_id');

    $this->getJson(QMC_API.'/ncrs/'.$ncrId)->assertOk()->assertJsonPath('data.severity', 'critical');
});

test('an inspection can be rejected without opening the non-conformity and the non-conformity can be raised afterwards', function (): void {
    $inspection = qmcInspection($this, $this->plan['id'], ['auto_ncr' => false]);
    qmcRecord($this, $inspection['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();

    // Before completion there is nothing to raise.
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/ncr'), 'status');

    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'rejected')->assertJsonPath('data.ncr_id', null);
    expect(QmsNonconformity::query()->count())->toBe(0);

    $ncrId = $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/ncr')->assertOk()->json('data.id');
    $this->getJson(QMC_API.'/inspections/'.$inspection['id'])->assertOk()->assertJsonPath('data.ncr_id', $ncrId);
    expect(QmsNonconformity::query()->count())->toBe(1);
});

test('auto_ncr can be switched off when the inspection is completed', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $inspection['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();

    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['auto_ncr' => false])->assertOk()->assertJsonPath('data.status', 'rejected')->assertJsonPath('data.ncr_id', null);
    expect(QmsNonconformity::query()->count())->toBe(0);
});

test('a failed minor characteristic or a reading near a limit approves the inspection with a reserve', function (): void {
    $minor = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $minor['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.0], ['characteristic_code' => 'SURF', 'qualitative_result' => 'fail'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$minor['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'conditionally_approved')->assertJsonPath('data.ncr_id', null);

    $near = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $near['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 19.91], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$near['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'conditionally_approved');

    expect(QmsNonconformity::query()->count())->toBe(0);
});

test('an uncalibrated, quarantined, retired or unknown instrument is refused and a valid or due soon one is accepted', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    $result = [['characteristic_code' => 'DIAM', 'measured_value' => 20.0]];

    foreach (['overdue', 'quarantined', 'retired'] as $state) {
        $instrument = qmcInstrument($this, $state);
        qmcAssertInvalid(qmcRecord($this, $inspection['id'], $result, (string) $instrument->id), 'instrument_id');
    }

    qmcAssertInvalid(qmcRecord($this, $inspection['id'], $result, (string) Str::uuid()), 'instrument_id');

    // An instrument given on a single result is checked as well.
    $overdue = qmcInstrument($this, 'overdue');
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20.0, 'instrument_id' => (string) $overdue->id]]), 'instrument_id');

    // A never calibrated instrument counts as overdue.
    $never = qmcInstrument($this, 'valid', ['last_calibrated_on' => null, 'next_due_on' => null]);
    qmcAssertInvalid(qmcRecord($this, $inspection['id'], $result, (string) $never->id), 'instrument_id');

    // Nothing was recorded by the refused calls.
    $this->getJson(QMC_API.'/inspections/'.$inspection['id'])->assertOk()->assertJsonPath('data.status', 'pending')->assertJsonPath('data.summary.recorded', 0);

    $valid = qmcInstrument($this, 'valid');
    $dueSoon = qmcInstrument($this, 'due_soon');
    qmcRecord($this, $inspection['id'], $result, (string) $valid->id)->assertOk()->assertJsonPath('data.instrument_id', (string) $valid->id)->assertJsonPath('data.results.0.instrument_id', (string) $valid->id);
    qmcRecord($this, $inspection['id'], $result, (string) $dueSoon->id)->assertOk()->assertJsonPath('data.instrument_id', (string) $dueSoon->id);
});

test('the disposition computed by the rules is overridden only by an approver and with a reason', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $inspection['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();

    // Without a reason.
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['override_status' => 'conditionally_approved']), 'disposition_notes');
    // A status that is not a final one.
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['override_status' => 'pending', 'disposition_notes' => 'x']), 'override_status');

    // A member who writes but cannot approve gets a 403 and nothing changes.
    qmcActAs($this, 'member');
    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['override_status' => 'conditionally_approved', 'disposition_notes' => 'Customer accepts'])->assertForbidden();
    $this->getJson(QMC_API.'/inspections/'.$inspection['id'])->assertOk()->assertJsonPath('data.status', 'in_progress');

    // The same member completes it without override.
    $other = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $other['id'], qmcGoodResults())->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$other['id'].'/complete', ['override_status' => 'passed'])->assertOk()->assertJsonPath('data.status', 'passed');

    // An administrator overrides with the reason: the computed status is kept, no non-conformity opens for a status that is not rejected.
    $admin = qmcActAs($this, 'admin');
    $overridden = $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['override_status' => 'conditionally_approved', 'disposition_notes' => 'Customer accepts the lot'])->assertOk()
        ->assertJsonPath('data.status', 'conditionally_approved')
        ->assertJsonPath('data.computed_status', 'rejected')
        ->assertJsonPath('data.overridden_by', (string) $admin->id)
        ->assertJsonPath('data.disposition_notes', 'Customer accepts the lot')
        ->json('data');

    expect($overridden['ncr_id'])->toBeNull();
    app(TenantContext::class)->setTenant($this->tenant);
    expect(QmsNonconformity::query()->count())->toBe(0);
});

test('an override that keeps the computed status is not an override', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $inspection['id'], qmcGoodResults())->assertOk();

    qmcActAs($this, 'member');
    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['override_status' => 'passed'])->assertOk()->assertJsonPath('data.status', 'passed')->assertJsonPath('data.overridden_by', null);
});

test('an override from rejected to passed approved by an administrator opens no non-conformity', function (): void {
    $inspection = qmcInspection($this, $this->plan['id']);
    qmcRecord($this, $inspection['id'], [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.5], ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'], ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ])->assertOk();

    $this->postJson(QMC_API.'/inspections/'.$inspection['id'].'/complete', ['override_status' => 'passed', 'disposition_notes' => 'Re-measured with a calibrated gauge'])->assertOk()
        ->assertJsonPath('data.status', 'passed')->assertJsonPath('data.computed_status', 'rejected');

    expect(QmsNonconformity::query()->count())->toBe(0);
});

test('an attribute characteristic without a maximum allows no defect and with a maximum allows that many', function (): void {
    $items = [
        ['characteristic_code' => 'SCRATCH', 'name' => 'Scratches', 'inspection_type' => 'attribute', 'severity' => 'minor'],
        ['characteristic_code' => 'DENT', 'name' => 'Dents', 'inspection_type' => 'attribute', 'max_defects' => 2, 'severity' => 'minor'],
    ];
    $plan = qmcPlan($this, ['items' => $items]);
    $inspection = qmcInspection($this, $plan['id']);

    qmcRecord($this, $inspection['id'], [['characteristic_code' => 'SCRATCH', 'defect_count' => 1], ['characteristic_code' => 'DENT', 'defect_count' => 2]])->assertOk()
        ->assertJsonPath('data.results.0.outcome', 'fail')
        ->assertJsonPath('data.results.1.outcome', 'pass');
});

test('inspections are listed with filters', function (): void {
    $passed = qmcInspection($this, $this->plan['id'], ['lot_number' => 'LOT-A']);
    qmcRecord($this, $passed['id'], qmcGoodResults())->assertOk();
    $this->postJson(QMC_API.'/inspections/'.$passed['id'].'/complete')->assertOk();
    qmcInspection($this, $this->plan['id'], ['lot_number' => 'LOT-B']);

    $this->getJson(QMC_API.'/inspections')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(QMC_API.'/inspections?status=passed')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $passed['id']);
    $this->getJson(QMC_API.'/inspections?status=pending')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/inspections?lot_number=LOT-B')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/inspections?plan_id='.$this->plan['id'])->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.plan_code', $this->plan['code']);
    $this->getJson(QMC_API.'/inspections?type=final')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/inspections?q=lot-a')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/inspections?per_page=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.last_page', 2);
    $this->getJson(QMC_API.'/inspections/'.Str::uuid())->assertNotFound();
});
