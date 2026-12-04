<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\IndustrialEam\Models\EamAsset;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
});

afterEach(function (): void {
    eamThaw();
});

it('builds the plant > department > line > machine > sub-assembly hierarchy', function (): void {
    $chain = eamChain($this, 'H');

    $this->getJson(EAM_API."/assets/{$chain['subassembly']}")->assertOk()
        ->assertJsonPath('data.hierarchy_level', 'subassembly')
        ->assertJsonPath('data.parent_asset_id', $chain['machine'])
        ->assertJsonPath('data.status', 'operational')
        ->assertJsonPath('data.children_count', 0);

    $this->getJson(EAM_API."/assets/{$chain['plant']}")->assertOk()
        ->assertJsonPath('data.hierarchy_level', 'plant')
        ->assertJsonPath('data.parent_asset_id', null)
        ->assertJsonPath('data.children_count', 1);

    expect(EamAsset::query()->withoutGlobalScopes()->count())->toBe(5);
});

it('refuses a child that does not sit strictly below its parent', function (): void {
    $chain = eamChain($this, 'L');

    $response = $this->postJson(EAM_API.'/assets', ['asset_code' => 'BAD-1', 'name' => 'Department under a machine', 'hierarchy_level' => 'department', 'parent_asset_id' => $chain['machine']]);
    eamAssertProblem($response, 422, 'parent_level_invalid');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.parent_level_invalid', ['level' => 'department', 'parent_level' => 'machine']));

    // Same level as the parent is refused as well.
    eamAssertProblem($this->postJson(EAM_API.'/assets', ['asset_code' => 'BAD-2', 'name' => 'Plant under a plant', 'hierarchy_level' => 'plant', 'parent_asset_id' => $chain['plant']]), 422, 'parent_level_invalid');

    // A parent that does not exist.
    eamAssertProblem($this->postJson(EAM_API.'/assets', ['asset_code' => 'BAD-3', 'name' => 'Orphan', 'hierarchy_level' => 'machine', 'parent_asset_id' => (string) Str::uuid()]), 404, 'parent_not_found');

    expect(EamAsset::query()->withoutGlobalScopes()->whereIn('asset_code', ['BAD-1', 'BAD-2', 'BAD-3'])->count())->toBe(0);
});

it('refuses a move that creates a cycle', function (): void {
    $chain = eamChain($this, 'C');

    // The department becomes a sub-assembly under its own line (whose parent is the department).
    eamAssertProblem(
        $this->putJson(EAM_API."/assets/{$chain['department']}", ['hierarchy_level' => 'subassembly', 'parent_asset_id' => $chain['line']]),
        422,
        'parent_cycle',
    );

    // An asset cannot be its own parent.
    eamAssertProblem(
        $this->putJson(EAM_API."/assets/{$chain['department']}", ['hierarchy_level' => 'machine', 'parent_asset_id' => $chain['department']]),
        422,
        'parent_cycle',
    );

    $this->getJson(EAM_API."/assets/{$chain['department']}")->assertOk()
        ->assertJsonPath('data.hierarchy_level', 'department')
        ->assertJsonPath('data.parent_asset_id', $chain['plant']);
});

it('moves an asset under a valid new parent', function (): void {
    $chain = eamChain($this, 'M');
    $otherLine = eamAsset($this, 'M-LINE2', 'line', $chain['department']);

    $this->putJson(EAM_API."/assets/{$chain['machine']}", ['parent_asset_id' => $otherLine])->assertOk()
        ->assertJsonPath('data.parent_asset_id', $otherLine);

    $this->getJson(EAM_API."/assets/{$otherLine}")->assertOk()->assertJsonPath('data.children_count', 1);
    $this->getJson(EAM_API."/assets/{$chain['line']}")->assertOk()->assertJsonPath('data.children_count', 0);
});

