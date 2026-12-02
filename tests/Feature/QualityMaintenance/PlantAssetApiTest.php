<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\AssetManagement\Models\AssetMeterReading;
use Modules\QualityMaintenance\Models\PlantAssetProfile;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => qmcSetUp($this));

test('an asset without a profile is reported with the defaults', function (): void {
    $asset = qmcAsset($this);

    $this->getJson(QMC_API.'/assets/'.$asset->id.'/profile')->assertOk()
        ->assertJsonPath('data.asset_id', $asset->id)
        ->assertJsonPath('data.code', $asset->asset_number)
        ->assertJsonPath('data.has_profile', false)
        ->assertJsonPath('data.criticality', 'medium')
        ->assertJsonPath('data.operational_status', 'operational')
        ->assertJsonPath('data.node_type', 'machine')
        ->assertJsonPath('data.hours_meter_code', 'hours')
        ->assertJsonPath('data.cycles_meter_code', 'cycles')
        ->assertJsonPath('data.cycle_count', 0)
        ->assertJsonPath('data.open_work_orders', 0);

    $this->getJson(QMC_API.'/assets/'.Str::uuid().'/profile')->assertNotFound();
    expect(PlantAssetProfile::query()->count())->toBe(0);
});

test('the profile of an asset is created and changed in place', function (): void {
    $asset = qmcAsset($this);

    $this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', [
        'criticality' => 'critical', 'node_type' => 'machine', 'manufacturer' => 'DMG MORI', 'model' => 'DMU 50', 'technical_specs' => ['power_kw' => 22], 'spare_parts' => [],
    ])->assertOk()
        ->assertJsonPath('data.has_profile', true)
        ->assertJsonPath('data.criticality', 'critical')
        ->assertJsonPath('data.manufacturer', 'DMG MORI')
        ->assertJsonPath('data.technical_specs.power_kw', 22);

    $this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['operational_status' => 'degraded', 'hours_meter_code' => 'spindle_hours'])->assertOk()
        ->assertJsonPath('data.criticality', 'critical')
        ->assertJsonPath('data.operational_status', 'degraded')
        ->assertJsonPath('data.hours_meter_code', 'spindle_hours');

    expect(PlantAssetProfile::query()->where('asset_id', $asset->id)->count())->toBe(1);
});

test('the profile is validated', function (): void {
    $asset = qmcAsset($this);

    qmcAssertInvalid($this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['criticality' => 'extreme']), 'criticality');
    qmcAssertInvalid($this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['operational_status' => 'asleep']), 'operational_status');
    qmcAssertInvalid($this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['node_type' => 'planet']), 'node_type');
    qmcAssertInvalid($this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['operating_hours' => -1]), 'operating_hours');
    qmcAssertInvalid($this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['hours_meter_code' => 'bad code']), 'hours_meter_code');
    qmcAssertInvalid($this->putJson(QMC_API.'/assets/'.$asset->id.'/profile', ['spare_parts' => [['product_id' => (string) Str::uuid(), 'quantity' => 1]]]), 'spare_parts.0.product_id');
    $this->putJson(QMC_API.'/assets/'.Str::uuid().'/profile', ['criticality' => 'low'])->assertNotFound();
});

test('the plant tree nests the assets by parent and the flat list is paginated', function (): void {
    $site = qmcAsset($this, ['name' => 'A Site']);
    $line = qmcAsset($this, ['name' => 'B Line', 'parent_asset_id' => $site->id]);
    $machine = qmcAsset($this, ['name' => 'C Machine', 'parent_asset_id' => $line->id]);
    $sub = qmcAsset($this, ['name' => 'D Spindle', 'parent_asset_id' => $machine->id]);
    $other = qmcAsset($this, ['name' => 'E Standalone']);

    qmcProfile($this, (string) $site->id, ['node_type' => 'site', 'criticality' => 'medium']);
    qmcProfile($this, (string) $line->id, ['node_type' => 'line', 'criticality' => 'high']);
    qmcProfile($this, (string) $machine->id, ['node_type' => 'machine', 'criticality' => 'critical']);
    qmcProfile($this, (string) $sub->id, ['node_type' => 'sub_assembly', 'criticality' => 'critical']);

    $tree = $this->getJson(QMC_API.'/assets?tree=1')->assertOk()->assertJsonCount(2, 'data')->json('data');

    expect($tree[0]['asset_id'])->toBe((string) $site->id)
        ->and($tree[0]['children'][0]['asset_id'])->toBe((string) $line->id)
        ->and($tree[0]['children'][0]['children'][0]['asset_id'])->toBe((string) $machine->id)
        ->and($tree[0]['children'][0]['children'][0]['children'][0]['asset_id'])->toBe((string) $sub->id)
        ->and($tree[0]['children'][0]['children'][0]['children'][0]['node_type'])->toBe('sub_assembly')
        ->and($tree[1]['asset_id'])->toBe((string) $other->id)
        ->and($tree[1])->not->toHaveKey('children');

    // An asset whose parent is filtered out becomes a root of the filtered tree.
    $critical = $this->getJson(QMC_API.'/assets?tree=1&criticality=critical')->assertOk()->assertJsonCount(1, 'data')->json('data');
    expect($critical[0]['asset_id'])->toBe((string) $machine->id)->and($critical[0]['children'][0]['asset_id'])->toBe((string) $sub->id);

    $this->getJson(QMC_API.'/assets?per_page=2')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 5)->assertJsonPath('meta.last_page', 3);
    $this->getJson(QMC_API.'/assets?node_type=line')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_id', (string) $line->id);
    $this->getJson(QMC_API.'/assets?parent_asset_id='.$machine->id)->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_id', (string) $sub->id);
    $this->getJson(QMC_API.'/assets?q=standalone')->assertOk()->assertJsonCount(1, 'data');

    // An asset without a profile counts as a medium criticality machine.
    $this->getJson(QMC_API.'/assets?criticality=medium&node_type=machine')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_id', (string) $other->id);
});

