<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\IndustrialEam\Models\EamAsset;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
    $this->assetId = eamAsset($this, 'ACC-1', 'machine');
    $this->planId = eamPlan($this, $this->assetId);
    $this->workOrderId = eamBreakdown($this, $this->assetId);
});

afterEach(function (): void {
    eamThaw();
});

it('refuses unauthenticated requests', function (): void {
    $this->app['auth']->forgetGuards();

    foreach (['assets', 'assets/tree', 'preventive-plans', 'work-orders', 'mro-spares', 'safety-register', 'safety-register/due', 'dashboard', 'dictionary', 'catalogs'] as $path) {
        $this->getJson(EAM_API.'/'.$path)->assertUnauthorized();
    }

    $this->postJson(EAM_API.'/assets', ['asset_code' => 'NO', 'name' => 'No'])->assertUnauthorized();
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'failure_description' => 'No'])->assertUnauthorized();
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertUnauthorized();
});

it('lets a plain member read the module but write nothing', function (): void {
    logisticsUser($this->tenant, 'member');

    $this->getJson(EAM_API.'/assets')->assertOk();
    $this->getJson(EAM_API.'/assets/tree')->assertOk();
    $this->getJson(EAM_API."/assets/{$this->assetId}")->assertOk();
    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertOk();
    $this->getJson(EAM_API.'/preventive-plans')->assertOk();
    $this->getJson(EAM_API.'/work-orders')->assertOk();
    $this->getJson(EAM_API."/work-orders/{$this->workOrderId}")->assertOk();
    $this->getJson(EAM_API.'/mro-spares')->assertOk();
    $this->getJson(EAM_API.'/mro-spares/alerts')->assertOk();
    $this->getJson(EAM_API.'/safety-register')->assertOk();
    $this->getJson(EAM_API.'/safety-register/due')->assertOk();
    $this->getJson(EAM_API.'/safety-register/schedules')->assertOk();
    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk();
    $this->getJson(EAM_API.'/dashboard')->assertOk();
    $this->getJson(EAM_API.'/catalogs')->assertOk();
    $this->getJson(EAM_API.'/dictionary')->assertOk();
    $this->getJson(EAM_API.'/lookups/users')->assertOk();

    $this->postJson(EAM_API.'/assets', ['asset_code' => 'NO', 'name' => 'No'])->assertForbidden();
    $this->putJson(EAM_API."/assets/{$this->assetId}", ['name' => 'No'])->assertForbidden();
    $this->deleteJson(EAM_API."/assets/{$this->assetId}")->assertForbidden();
    $this->postJson(EAM_API."/assets/{$this->assetId}/counters", ['running_hours' => 5, 'source' => 'manual'])->assertForbidden();
    $this->postJson(EAM_API.'/preventive-plans', ['asset_id' => $this->assetId, 'plan_code' => 'NO', 'title' => 'No', 'trigger_type' => 'CalendarDays', 'calendar_interval_days' => 5])->assertForbidden();
    $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertForbidden();
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'failure_description' => 'No'])->assertForbidden();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/start")->assertForbidden();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/cancel")->assertForbidden();
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $this->assetId, 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => 1])->assertForbidden();
    $this->postJson(EAM_API.'/safety-register/inspections', ['asset_id' => $this->assetId, 'inspection_type' => 'machine_register', 'outcome' => 'Compliant', 'inspector_name' => 'No'])->assertForbidden();
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->assetId, 'inspection_type' => 'machine_register'])->assertForbidden();

    expect(EamAsset::query()->withoutGlobalScopes()->count())->toBe(1);
});

it('lets the operational roles write', function (string $role): void {
    logisticsUser($this->tenant, $role);

    $this->postJson(EAM_API.'/assets', ['asset_code' => 'ROLE-'.Str::upper($role), 'name' => 'Written by '.$role, 'hierarchy_level' => 'machine'])->assertCreated();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/assign", ['assigned_technician_id' => (string) $this->actor->id])->assertOk();
})->with(['technician', 'production', 'operations_manager']);