it('does not delete an asset with children or open work orders', function (): void {
    $chain = eamChain($this, 'D');

    $response = $this->deleteJson(EAM_API."/assets/{$chain['plant']}");
    eamAssertProblem($response, 422, 'asset_has_children');

    $leaf = eamAsset($this, 'D-LEAF', 'machine', $chain['line']);
    $workOrderId = eamBreakdown($this, $leaf);

    eamAssertProblem($this->deleteJson(EAM_API."/assets/{$leaf}"), 422, 'asset_has_open_work_orders');

    // Once the work order is cancelled the asset can go.
    $this->postJson(EAM_API."/work-orders/{$workOrderId}/cancel", ['reason' => 'Raised by mistake'])->assertOk();
    $this->deleteJson(EAM_API."/assets/{$leaf}")->assertOk();
    $this->getJson(EAM_API."/assets/{$leaf}")->assertNotFound();
});

it('defaults the QR tag to EAM:<code> and keeps an explicit one', function (): void {
    $defaulted = eamAsset($this, 'QR-1');
    $explicit = eamAsset($this, 'QR-2', 'machine', null, ['asset_tag_qr' => 'PLANT-A/QR-2']);

    $this->getJson(EAM_API."/assets/{$defaulted}")->assertOk()->assertJsonPath('data.asset_tag_qr', 'EAM:QR-1');
    $this->getJson(EAM_API."/assets/{$explicit}")->assertOk()->assertJsonPath('data.asset_tag_qr', 'PLANT-A/QR-2');

    $this->postJson(EAM_API.'/assets', ['asset_code' => 'QR-3', 'name' => 'Clashing tag', 'asset_tag_qr' => 'EAM:QR-1'])
        ->assertStatus(422)->assertJsonValidationErrors(['asset_tag_qr']);
});

it('finds an asset by scanned QR tag or by code', function (): void {
    $id = eamAsset($this, 'SCAN-1');
    $custom = eamAsset($this, 'SCAN-2', 'machine', null, ['asset_tag_qr' => 'ROW7/SCAN-2']);

    $this->getJson(EAM_API.'/assets/by-qr/EAM:SCAN-1')->assertOk()->assertJsonPath('data.id', $id);
    $this->getJson(EAM_API.'/assets/by-qr/scan-1')->assertOk()->assertJsonPath('data.id', $id);
    $this->getJson(EAM_API.'/assets/by-qr/ROW7/SCAN-2')->assertOk()->assertJsonPath('data.id', $custom);

    $response = $this->getJson(EAM_API.'/assets/by-qr/EAM:UNKNOWN');
    eamAssertProblem($response, 404, 'asset_not_found');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.asset_not_found', ['tag' => 'EAM:UNKNOWN']));
});

it('serves the hierarchy as a nested tree, roots first', function (): void {
    $chain = eamChain($this, 'T');
    $secondPlant = eamAsset($this, 'U-PLANT', 'plant');

    $response = $this->getJson(EAM_API.'/assets/tree')->assertOk();

    $response->assertJsonCount(2, 'data')
        ->assertJsonPath('data.0.id', $chain['plant'])
        ->assertJsonPath('data.0.asset_code', 'T-PLANT')
        ->assertJsonPath('data.0.children.0.asset_code', 'T-DEP')
        ->assertJsonPath('data.0.children.0.children.0.asset_code', 'T-LINE')
        ->assertJsonPath('data.0.children.0.children.0.children.0.asset_code', 'T-MACH')
        ->assertJsonPath('data.0.children.0.children.0.children.0.children.0.asset_code', 'T-SUB')
        ->assertJsonPath('data.0.children.0.children.0.children.0.children.0.children', [])
        ->assertJsonPath('data.1.id', $secondPlant)
        ->assertJsonPath('data.1.children', []);
});

it('rejects a duplicate asset code and validates the payload', function (): void {
    eamAsset($this, 'DUP-1');

    $this->postJson(EAM_API.'/assets', ['asset_code' => 'DUP-1', 'name' => 'Again'])->assertStatus(422)->assertJsonValidationErrors(['asset_code']);
    $this->postJson(EAM_API.'/assets', ['name' => 'No code'])->assertStatus(422)->assertJsonValidationErrors(['asset_code']);
    $this->postJson(EAM_API.'/assets', ['asset_code' => 'DUP-2', 'name' => 'Bad level', 'hierarchy_level' => 'galaxy'])->assertStatus(422)->assertJsonValidationErrors(['hierarchy_level']);
    $this->postJson(EAM_API.'/assets', ['asset_code' => 'DUP-3', 'name' => 'Bad class', 'criticality_class' => 'Z'])->assertStatus(422)->assertJsonValidationErrors(['criticality_class']);

    // A deleted code is free again.
    $id = eamAsset($this, 'DUP-4');
    $this->deleteJson(EAM_API."/assets/{$id}")->assertOk();
    eamAsset($this, 'DUP-4');
});

