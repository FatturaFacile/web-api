<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\InspectionPlanItem;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => qmcSetUp($this));

test('a plan is created as a draft with its characteristics, listed, filtered and shown', function (): void {
    $created = $this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload([
        'code' => 'inc-steel', 'standards' => ['iso_9001' => true, 'iatf_16949' => true], 'description' => 'Incoming control of the bars',
    ]))->assertCreated()
        ->assertJsonPath('data.code', 'INC-STEEL')
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.revision', 1)
        ->assertJsonPath('data.scope', 'incoming')
        ->assertJsonPath('data.standards.iso_9001', true)
        ->assertJsonPath('data.items_count', 3)
        ->assertJsonCount(3, 'data.items')
        ->assertJsonPath('data.items.0.characteristic_code', 'DIAM')
        ->assertJsonPath('data.items.1.inspection_type', 'qualitative')
        ->assertJsonPath('data.items.2.max_defects', 0)
        ->json('data');

    expect($created['items'][0]['warning_margin_pct'])->toEqual(10)
        ->and($created['items'][1]['is_mandatory'])->toBeTrue()
        ->and($created['items'][0]['lsl'])->toEqual(19.9);

    $this->getJson(QMC_API.'/inspection-plans')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.items_count', 3);
    $this->getJson(QMC_API.'/inspection-plans?status=draft')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/inspection-plans?status=active')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/inspection-plans?scope=final')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/inspection-plans?q=STEEL')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/inspection-plans?q=nothing-like-this')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/inspection-plans/'.$created['id'])->assertOk()->assertJsonPath('data.id', $created['id'])->assertJsonCount(3, 'data.items');
    $this->getJson(QMC_API.'/inspection-plans/'.Str::uuid())->assertNotFound();
});

test('the plan and its characteristics are validated', function (): void {
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => []])), 'items');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', collect(qmcPlanPayload())->except('items')->all()), 'items');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['scope' => 'weekly'])), 'scope');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['name' => ''])), 'name');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['code' => 'bad code!'])), 'code');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['sampling_method' => 'aql'])), 'aql_level');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['sampling_method' => 'fixed'])), 'sample_size');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['sampling_method' => 'fixed', 'sample_size' => 0])), 'sample_size');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['item_id' => (string) Str::uuid()])), 'item_id');

    $items = qmcPlanPayload()['items'];

    // A quantitative characteristic needs a limit.
    $noLimit = $items;
    unset($noLimit[0]['lsl'], $noLimit[0]['usl']);
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $noLimit])), 'items.0.lsl');

    // LSL <= nominal <= USL.
    $unordered = $items;
    $unordered[0]['lsl'] = 21;
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $unordered])), 'items.0.nominal');

    $unordered[0]['lsl'] = 19;
    $unordered[0]['nominal'] = 22;
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $unordered])), 'items.0.nominal');

    // Characteristic types, severities and codes.
    $badType = $items;
    $badType[1]['inspection_type'] = 'visual';
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $badType])), 'items.1.inspection_type');

    $badSeverity = $items;
    $badSeverity[1]['severity'] = 'blocker';
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $badSeverity])), 'items.1.severity');

    $duplicate = $items;
    $duplicate[1]['characteristic_code'] = 'DIAM';
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $duplicate])), 'items.1.characteristic_code');

    $badMargin = $items;
    $badMargin[0]['warning_margin_pct'] = 120;
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['items' => $badMargin])), 'items.0.warning_margin_pct');

    expect(InspectionPlan::query()->count())->toBe(0);
});

test('a plan with a code already used by the company is refused, the code of a deleted plan can be reused', function (): void {
    $plan = qmcPlan($this, ['code' => 'DUP-1'], false);

    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['code' => 'dup-1'])), 'code');

    $this->deleteJson(QMC_API.'/inspection-plans/'.$plan['id'])->assertOk();
    $this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['code' => 'DUP-1']))->assertCreated();
});

test('a draft plan is changed in place and its characteristics are replaced as a whole', function (): void {
    $plan = qmcPlan($this, [], false);

    $this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], ['name' => 'Renamed plan'])->assertOk()->assertJsonPath('data.name', 'Renamed plan')->assertJsonPath('data.items_count', 3);

    $this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], [
        'items' => [['characteristic_code' => 'HARD', 'name' => 'Hardness', 'inspection_type' => 'quantitative', 'unit' => 'HRC', 'lsl' => 58, 'usl' => 62, 'severity' => 'major']],
    ])->assertOk()->assertJsonPath('data.items_count', 1)->assertJsonPath('data.items.0.characteristic_code', 'HARD');

    expect(InspectionPlanItem::query()->where('plan_id', $plan['id'])->count())->toBe(1);

    qmcAssertInvalid($this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], ['items' => []]), 'items');
    qmcAssertInvalid($this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], ['scope' => 'unknown']), 'scope');
});

