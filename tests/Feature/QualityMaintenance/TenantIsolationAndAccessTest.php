<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Quality\Models\QmsInstrument;
use Modules\QualityMaintenance\Models\InspectionPlan;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => qmcSetUp($this));

/**
 * Creates one record of every main resource in another company (acting as its administrator) and goes back to the company of the test.
 *
 * @return array<string, string> the ids by resource
 */
function qmcForeignRecords(object $test): array
{
    $other = qmcOtherCompany($test);
    $assetId = (string) $other['asset']->id;

    qmcSwitch($test, $other['tenant'], $other['user']);

    $plan = qmcPlan($test);
    $inspection = qmcInspection($test, $plan['id']);
    $ncr = qmcNcr($test);
    $report = qmcEightD($test);
    $maintenancePlan = qmcMaintenancePlan($test, $assetId);
    $workOrder = qmcWorkOrder($test, $assetId, 'preventive', ['tasks' => [['title' => 'Task']]]);
    $rule = qmcRule($test, $assetId);
    qmcProfile($test, $assetId);
    $instrument = QmsInstrument::factory()->create(['tenant_id' => $other['tenant']->id, 'next_due_on' => now()->addDays(100)->toDateString()]);

    qmcSwitch($test, $test->tenant, $test->actor);

    return [
        'asset' => $assetId, 'plan' => $plan['id'], 'inspection' => $inspection['id'], 'ncr' => $ncr['id'], 'report' => $report['id'], 'maintenance_plan' => $maintenancePlan['id'],
        'work_order' => $workOrder['id'], 'rule' => $rule['id'], 'instrument' => (string) $instrument->id,
    ];
}

test('the lists of a company never show the records of another company', function (): void {
    qmcForeignRecords($this);

    foreach (['inspection-plans', 'inspections', 'ncrs', 'eight-d', 'plans', 'work-orders', 'condition-rules', 'readings', 'assets', 'instruments/calibration-status'] as $path) {
        $this->getJson(QMC_API.'/'.$path)->assertOk()->assertJsonCount(0, 'data');
    }

    $this->getJson(QMC_API.'/assets?tree=1')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/work-orders?group_by=status')->assertOk()->assertJsonCount(0, 'data.scheduled');
    $this->getJson(QMC_API.'/kpis/qms')->assertOk()->assertJsonPath('data.inspections_completed', 0)->assertJsonPath('data.instruments_overdue', 0)->assertJsonPath('data.open_ncr_by_severity.minor', 0);
    $this->getJson(QMC_API.'/kpis/cmms')->assertOk()->assertJsonPath('data.asset_count', 0);
    $this->getJson(QMC_API.'/kpis/overview')->assertOk()->assertJsonCount(0, 'data.alerts');
});