it('reads the registry of the current company only', function (): void {
    $other = eamOtherCompany('Altra Spa');
    expect($other['tenant']->id)->not->toBe($this->tenant->id);

    $this->getJson(EAM_API.'/assets')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EAM_API.'/assets/tree')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EAM_API.'/preventive-plans')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EAM_API.'/work-orders')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EAM_API.'/dashboard')->assertOk()->assertJsonPath('data.assets_total', 0)->assertJsonPath('data.open_breakdowns', 0);
    $this->getJson(EAM_API.'/safety-register')->assertOk()->assertJsonCount(0, 'data');
});

it('answers 404 to a record of another company, whatever the verb', function (): void {
    eamOtherCompany('Altra Spa');
    $unknown = (string) Str::uuid();

    $this->getJson(EAM_API."/assets/{$this->assetId}")->assertNotFound();
    $this->putJson(EAM_API."/assets/{$this->assetId}", ['name' => 'Hijacked'])->assertNotFound();
    $this->deleteJson(EAM_API."/assets/{$this->assetId}")->assertNotFound();
    $this->postJson(EAM_API."/assets/{$this->assetId}/counters", ['running_hours' => 5, 'source' => 'manual'])->assertNotFound();
    $this->getJson(EAM_API."/assets/{$this->assetId}/kpis")->assertNotFound();
    $this->getJson(EAM_API.'/assets/by-qr/EAM:ACC-1')->assertNotFound()->assertJsonPath('code', 'asset_not_found');

    $this->getJson(EAM_API."/preventive-plans/{$this->planId}")->assertNotFound();
    $this->putJson(EAM_API."/preventive-plans/{$this->planId}", ['title' => 'Hijacked'])->assertNotFound();
    $this->deleteJson(EAM_API."/preventive-plans/{$this->planId}")->assertNotFound();

    $this->getJson(EAM_API."/work-orders/{$this->workOrderId}")->assertNotFound();
    $this->putJson(EAM_API."/work-orders/{$this->workOrderId}", ['priority' => 'Low'])->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/assign", ['assigned_technician_id' => $unknown])->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/sign-loto", ['completed_steps' => [1], 'signature' => 'Intruder'])->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/start")->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/pending-parts")->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/consume-parts", ['parts' => [['warehouse_item_id' => $unknown, 'consumed_qty' => 1]]])->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/complete", ['internal_labor_hours' => 1, 'operator_signature' => 'AA', 'technician_signature' => 'BB'])->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/verify-close")->assertNotFound();
    $this->postJson(EAM_API."/work-orders/{$this->workOrderId}/cancel")->assertNotFound();

    // Creating something on the asset of another company is refused too.
    $this->postJson(EAM_API.'/work-orders', ['asset_id' => $this->assetId, 'maintenance_type' => 'Preventive'])->assertNotFound();
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'failure_description' => 'Foreign asset'])->assertNotFound();
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_tag_qr' => 'EAM:ACC-1', 'failure_description' => 'Foreign tag'])->assertNotFound()->assertJsonPath('code', 'asset_not_found');
    $this->postJson(EAM_API.'/preventive-plans', ['asset_id' => $this->assetId, 'plan_code' => 'FOREIGN', 'title' => 'Foreign', 'trigger_type' => 'CalendarDays', 'calendar_interval_days' => 5])->assertNotFound();
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $this->assetId, 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => 1])->assertNotFound();
    $this->postJson(EAM_API.'/safety-register/inspections', ['asset_id' => $this->assetId, 'inspection_type' => 'machine_register', 'outcome' => 'Compliant', 'inspector_name' => 'Intruder'])->assertNotFound();
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->assetId, 'inspection_type' => 'machine_register'])->assertNotFound();

    $asset = EamAsset::query()->withoutGlobalScopes()->findOrFail($this->assetId);
    expect($asset->name)->toBe('Asset ACC-1')->and($asset->status->value)->toBe('breakdown_stopped');
});

it('allows the same asset code in two companies', function (): void {
    eamOtherCompany('Altra Spa');

    $this->postJson(EAM_API.'/assets', ['asset_code' => 'ACC-1', 'name' => 'Same code, other company', 'hierarchy_level' => 'plant'])->assertCreated();

    expect(EamAsset::query()->withoutGlobalScopes()->where('asset_code', 'ACC-1')->count())->toBe(2);
});