test('a plan is activated once and a plan activated twice is refused', function (): void {
    $plan = qmcPlan($this, [], false);

    $this->postJson(QMC_API.'/inspection-plans/'.$plan['id'].'/activate')->assertOk()->assertJsonPath('data.status', 'active');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans/'.$plan['id'].'/activate'), 'status');
});

test('an active plan that was never used is still edited in place, a used one needs a revision', function (): void {
    $plan = qmcPlan($this);

    $this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], ['name' => 'Changed before use'])->assertOk()->assertJsonPath('data.name', 'Changed before use');

    qmcInspection($this, $plan['id']);

    qmcAssertInvalid($this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], ['name' => 'Changed after use']), 'status');
    expect(InspectionPlan::query()->whereKey($plan['id'])->value('name'))->toBe('Changed before use');
});

test('a revision clones the characteristics, becomes the active plan and obsoletes the previous revision', function (): void {
    $plan = qmcPlan($this, ['code' => 'REV-1']);
    $inspection = qmcInspection($this, $plan['id']);

    $revision = $this->postJson(QMC_API.'/inspection-plans/'.$plan['id'].'/revisions', [])->assertCreated()
        ->assertJsonPath('data.code', 'REV-1')
        ->assertJsonPath('data.revision', 2)
        ->assertJsonPath('data.status', 'active')
        ->assertJsonPath('data.previous_revision_id', $plan['id'])
        ->assertJsonPath('data.items_count', 3)
        ->json('data');

    expect($revision['id'])->not->toBe($plan['id']);

    $this->getJson(QMC_API.'/inspection-plans/'.$plan['id'])->assertOk()->assertJsonPath('data.status', 'obsolete')->assertJsonPath('data.revision', 1);
    $this->getJson(QMC_API.'/inspection-plans?status=active')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $revision['id']);

    // The inspection that was started on revision 1 keeps pointing at it; new inspections need the active revision.
    $this->getJson(QMC_API.'/inspections/'.$inspection['id'])->assertOk()->assertJsonPath('data.plan_revision', 1)->assertJsonPath('data.plan_id', $plan['id']);
    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', ['plan_id' => $plan['id']]), 'plan_id');
    $this->postJson(QMC_API.'/inspections', ['plan_id' => $revision['id']])->assertCreated()->assertJsonPath('data.plan_revision', 2);

    // An obsolete plan can neither be edited nor revised again.
    qmcAssertInvalid($this->putJson(QMC_API.'/inspection-plans/'.$plan['id'], ['name' => 'Too late']), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans/'.$plan['id'].'/revisions', []), 'status');
});

test('a revision can change the plan and replace the characteristics', function (): void {
    $plan = qmcPlan($this, ['code' => 'REV-2']);

    $this->postJson(QMC_API.'/inspection-plans/'.$plan['id'].'/revisions', [
        'name' => 'Tighter plan',
        'items' => [
            ['characteristic_code' => 'DIAM', 'name' => 'Diameter', 'inspection_type' => 'quantitative', 'unit' => 'mm', 'nominal' => 20, 'lsl' => 19.95, 'usl' => 20.05, 'severity' => 'critical'],
        ],
    ])->assertCreated()->assertJsonPath('data.name', 'Tighter plan')->assertJsonPath('data.revision', 2)->assertJsonPath('data.items_count', 1)->assertJsonPath('data.items.0.severity', 'critical');

    // The first revision keeps its own characteristics.
    $this->getJson(QMC_API.'/inspection-plans/'.$plan['id'])->assertOk()->assertJsonPath('data.items_count', 3);
    expect(InspectionPlan::query()->where('code', 'REV-2')->count())->toBe(2);
});

test('a draft plan cannot be revised', function (): void {
    $draft = qmcPlan($this, ['code' => 'REV-3'], false);

    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans/'.$draft['id'].'/revisions', []), 'status');
});

test('a plan is deleted only while it has no inspections', function (): void {
    $unused = qmcPlan($this, ['code' => 'DEL-1'], false);
    $used = qmcPlan($this, ['code' => 'DEL-2']);
    qmcInspection($this, $used['id']);

    $this->deleteJson(QMC_API.'/inspection-plans/'.$unused['id'])->assertOk();
    $this->getJson(QMC_API.'/inspection-plans/'.$unused['id'])->assertNotFound();
    expect(InspectionPlanItem::withTrashed()->where('plan_id', $unused['id'])->count())->toBe(0);

    qmcAssertInvalid($this->deleteJson(QMC_API.'/inspection-plans/'.$used['id']), 'plan');
    $this->getJson(QMC_API.'/inspection-plans/'.$used['id'])->assertOk();
});