test('a record of another company is not found, whatever is asked of it', function (): void {
    $ids = qmcForeignRecords($this);

    $this->getJson(QMC_API.'/inspection-plans/'.$ids['plan'])->assertNotFound();
    $this->getJson(QMC_API.'/inspections/'.$ids['inspection'])->assertNotFound();
    $this->getJson(QMC_API.'/ncrs/'.$ids['ncr'])->assertNotFound();
    $this->getJson(QMC_API.'/eight-d/'.$ids['report'])->assertNotFound();
    $this->getJson(QMC_API.'/plans/'.$ids['maintenance_plan'])->assertNotFound();
    $this->getJson(QMC_API.'/work-orders/'.$ids['work_order'])->assertNotFound();
    $this->getJson(QMC_API.'/condition-rules/'.$ids['rule'])->assertNotFound();
    $this->getJson(QMC_API.'/assets/'.$ids['asset'].'/profile')->assertNotFound();
    $this->getJson(QMC_API.'/assets/'.$ids['asset'].'/history')->assertNotFound();
    $this->getJson(QMC_API.'/assets/'.$ids['asset'].'/readings')->assertOk()->assertJsonCount(0, 'data');

    $this->putJson(QMC_API.'/inspection-plans/'.$ids['plan'], ['name' => 'Hijacked'])->assertNotFound();
    $this->postJson(QMC_API.'/inspection-plans/'.$ids['plan'].'/revisions', [])->assertNotFound();
    $this->deleteJson(QMC_API.'/inspection-plans/'.$ids['plan'])->assertNotFound();
    $this->putJson(QMC_API.'/inspections/'.$ids['inspection'].'/results', ['results' => [['characteristic_code' => 'DIAM', 'measured_value' => 20]]])->assertNotFound();
    $this->postJson(QMC_API.'/inspections/'.$ids['inspection'].'/complete')->assertNotFound();
    $this->postJson(QMC_API.'/inspections/'.$ids['inspection'].'/ncr')->assertNotFound();

    $this->putJson(QMC_API.'/ncrs/'.$ids['ncr'].'/details', ['title' => 'Hijacked'])->assertNotFound();
    $this->postJson(QMC_API.'/ncrs/'.$ids['ncr'].'/containment', ['disposition' => 'scrap', 'action' => 'x'])->assertNotFound();
    $this->postJson(QMC_API.'/ncrs/'.$ids['ncr'].'/escalate-to-8d')->assertNotFound();

    $this->putJson(QMC_API.'/eight-d/'.$ids['report'], ['title' => 'Hijacked'])->assertNotFound();
    $this->putJson(QMC_API.'/eight-d/'.$ids['report'].'/disciplines/1', ['leader_id' => (string) $this->actor->id])->assertNotFound();
    $this->postJson(QMC_API.'/eight-d/'.$ids['report'].'/advance')->assertNotFound();
    $this->postJson(QMC_API.'/eight-d/'.$ids['report'].'/actions', ['discipline' => 5, 'type' => 'corrective', 'title' => 'x'])->assertNotFound();
    $this->postJson(QMC_API.'/eight-d/'.$ids['report'].'/verify-effectiveness', ['result' => 'effective'])->assertNotFound();
    $this->postJson(QMC_API.'/eight-d/'.$ids['report'].'/close')->assertNotFound();
    $this->postJson(QMC_API.'/eight-d/'.$ids['report'].'/cancel')->assertNotFound();

    $this->putJson(QMC_API.'/assets/'.$ids['asset'].'/profile', ['criticality' => 'low'])->assertNotFound();
    $this->postJson(QMC_API.'/assets/'.$ids['asset'].'/meter', ['operating_hours' => 5])->assertNotFound();
    $this->putJson(QMC_API.'/plans/'.$ids['maintenance_plan'], ['name' => 'Hijacked'])->assertNotFound();
    $this->postJson(QMC_API.'/plans/'.$ids['maintenance_plan'].'/generate-work-order')->assertNotFound();
    $this->putJson(QMC_API.'/condition-rules/'.$ids['rule'], ['name' => 'Hijacked'])->assertNotFound();
    $this->deleteJson(QMC_API.'/condition-rules/'.$ids['rule'])->assertNotFound();

    foreach (['start', 'wait-parts', 'complete', 'verify', 'cancel'] as $action) {
        $this->postJson(QMC_API.'/work-orders/'.$ids['work_order'].'/'.$action)->assertNotFound();
    }

    $this->putJson(QMC_API.'/work-orders/'.$ids['work_order'].'/details', ['cause' => 'x'])->assertNotFound();
    $this->postJson(QMC_API.'/work-orders/'.$ids['work_order'].'/downtime', ['minutes' => 5])->assertNotFound();
    $this->postJson(QMC_API.'/work-orders/'.$ids['work_order'].'/tasks/'.Str::uuid().'/toggle')->assertNotFound();

    // Nothing of the other company changed.
    qmcSwitch($this, ...array_values(qmcOtherCompanyOf($this)));
    expect(InspectionPlan::query()->where('name', 'Hijacked')->count())->toBe(0);
    $this->getJson(QMC_API.'/inspection-plans/'.$ids['plan'])->assertOk()->assertJsonPath('data.name', 'Incoming steel bar');
});

/**
 * The company and the user of the other company created by qmcForeignRecords().
 *
 * @return array{tenant: Tenant, user: User}
 */
