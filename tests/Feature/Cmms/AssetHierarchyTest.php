<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Cmms\Models\CmmsAsset;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => cmmsSetUp($this));

test('an asset keeps its path and depth under the five level hierarchy', function (): void {
    $chain = cmChain($this);

    $component = CmmsAsset::query()->findOrFail($chain['component']);

    expect($component->depth)->toBe(5)
        ->and($component->path)->toBe('/'.$chain['plant'].'/'.$chain['production_line'].'/'.$chain['machine'].'/'.$chain['sub_assembly'].'/'.$chain['component'].'/');
});

test('levels may be skipped but a child is always deeper than its parent', function (): void {
    $plant = cmAsset($this, 'SK-PLANT', 'plant');

    // a machine straight under a plant
    $machine = cmAsset($this, 'SK-MACH', 'machine', $plant);
    expect(CmmsAsset::query()->findOrFail($machine)->depth)->toBe(2);

    $this->postJson(CMMS_API.'/assets', ['code' => 'SK-BAD', 'name' => 'Bad', 'asset_level' => 'production_line', 'parent_id' => $machine])
        ->assertStatus(422)
        ->assertJsonPath('code', 'ASSET_LEVEL_INVALID');

    $this->postJson(CMMS_API.'/assets', ['code' => 'SK-SAME', 'name' => 'Same', 'asset_level' => 'plant', 'parent_id' => $plant])
        ->assertStatus(422)
        ->assertJsonPath('code', 'ASSET_LEVEL_INVALID');
});

test('the code is unique per company', function (): void {
    cmAsset($this, 'DUP-1', 'plant');

    $this->postJson(CMMS_API.'/assets', ['code' => 'DUP-1', 'name' => 'Again', 'asset_level' => 'plant'])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['code']);
});

test('the tree nests the assets and counts the open work orders', function (): void {
    $chain = cmChain($this);
    $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $chain['component'], 'title' => 'Noise'])->assertCreated();

    $tree = $this->getJson(CMMS_API.'/assets/tree')->assertOk()->json('data');

    expect($tree)->toHaveCount(1)
        ->and($tree[0]['id'])->toBe($chain['plant'])
        ->and($tree[0]['children'][0]['id'])->toBe($chain['production_line'])
        ->and($tree[0]['children'][0]['children'][0]['children'][0]['children'][0]['id'])->toBe($chain['component'])
        ->and($tree[0]['children'][0]['children'][0]['children'][0]['children'][0]['open_work_orders'])->toBe(1);

    $subtree = $this->getJson(CMMS_API.'/assets/tree?root_id='.$chain['machine'])->assertOk()->json('data');
    expect($subtree)->toHaveCount(1)->and($subtree[0]['id'])->toBe($chain['machine']);
});

test('moving an asset moves its subtree and refuses a descendant as the new parent', function (): void {
    $chain = cmChain($this);
    $otherLine = cmAsset($this, 'T-LINE-2', 'production_line', $chain['plant']);

    $this->postJson(CMMS_API."/assets/{$chain['machine']}/move", ['parent_id' => $otherLine])->assertOk();

    $component = CmmsAsset::query()->findOrFail($chain['component']);
    expect($component->path)->toBe('/'.$chain['plant'].'/'.$otherLine.'/'.$chain['machine'].'/'.$chain['sub_assembly'].'/'.$chain['component'].'/')
        ->and($component->depth)->toBe(5);

    $this->postJson(CMMS_API."/assets/{$chain['machine']}/move", ['parent_id' => $chain['component']])
        ->assertStatus(422)
        ->assertJsonPath('code', 'ASSET_MOVE_INTO_DESCENDANT');
});

test('an asset with children or with work orders is not deleted', function (): void {
    $chain = cmChain($this);

    $this->deleteJson(CMMS_API."/assets/{$chain['plant']}")->assertStatus(422)->assertJsonPath('code', 'ASSET_HAS_CHILDREN');

    $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $chain['component'], 'title' => 'Noise'])->assertCreated();
    $this->deleteJson(CMMS_API."/assets/{$chain['component']}")->assertStatus(422)->assertJsonPath('code', 'ASSET_HAS_HISTORY');

    $lonely = cmAsset($this, 'LONELY', 'plant');
    $this->deleteJson(CMMS_API."/assets/{$lonely}")->assertOk();
    expect(CmmsAsset::query()->whereKey($lonely)->exists())->toBeFalse();
});

test('an asset carries its identity, specs and meter configuration', function (): void {
    $id = cmAsset($this, 'PRESS-01', 'machine', null, [
        'serial_number' => 'SN-123', 'manufacturer' => 'Bosch', 'model' => 'X1', 'manufacture_year' => 2019, 'installation_date' => '2020-03-01',
        'warranty_expires_at' => '2025-03-01', 'criticality' => 'critical', 'location' => 'Hall 2', 'department' => 'Pressing',
        'specs' => ['power_kw' => 75, 'voltage' => '400V'], 'barcode' => 'QR-PRESS-01', 'meter_type' => 'operating_hours',
    ]);

    $this->getJson(CMMS_API."/assets/{$id}")->assertOk()
        ->assertJsonPath('data.criticality', 'critical')
        ->assertJsonPath('data.specs.power_kw', 75)
        ->assertJsonPath('data.meter_unit', 'h')
        ->assertJsonPath('data.barcode', 'QR-PRESS-01');

    $this->putJson(CMMS_API."/assets/{$id}", ['operational_status' => 'standby', 'name' => 'Press renamed'])->assertOk()
        ->assertJsonPath('data.operational_status', 'standby')
        ->assertJsonPath('data.name', 'Press renamed');

    $this->getJson(CMMS_API.'/assets?search=press&criticality=critical')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CMMS_API.'/assets?asset_level=plant')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the summary shows the breadcrumb and the open work orders of the subtree', function (): void {
    $chain = cmChain($this);
    $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $chain['component'], 'title' => 'Noise'])->assertCreated();

    $this->getJson(CMMS_API."/assets/{$chain['machine']}/summary")->assertOk()
        ->assertJsonPath('data.open_work_orders', 1)
        ->assertJsonPath('data.children_count', 1)
        ->assertJsonPath('data.breadcrumb.0.id', $chain['plant'])
        ->assertJsonPath('data.breadcrumb.2.id', $chain['machine']);
});

test('assets of another company are not reachable', function (): void {
    $id = cmAsset($this, 'MINE', 'plant');

    $other = logisticsTenant('Altra Azienda');
    app(TenantContext::class)->setTenant($other);
    logisticsUser($other);

    $this->getJson(CMMS_API."/assets/{$id}")->assertNotFound();
    $this->getJson(CMMS_API.'/assets')->assertOk()->assertJsonPath('meta.total', 0);
});
