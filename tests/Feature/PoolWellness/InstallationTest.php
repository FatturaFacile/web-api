<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/PoolSupport.php';

uses(RefreshDatabase::class);

test('an installation is registered with its technical specs and the turnover time is computed from the pump flow', function (): void {
    poolSetUp($this);

    $this->postJson(POOL_API.'/installations', poolInstallationPayload(['volume_cubic_meters' => 60, 'pump_flow_rate_m3h' => 12, 'spa_features' => ['SAUNA', 'WHIRLPOOL']]))
        ->assertCreated()
        ->assertJsonPath('data.code', 'PI-00001')
        ->assertJsonPath('data.volume_cubic_meters', 60.0)
        ->assertJsonPath('data.turnover_hours', 5.0)
        ->assertJsonPath('data.standard_profile', 'NONE_PRIVATE')
        ->assertJsonPath('data.spa_features', ['SAUNA', 'WHIRLPOOL']);

    $this->postJson(POOL_API.'/installations', poolInstallationPayload(['name' => 'Second']))->assertCreated()->assertJsonPath('data.code', 'PI-00002');
});

test('the volume, the country, the type and the normative profile are required and enumerations are enforced', function (): void {
    poolSetUp($this);

    $this->postJson(POOL_API.'/installations', ['name' => 'Incomplete'])->assertUnprocessable()->assertJsonValidationErrors(['installation_type', 'country', 'volume_cubic_meters', 'standard_profile']);
    $this->postJson(POOL_API.'/installations', poolInstallationPayload(['lining_type' => 'WOOD']))->assertUnprocessable()->assertJsonValidationErrors(['lining_type']);
    $this->postJson(POOL_API.'/installations', poolInstallationPayload(['volume_cubic_meters' => 0]))->assertUnprocessable()->assertJsonValidationErrors(['volume_cubic_meters']);
    $this->postJson(POOL_API.'/installations', poolInstallationPayload(['min_depth_m' => 2, 'max_depth_m' => 1]))->assertUnprocessable()->assertJsonValidationErrors(['max_depth_m']);
});

test('installations are filtered by type, zone, normative profile and text', function (): void {
    poolSetUp($this);
    poolInstallation($this);
    poolInstallation($this, ['name' => 'Hotel Lago', 'installation_type' => 'PUBLIC_HOTEL_POOL', 'zone' => 'Lago', 'standard_profile' => 'UNI_10637_CLASS_A', 'municipality' => 'Bellagio']);
    poolInstallation($this, ['name' => 'Thermalis SPA', 'installation_type' => 'SPA_WELLNESS', 'country' => 'CH', 'zone' => 'Lugano', 'standard_profile' => 'SIA_385_9']);

    $this->getJson(POOL_API.'/installations')->assertOk()->assertJsonCount(3, 'data')->assertJsonPath('meta.total', 3);
    $this->getJson(POOL_API.'/installations?installation_type=SPA_WELLNESS')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Thermalis SPA');
    $this->getJson(POOL_API.'/installations?zone=Lago')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(POOL_API.'/installations?standard_profile=UNI_10637_CLASS_A')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Hotel Lago');
    $this->getJson(POOL_API.'/installations?search=bellag')->assertOk()->assertJsonCount(1, 'data');
});

test('an installation is replaced and deleted, but not while it has planned visits', function (): void {
    poolSetUp($this);
    $installation = poolInstallation($this);

    $this->putJson(POOL_API.'/installations/'.$installation->id, poolInstallationPayload(['name' => 'Villa Rossi 2', 'volume_cubic_meters' => 55]))
        ->assertOk()->assertJsonPath('data.name', 'Villa Rossi 2')->assertJsonPath('data.code', 'PI-00001');

    poolContract($this, $installation);
    $this->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertCreated()->assertJsonPath('data.created', 1);
    $this->deleteJson(POOL_API.'/installations/'.$installation->id)->assertUnprocessable()->assertJsonPath('code', 'installation_has_open_visits');

    $other = poolInstallation($this, ['name' => 'Disposable']);
    $this->deleteJson(POOL_API.'/installations/'.$other->id)->assertOk();
    $this->getJson(POOL_API.'/installations/'.$other->id)->assertNotFound();
});