function qmcOtherCompanyOf(object $test): array
{
    $tenant = Tenant::query()->where('name', 'like', 'Altra %')->firstOrFail();
    $user = $tenant->users()->firstOrFail();

    return ['tenant' => $tenant, 'user' => $user];
}

test('a record of the company cannot reference a record of another company', function (): void {
    $ids = qmcForeignRecords($this);
    $ownAsset = qmcAsset($this);
    $ownPlan = qmcPlan($this);
    $ownInspection = qmcInspection($this, $ownPlan['id']);

    qmcAssertInvalid($this->postJson(QMC_API.'/inspections', ['plan_id' => $ids['plan']]), 'plan_id');
    qmcAssertInvalid(qmcRecord($this, $ownInspection['id'], [['characteristic_code' => 'DIAM', 'measured_value' => 20]], $ids['instrument']), 'instrument_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['origin' => 'ncr', 'ncr_ids' => [$ids['ncr']]]), 'ncr_ids.0');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => $ids['asset'], 'kind' => 'preventive']), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => (string) $ownAsset->id, 'kind' => 'preventive', 'plan_id' => $ids['maintenance_plan']]), 'plan_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/work-orders', ['asset_id' => (string) $ownAsset->id, 'kind' => 'preventive', 'ncr_id' => $ids['ncr']]), 'ncr_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', ['asset_id' => $ids['asset'], 'name' => 'Plan']), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', [
        'asset_id' => $ids['asset'], 'name' => 'Rule', 'parameter_code' => 'p', 'direction' => 'above', 'warning_threshold' => 1, 'critical_threshold' => 2,
    ]), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/readings', ['rule_id' => $ids['rule'], 'value' => 1]), 'readings.0.rule_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/inspection-plans', qmcPlanPayload(['item_id' => (string) Str::uuid()])), 'item_id');
});

test('the same plan code can be used by two companies and the numbers restart in each company', function (): void {
    $own = qmcPlan($this, ['code' => 'SHARED-1']);
    $ownInspection = qmcInspection($this, $own['id']);

    $other = qmcOtherCompany($this);
    qmcSwitch($this, $other['tenant'], $other['user']);
    $foreign = qmcPlan($this, ['code' => 'SHARED-1']);
    $foreignInspection = qmcInspection($this, $foreign['id']);

    expect($foreign['id'])->not->toBe($own['id'])->and($foreignInspection['number'])->toBe($ownInspection['number']);

    qmcSwitch($this, $this->tenant, $this->actor);
    $this->getJson(QMC_API.'/inspection-plans')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $own['id']);
});

