<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SolarOm\Models\PlantTwin;

require_once __DIR__.'/SolarOmSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    soSetUp($this);
});

it('requires authentication', function (): void {
    $this->refreshApplication();

    $this->withHeader('X-Tenant-Id', (string) $this->tenant->id)->getJson(SO_API.'/plants')->assertUnauthorized();
});

it('lets operations and finance read, keeps writing to the managing roles and closes the module to the others', function (string $role, int $read, int $write): void {
    treasuryActor($this, $role);

    foreach (['lookups', 'portfolio', 'plants', 'campaigns', 'compliance', 'work-orders'] as $path) {
        $this->getJson(SO_API.'/'.$path)->assertStatus($read);
    }

    $this->postJson(SO_API.'/plants', soPlantPayload(['code' => 'PV-'.$role]))->assertStatus($write);
})->with([
    'owner' => ['owner', 200, 201],
    'admin' => ['admin', 200, 201],
    'accountant' => ['accountant', 200, 201],
    'operations manager' => ['operations_manager', 200, 201],
    'technician' => ['technician', 200, 201],
    'member' => ['member', 200, 201],
    'read-only accountant' => ['accountant_readonly', 200, 403],
    'sales' => ['sales', 403, 403],
]);

it('registers a plant with the contract defaults of the O&M service', function (): void {
    $this->postJson(SO_API.'/plants', ['code' => 'CH-PV-9', 'name' => 'Solarpark Neun', 'country' => 'CH', 'nominal_power_kwp' => 2400, 'currency' => 'CHF'])
        ->assertCreated()
        ->assertJsonPath('data.code', 'CH-PV-9')
        ->assertJsonPath('data.country', 'CH')
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.plant_type', 'utility_scale')
        ->assertJsonPath('data.guaranteed_availability_percent', 98.5)
        ->assertJsonPath('data.irradiance_threshold_wm2', 50)
        ->assertJsonPath('data.design_pr_percent', 82.0);
});

it('refuses a duplicate plant code, an unknown country and a negative power', function (): void {
    soPlant($this);

    $this->postJson(SO_API.'/plants', soPlantPayload())->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson(SO_API.'/plants', soPlantPayload(['code' => 'X1', 'country' => 'FR']))->assertUnprocessable()->assertJsonValidationErrors(['country']);
    $this->postJson(SO_API.'/plants', soPlantPayload(['code' => 'X2', 'nominal_power_kwp' => -5]))->assertUnprocessable()->assertJsonValidationErrors(['nominal_power_kwp']);
});

it('updates and deletes a plant', function (): void {
    $plant = soPlant($this);

    $this->putJson(SO_API.'/plants/'.$plant->id, ['guaranteed_availability_percent' => 99, 'name' => 'Parco Alfa 2'])->assertOk()->assertJsonPath('data.guaranteed_availability_percent', 99.0)->assertJsonPath('data.name', 'Parco Alfa 2');
    $this->deleteJson(SO_API.'/plants/'.$plant->id)->assertOk();
    $this->getJson(SO_API.'/plants/'.$plant->id)->assertNotFound();
});

it('keeps the plants of another company out of reach', function (): void {
    $foreign = treasuryInTenant($this->otherTenant, fn (): PlantTwin => PlantTwin::query()->create(soPlantPayload(['code' => 'FOREIGN-1'])));
    soPlant($this);

    $this->getJson(SO_API.'/plants/'.$foreign->id)->assertNotFound();
    $this->getJson(SO_API.'/plants/'.$foreign->id.'/twin')->assertNotFound();
    $this->postJson(SO_API.'/plants/'.$foreign->id.'/compute', [])->assertNotFound();
    expect(collect($this->getJson(SO_API.'/plants')->assertOk()->json('data'))->pluck('code')->all())->toBe(['IT-PV-001']);
});

it('builds the digital twin from the subfield down to the module serial number and its flash test', function (): void {
    $plant = soPlant($this);
    $twin = soTwin($this, $plant, ['S1', 'S2'], 4);

    $tree = $this->getJson(SO_API.'/plants/'.$plant->id.'/twin')->assertOk()->json('data');
    $string = $tree['subfields'][0]['inverters'][0]['mppts'][0]['strings'][0];

    expect($tree['subfields'])->toHaveCount(1)
        ->and($tree['subfields'][0]['inverters'][0]['code'])->toBe('INV-1')
        ->and($tree['subfields'][0]['inverters'][0]['mppts'][0]['strings'])->toHaveCount(2)
        ->and($string['code'])->toBe('S1')
        ->and($string['registered_modules'])->toBe(4);

    $modules = $this->getJson(SO_API.'/strings/'.$twin['strings']['S1'].'/modules')->assertOk()->json('data');

    expect($modules)->toHaveCount(4)
        ->and($modules[0]['serial_number'])->toBe('SN-1')
        ->and($modules[0]['table_code'])->toBe('T1')
        ->and((float) $modules[0]['flash_test_pmax_wp'])->toBe(545.5)
        ->and($modules[0]['rma_status'])->toBe('none');
});