it('follows the country of the company for the default jurisdiction', function (): void {
    $italian = eamAsset($this, 'JUR-IT');
    $this->getJson(EAM_API."/assets/{$italian}")->assertOk()->assertJsonPath('data.jurisdiction', 'IT_DLGS81');

    // An explicit jurisdiction wins over the country.
    $explicit = eamAsset($this, 'JUR-IT-CH', 'machine', null, ['jurisdiction' => 'CH_SUVA']);
    $this->getJson(EAM_API."/assets/{$explicit}")->assertOk()->assertJsonPath('data.jurisdiction', 'CH_SUVA');

    eamOtherCompany('Alpina SA', 'CH');

    $swiss = eamAsset($this, 'JUR-CH');
    $this->getJson(EAM_API."/assets/{$swiss}")->assertOk()->assertJsonPath('data.jurisdiction', 'CH_SUVA');

    $swissExplicit = eamAsset($this, 'JUR-CH-IT', 'machine', null, ['jurisdiction' => 'IT_DLGS81']);
    $this->getJson(EAM_API."/assets/{$swissExplicit}")->assertOk()->assertJsonPath('data.jurisdiction', 'IT_DLGS81');
});

it('updates the master data but not the counters', function (): void {
    $id = eamAsset($this, 'UPD-1', 'machine', null, ['running_hours_counter' => 10, 'replacement_value' => 5000]);

    $this->putJson(EAM_API."/assets/{$id}", [
        'name' => 'Renamed press',
        'criticality_class' => 'A_CriticalBottleneck',
        'replacement_value' => 8000,
        'manufacturer' => 'Schuler',
        'running_hours_counter' => 999,
    ])->assertOk()
        ->assertJsonPath('data.name', 'Renamed press')
        ->assertJsonPath('data.criticality_class', 'A_CriticalBottleneck')
        ->assertJsonPath('data.replacement_value', 8000.0)
        ->assertJsonPath('data.manufacturer', 'Schuler')
        ->assertJsonPath('data.running_hours_counter', 10.0);
});

it('filters and searches the asset list', function (): void {
    $chain = eamChain($this, 'F');
    eamAsset($this, 'F-OTHER', 'machine', null, ['criticality_class' => 'A_CriticalBottleneck', 'serial_number' => 'SN-98765']);
    $this->putJson(EAM_API."/assets/{$chain['subassembly']}", ['status' => 'decommissioned'])->assertOk();

    $this->getJson(EAM_API.'/assets')->assertOk()->assertJsonPath('meta.total', 6);
    $this->getJson(EAM_API.'/assets?hierarchy_level=machine')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(EAM_API.'/assets?criticality_class=A_CriticalBottleneck')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.asset_code', 'F-OTHER');
    $this->getJson(EAM_API.'/assets?status=decommissioned')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.asset_code', 'F-SUB');
    $this->getJson(EAM_API.'/assets?q=sn-987')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.asset_code', 'F-OTHER');
    $this->getJson(EAM_API.'/assets?q=f-mach')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(EAM_API."/assets?parent_asset_id={$chain['line']}")->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.id', $chain['machine']);
    $this->getJson(EAM_API.'/assets?jurisdiction=CH_SUVA')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(EAM_API.'/assets?per_page=2')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.last_page', 3);
});

it('counts the open work orders of an asset', function (): void {
    $id = eamAsset($this, 'OPEN-1');
    $this->getJson(EAM_API."/assets/{$id}")->assertOk()->assertJsonPath('data.open_work_orders', 0);

    eamBreakdown($this, $id);

    $this->getJson(EAM_API."/assets/{$id}")->assertOk()->assertJsonPath('data.open_work_orders', 1)->assertJsonPath('data.status', 'breakdown_stopped');
});