test('a member who can only read sees everything and changes nothing', function (): void {
    $plan = qmcPlan($this);
    $inspection = qmcInspection($this, $plan['id']);
    $ncr = qmcNcr($this);
    $report = qmcEightD($this);
    $asset = qmcAsset($this);
    $workOrder = qmcWorkOrder($this, (string) $asset->id, 'preventive');
    $rule = qmcRule($this, (string) $asset->id);
    $maintenancePlan = qmcMaintenancePlan($this, (string) $asset->id);

    qmcActAs($this, 'accountant');

    foreach ([
        'inspection-plans', 'inspection-plans/'.$plan['id'], 'inspections', 'inspections/'.$inspection['id'], 'ncrs', 'ncrs/'.$ncr['id'], 'eight-d', 'eight-d/'.$report['id'],
        'instruments/calibration-status', 'assets', 'assets?tree=1', 'assets/'.$asset->id.'/profile', 'assets/'.$asset->id.'/history', 'assets/'.$asset->id.'/readings', 'plans',
        'plans/'.$maintenancePlan['id'], 'condition-rules', 'condition-rules/'.$rule['id'], 'readings', 'work-orders', 'work-orders/'.$workOrder['id'], 'work-orders?group_by=status',
        'kpis/qms', 'kpis/cmms', 'kpis/overview',
    ] as $path) {
        $this->getJson(QMC_API.'/'.$path)->assertOk();
    }

    $uuid = (string) Str::uuid();
    $writes = [
        ['post', 'inspection-plans'], ['put', 'inspection-plans/'.$plan['id']], ['delete', 'inspection-plans/'.$plan['id']], ['post', 'inspection-plans/'.$plan['id'].'/activate'],
        ['post', 'inspection-plans/'.$plan['id'].'/revisions'], ['post', 'inspections'], ['put', 'inspections/'.$inspection['id'].'/results'],
        ['post', 'inspections/'.$inspection['id'].'/complete'], ['post', 'inspections/'.$inspection['id'].'/ncr'], ['post', 'ncrs'], ['put', 'ncrs/'.$ncr['id'].'/details'],
        ['post', 'ncrs/'.$ncr['id'].'/containment'], ['post', 'ncrs/'.$ncr['id'].'/escalate-to-8d'], ['post', 'eight-d'], ['put', 'eight-d/'.$report['id']],
        ['put', 'eight-d/'.$report['id'].'/disciplines/1'], ['post', 'eight-d/'.$report['id'].'/advance'], ['post', 'eight-d/'.$report['id'].'/actions'],
        ['put', 'eight-d/'.$report['id'].'/actions/'.$uuid], ['post', 'eight-d/'.$report['id'].'/actions/'.$uuid.'/complete'], ['post', 'eight-d/'.$report['id'].'/verify-effectiveness'],
        ['post', 'eight-d/'.$report['id'].'/close'], ['post', 'eight-d/'.$report['id'].'/cancel'], ['put', 'assets/'.$asset->id.'/profile'], ['post', 'assets/'.$asset->id.'/meter'],
        ['post', 'plans'], ['put', 'plans/'.$maintenancePlan['id']], ['post', 'plans/'.$maintenancePlan['id'].'/generate-work-order'], ['post', 'condition-rules'],
        ['put', 'condition-rules/'.$rule['id']], ['delete', 'condition-rules/'.$rule['id']], ['post', 'readings'], ['post', 'work-orders'], ['put', 'work-orders/'.$workOrder['id'].'/details'],
        ['post', 'work-orders/'.$workOrder['id'].'/start'], ['post', 'work-orders/'.$workOrder['id'].'/tasks/'.$uuid.'/toggle'], ['post', 'work-orders/'.$workOrder['id'].'/parts'],
        ['post', 'work-orders/'.$workOrder['id'].'/downtime'], ['post', 'work-orders/'.$workOrder['id'].'/wait-parts'], ['post', 'work-orders/'.$workOrder['id'].'/complete'],
        ['post', 'work-orders/'.$workOrder['id'].'/verify'], ['post', 'work-orders/'.$workOrder['id'].'/cancel'],
    ];

    foreach ($writes as [$method, $path]) {
        $this->{$method.'Json'}(QMC_API.'/'.$path, [])->assertForbidden();
    }

    // Nothing changed.
    qmcActAs($this, 'admin');
    app(TenantContext::class)->setTenant($this->tenant);
    $this->getJson(QMC_API.'/inspection-plans/'.$plan['id'])->assertOk()->assertJsonPath('data.status', 'active');
    $this->getJson(QMC_API.'/work-orders/'.$workOrder['id'])->assertOk()->assertJsonPath('data.status', 'scheduled');
    $this->getJson(QMC_API.'/eight-d/'.$report['id'])->assertOk()->assertJsonPath('data.status', 'open');
});

test('roles that work in the plant write but only approvers sign off', function (): void {
    $asset = qmcAsset($this);
    $report = qmcEightD($this);

    foreach (['technician', 'production', 'member'] as $role) {
        qmcActAs($this, $role);
        $this->postJson(QMC_API.'/work-orders', ['asset_id' => (string) $asset->id, 'kind' => 'preventive', 'title' => 'By '.$role])->assertCreated();
        $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/close')->assertForbidden();
    }

    // The owner and the administrator may close (here the discipline gate answers instead of the policy).
    foreach (['owner', 'admin'] as $role) {
        qmcActAs($this, $role);
        qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/close'), 'discipline');
    }
});