it('refuses a serial number registered twice and a duplicate element code', function (): void {
    $plant = soPlant($this);
    $twin = soTwin($this, $plant, ['S1', 'S2'], 2);

    $this->postJson(SO_API.'/strings/'.$twin['strings']['S2'].'/modules', ['modules' => [[
        'table_code' => 'T2', 'module_position_number' => 1, 'serial_number' => 'SN-1',
    ]]])->assertUnprocessable()->assertJsonValidationErrors(['modules.0.serial_number']);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/elements', ['element_kind' => 'inverter', 'code' => 'INV-1'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
});

it('reports the strings of a faulty inverter and the weak strings as real-time lost production', function (): void {
    $plant = soPlant($this);
    $twin = soTwin($this, $plant, ['S1', 'S2', 'S3']);

    $this->postJson(SO_API.'/plants/'.$plant->id.'/telemetry', ['days' => [], 'strings' => [
        ['code' => 'S1', 'current_a' => 9.0], ['code' => 'S2', 'current_a' => 9.1], ['code' => 'S3', 'current_a' => 6.0],
    ]])->assertOk();

    $live = $this->getJson(SO_API.'/plants/'.$plant->id.'/live-loss')->assertOk()->json('data');

    expect($live['anomalies'])->toHaveCount(1)
        ->and($live['anomalies'][0]['code'])->toBe('S3')
        ->and($live['anomalies'][0]['reason'])->toBe('current_deviation')
        ->and($live['anomalies'][0]['inverter_code'])->toBe('INV-1')
        ->and($live['lost_kw'])->toBeGreaterThan(0.0)
        ->and($live['loss_per_hour'])->toBeGreaterThan(0.0)
        ->and($live['currency'])->toBe('EUR');

    $this->postJson(SO_API.'/elements/'.$twin['inverter'].'/status', ['status' => 'fault'])->assertOk()->assertJsonPath('data.status', 'fault');

    $live = $this->getJson(SO_API.'/plants/'.$plant->id.'/live-loss')->assertOk()->json('data');

    expect($live['anomalies'])->toHaveCount(3)->and(collect($live['anomalies'])->pluck('reason')->unique()->all())->toBe(['inverter_outage']);
});

it('shows the portfolio control room with the plants below their SLA guarantee', function (): void {
    $good = soPlant($this, ['code' => 'GOOD']);
    $bad = soPlant($this, ['code' => 'BAD', 'country' => 'CH', 'currency' => 'CHF']);
    $healthy = soDays([82, 82, 82]);
    $failing = soDays([82, 82, 82], [0 => ['forced_outage_hours' => 4], 1 => ['forced_outage_hours' => 4], 2 => ['forced_outage_hours' => 4]]);

    $this->postJson(SO_API.'/plants/'.$good->id.'/telemetry', ['days' => $healthy])->assertOk();
    $this->postJson(SO_API.'/plants/'.$bad->id.'/telemetry', ['days' => $failing])->assertOk();

    $portfolio = $this->getJson(SO_API.'/portfolio')->assertOk()->json('data');

    expect($portfolio['kpis']['plants'])->toBe(2)
        ->and($portfolio['kpis']['managed_mwp'])->toBe(2.0)
        ->and($portfolio['kpis']['plants_below_sla'])->toBe(1)
        ->and(collect($portfolio['plants'])->firstWhere('code', 'GOOD')['sla_status'])->toBe('ok')
        ->and(collect($portfolio['plants'])->firstWhere('code', 'BAD')['sla_status'])->toBe('below')
        ->and(array_keys($portfolio['kpis']['lost_production_cost']))->toContain('CHF');

    expect(collect($this->getJson(SO_API.'/portfolio?country=CH')->json('data.plants'))->pluck('code')->all())->toBe(['BAD'])
        ->and(collect($this->getJson(SO_API.'/portfolio?sla_status=ok')->json('data.plants'))->pluck('code')->all())->toBe(['GOOD']);
});