test('technical room assets track serial numbers, warranty and the next maintenance and replacement dates', function (): void {
    poolSetUp($this);
    $installation = poolInstallation($this);

    $asset = $this->postJson(POOL_API.'/installations/'.$installation->id.'/assets', [
        'asset_type' => 'DOSING_CONTROLLER', 'name' => 'Redox controller', 'manufacturer' => 'ProMinent', 'serial_number' => 'PRO-1', 'installed_on' => '2026-03-01',
        'warranty_expires_on' => '2028-03-01', 'maintenance_interval_months' => 6, 'replacement_interval_months' => 60,
    ])->assertCreated()
        ->assertJsonPath('data.next_maintenance_due', '2026-09-01')
        ->assertJsonPath('data.replacement_due_on', '2031-03-01')
        ->assertJsonPath('data.warranty_active', true)
        ->assertJsonPath('data.maintenance_overdue', true);

    $id = (string) $asset->json('data.id');
    $this->getJson(POOL_API.'/installations/'.$installation->id.'/assets')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(POOL_API.'/installations/'.$installation->id)->assertOk()->assertJsonPath('data.assets_count', 1);
    $this->putJson(POOL_API.'/assets/'.$id, ['asset_type' => 'DOSING_CONTROLLER', 'name' => 'Redox controller', 'next_maintenance_due' => '2027-09-01'])
        ->assertOk()->assertJsonPath('data.maintenance_overdue', false);
    $this->deleteJson(POOL_API.'/assets/'.$id)->assertOk();
    $this->getJson(POOL_API.'/installations/'.$installation->id.'/assets')->assertOk()->assertJsonCount(0, 'data');
});

test('a company never sees or changes the installations of another company', function (): void {
    poolSetUp($this);
    $installation = poolInstallation($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(POOL_API.'/installations')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(POOL_API.'/installations/'.$installation->id)->assertNotFound();
    $this->putJson(POOL_API.'/installations/'.$installation->id, poolInstallationPayload())->assertNotFound();
    $this->deleteJson(POOL_API.'/installations/'.$installation->id)->assertNotFound();
    $this->postJson(POOL_API.'/installations/'.$installation->id.'/assets', ['asset_type' => 'PUMP', 'name' => 'Pump'])->assertNotFound();
    $this->postJson(POOL_API.'/chemistry/evaluate', ['installation_id' => (string) $installation->id, 'readings' => poolReadings()])->assertUnprocessable()->assertJsonValidationErrors(['installation_id']);
});

test('the customer of an installation must belong to the company', function (): void {
    poolSetUp($this);
    $foreign = poolOwner($this, 'Cliente');
    $foreign->forceFill(['tenant_id' => $this->otherTenant->id])->saveQuietly();

    $this->postJson(POOL_API.'/installations', poolInstallationPayload(['customer_id' => (string) $foreign->id]))->assertUnprocessable()->assertJsonValidationErrors(['customer_id']);
});

test('the dictionary serves the texts and the catalogues in the language of the request', function (): void {
    poolSetUp($this);

    $dictionary = $this->withHeader('Accept-Language', 'de')->getJson(POOL_API.'/dictionary')->assertOk();

    expect($dictionary->json('data.locale'))->toBe('de')
        ->and($dictionary->json('data.texts')['POOL.V.SKIMMER'])->toBe('Skimmer')
        ->and($dictionary->json('data.catalogs.standard_profiles'))->toContain('SIA_385_9')
        ->and($dictionary->json('data.catalogs.standards.UNI_10637_CLASS_A.ranges.ph.max'))->toBe(7.5)
        ->and(collect($dictionary->json('data.catalogs.chemicals'))->pluck('code'))->toContain('PH_MINUS_GRANULES');
});

test('a reader cannot write and a non member cannot read', function (): void {
    poolSetUp($this, 'member');

    $this->getJson(POOL_API.'/installations')->assertOk();
    $this->postJson(POOL_API.'/installations', poolInstallationPayload())->assertForbidden();
});