test('the status filter and the closed assets of the plant list', function (): void {
    $running = qmcAsset($this, ['name' => 'Running']);
    $down = qmcAsset($this, ['name' => 'Down']);
    $disposed = qmcAsset($this, ['name' => 'Gone']);
    $disposed->update(['status' => 'disposed']);
    qmcProfile($this, (string) $down->id, ['operational_status' => 'breakdown']);

    $this->getJson(QMC_API.'/assets')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(QMC_API.'/assets?include_closed=1')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(QMC_API.'/assets?status=breakdown')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_id', (string) $down->id);
    $this->getJson(QMC_API.'/assets?status=operational')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_id', (string) $running->id);
});

test('running hours and cycles only grow and are written as meter readings', function (): void {
    $asset = qmcAsset($this);

    $this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => 120.5, 'cycle_count' => 1000, 'notes' => 'Shift handover'])->assertOk()
        ->assertJsonPath('data.operating_hours', 120.5)
        ->assertJsonPath('data.cycle_count', 1000)
        ->assertJsonPath('data.has_profile', true);

    expect((float) AssetMeterReading::query()->where('asset_id', $asset->id)->where('meter_code', 'hours')->value('reading_value'))->toBe(120.5)
        ->and((float) AssetMeterReading::query()->where('asset_id', $asset->id)->where('meter_code', 'cycles')->value('reading_value'))->toBe(1000.0);

    // Lower values are refused and nothing changes; the same value is accepted.
    qmcAssertInvalid($this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => 100]), 'operating_hours');
    qmcAssertInvalid($this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['cycle_count' => 999]), 'cycle_count');
    qmcAssertInvalid($this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => 130, 'cycle_count' => 10]), 'cycle_count');
    $this->getJson(QMC_API.'/assets/'.$asset->id.'/profile')->assertOk()->assertJsonPath('data.operating_hours', 120.5)->assertJsonPath('data.cycle_count', 1000);

    $this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => 120.5])->assertOk();
    $this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => 130.25])->assertOk()->assertJsonPath('data.operating_hours', 130.25)->assertJsonPath('data.cycle_count', 1000);

    qmcAssertInvalid($this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', []), 'operating_hours');
    qmcAssertInvalid($this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => -3]), 'operating_hours');
});

test('the history gathers plans, work orders, meter and condition readings of the asset', function (): void {
    $asset = qmcAsset($this);
    $this->postJson(QMC_API.'/assets/'.$asset->id.'/meter', ['operating_hours' => 50])->assertOk();
    qmcMaintenancePlan($this, (string) $asset->id);
    qmcWorkOrder($this, (string) $asset->id, 'preventive');
    $rule = qmcRule($this, (string) $asset->id);
    $this->postJson(QMC_API.'/readings', ['rule_id' => $rule['id'], 'value' => 1.5])->assertCreated();

    $this->getJson(QMC_API.'/assets/'.$asset->id.'/history')->assertOk()
        ->assertJsonPath('data.asset.asset_id', (string) $asset->id)
        ->assertJsonCount(1, 'data.plans')
        ->assertJsonCount(1, 'data.work_orders')
        ->assertJsonCount(1, 'data.meter_readings')
        ->assertJsonCount(1, 'data.condition_readings')
        ->assertJsonPath('data.summary.work_orders_total', 1)
        ->assertJsonPath('data.summary.work_orders_open', 1);

    $this->getJson(QMC_API.'/assets/'.$asset->id.'/readings')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.status', 'normal');
    $this->getJson(QMC_API.'/assets/'.Str::uuid().'/history')->assertNotFound();
});
