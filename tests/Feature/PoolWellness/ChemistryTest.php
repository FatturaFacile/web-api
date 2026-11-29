<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PoolWellness\Models\ChemicalDosingRule;
use Modules\PoolWellness\Models\WaterChemistryLog;

require_once __DIR__.'/PoolSupport.php';

uses(RefreshDatabase::class);

test('the Langelier index and the water balance state are computed from temperature, TDS, calcium hardness and alkalinity', function (): void {
    poolSetUp($this);

    $balanced = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings(['ph' => 7.4, 'tds_mg_l' => 1000])])->assertOk();
    $corrosive = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings(['ph' => 6.8, 'tds_mg_l' => 1000])])->assertOk();
    $scale = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings(['ph' => 7.9, 'tds_mg_l' => 1000])])->assertOk();

    expect($balanced->json('data.lsi.value'))->toBe(-0.13)
        ->and($balanced->json('data.lsi.state'))->toBe('BALANCED')
        ->and($balanced->json('data.tds_estimated'))->toBeFalse()
        ->and($corrosive->json('data.lsi.state'))->toBe('CORROSIVE')
        ->and($scale->json('data.lsi.state'))->toBe('SCALE_FORMING')
        ->and(collect($corrosive->json('data.corrective_actions'))->pluck('code'))->toContain('CORROSIVE_WATER_ADJUST');
});

test('a missing TDS is estimated and flagged, a missing calcium hardness leaves the index empty', function (): void {
    poolSetUp($this);

    $estimated = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings()])->assertOk();
    $incomplete = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => ['ph' => 7.2, 'free_chlorine_mg_l' => 1.0]])->assertOk();

    expect($estimated->json('data.tds_estimated'))->toBeTrue()
        ->and($estimated->json('data.readings.tds_mg_l'))->toBeGreaterThan(0)
        ->and($incomplete->json('data.lsi'))->toBeNull();
});

test('the combined chlorine is total minus free and never taken from the client', function (): void {
    poolSetUp($this);

    $response = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings(['free_chlorine_mg_l' => 1.0, 'total_chlorine_mg_l' => 1.3, 'combined_chlorine_mg_l' => 9])])->assertOk();

    expect($response->json('data.readings.combined_chlorine_mg_l'))->toBe(0.3);
});

test('the evaluation follows the normative profile of the installation and writes the corrective actions', function (): void {
    poolSetUp($this);
    $hotel = poolInstallation($this, ['installation_type' => 'PUBLIC_HOTEL_POOL', 'standard_profile' => 'UNI_10637_CLASS_A', 'volume_cubic_meters' => 180]);
    $readings = poolReadings(['ph' => 7.9, 'free_chlorine_mg_l' => 0.9, 'total_chlorine_mg_l' => 1.5, 'cyanuric_acid_mg_l' => 90, 'redox_potential_mv' => 640]);

    $response = $this->postJson(POOL_API.'/chemistry/evaluate', ['installation_id' => (string) $hotel->id, 'readings' => $readings])->assertOk();
    $codes = collect($response->json('data.corrective_actions'))->pluck('code');
    $statuses = collect($response->json('data.compliance.parameters'))->pluck('status', 'key');
    $breakpoint = collect($response->json('data.corrective_actions'))->firstWhere('code', 'BREAKPOINT_CHLORINATION');
    $dilution = collect($response->json('data.corrective_actions'))->firstWhere('code', 'PARTIAL_WATER_DILUTION');

    expect($response->json('data.standard_profile'))->toBe('UNI_10637_CLASS_A')
        ->and($response->json('data.volume_cubic_meters'))->toBe(180.0)
        ->and($response->json('data.compliance.status'))->toBe('NON_COMPLIANT_CRITICAL')
        ->and($statuses['combined_chlorine_mg_l'])->toBe('WARNING')
        ->and($statuses['redox_potential_mv'])->toBe('NON_COMPLIANT_CRITICAL')
        ->and($statuses['cyanuric_acid_mg_l'])->toBe('WARNING')
        ->and($codes->all())->toContain('CLOSE_TO_BATHERS', 'BREAKPOINT_CHLORINATION', 'PARTIAL_WATER_DILUTION', 'ADJUST_PH_DOWN', 'CHECK_REDOX_PROBE')
        ->and($breakpoint['params']['target_free'])->toBe(6.0)
        ->and($dilution['params']['percent'])->toBe(17);
});

test('the Swiss SIA 385/9 profile is stricter than a private pool and does not admit cyanuric acid', function (): void {
    poolSetUp($this);
    $readings = poolReadings(['free_chlorine_mg_l' => 0.45, 'total_chlorine_mg_l' => 0.5, 'redox_potential_mv' => 780, 'cyanuric_acid_mg_l' => 20]);

    $private = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 85, 'standard_profile' => 'NONE_PRIVATE', 'readings' => $readings])->assertOk();
    $swiss = $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 85, 'standard_profile' => 'SIA_385_9', 'readings' => $readings])->assertOk();

    expect(collect($private->json('data.compliance.parameters'))->pluck('status', 'key')['free_chlorine_mg_l'])->toBe('WARNING')
        ->and(collect($swiss->json('data.compliance.parameters'))->pluck('status', 'key')['free_chlorine_mg_l'])->toBe('COMPLIANT')
        ->and(collect($swiss->json('data.compliance.parameters'))->pluck('status', 'key')['cyanuric_acid_mg_l'])->toBe('WARNING');
});

test('the dosing is exact on the volume: 1.40 kg of pH Minus lowers 50 m3 from pH 7.6 to 7.2', function (): void {
    poolSetUp($this);

    $dosing = collect($this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings(['ph' => 7.6])])->assertOk()->json('data.dosing'));
    $minus = $dosing->firstWhere('target', 'PH_DOWN');

    expect($minus['chemical_code'])->toBe('PH_MINUS_GRANULES')
        ->and($minus['display_amount'])->toBe(1.4)
        ->and($minus['display_unit'])->toBe('kg')
        ->and($minus['amount'])->toBe(1400.0)
        ->and($minus['unit'])->toBe('G')
        ->and($minus['instruction_key'])->toBe('POOL.DOSE.PH_DOWN')
        ->and($minus['params'])->toMatchArray(['from' => 7.6, 'to' => 7.2, 'volume' => 50.0]);
});

test('chlorine is dosed on the active content: 12% hypochlorite in milliliters, 70% calcium hypochlorite for the shock', function (): void {
    poolSetUp($this);

    $low = collect($this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 100, 'readings' => poolReadings(['free_chlorine_mg_l' => 0.6, 'total_chlorine_mg_l' => 0.6])])->assertOk()->json('data.dosing'));
    $shock = collect($this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 100, 'readings' => poolReadings(['free_chlorine_mg_l' => 0.8, 'total_chlorine_mg_l' => 1.4])])->assertOk()->json('data.dosing'));

    // delta 0.5 mg/L on 100 m3 = 50 g of chlorine = 416.7 ml of a 12% w/v solution
    expect($low->firstWhere('target', 'FREE_CHLORINE_UP')['unit'])->toBe('ML')
        ->and($low->firstWhere('target', 'FREE_CHLORINE_UP')['amount'])->toBe(416.7)
        // combined 0.6 mg/L: breakpoint 6.0 mg/L, 5.2 mg/L to add = 520 g of chlorine = 742.9 g of calcium hypochlorite 70%
        ->and($shock->firstWhere('target', 'SHOCK_CHLORINATION')['amount'])->toBe(742.9)
        ->and($shock->firstWhere('target', 'FREE_CHLORINE_UP'))->toBeNull();
});

test('a company dosing rule linked to a warehouse product replaces the global rule of its target', function (): void {
    poolSetUp($this);
    $product = poolProduct($this);

    $rule = $this->postJson(POOL_API.'/dosing-rules', [
        'code' => 'ACME_PH_MINUS', 'chemical_code' => 'PH_MINUS_GRANULES', 'product_id' => (string) $product->id, 'product_name' => 'Acme pH Minus', 'concentration_percent' => 100,
        'target' => 'PH_DOWN', 'calculation_mode' => 'PER_DELTA', 'amount_per_m3' => 10, 'per_delta' => 0.1, 'unit' => 'G', 'priority' => 5,
    ])->assertCreated()->assertJsonPath('data.is_global', false);

    $minus = collect($this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => poolReadings(['ph' => 7.6])])->assertOk()->json('data.dosing'))->firstWhere('target', 'PH_DOWN');

    expect($minus['product_name'])->toBe('Acme pH Minus')
        ->and($minus['product_id'])->toBe((string) $product->id)
        ->and($minus['display_amount'])->toBe(2.0)
        ->and($rule->json('data.priority'))->toBe(5);

    $global = ChemicalDosingRule::query()->whereNull('tenant_id')->where('code', 'PH_PLUS')->firstOrFail();
    $this->putJson(POOL_API.'/dosing-rules/'.$global->id, ['code' => 'PH_PLUS', 'chemical_code' => 'PH_PLUS', 'concentration_percent' => 100, 'target' => 'PH_UP', 'calculation_mode' => 'PER_DELTA', 'amount_per_m3' => 1, 'per_delta' => 0.1, 'unit' => 'G'])
        ->assertForbidden();
});

test('the other company keeps the global rules only', function (): void {
    poolSetUp($this);
    $this->postJson(POOL_API.'/dosing-rules', [
        'code' => 'ACME_PH_MINUS', 'chemical_code' => 'PH_MINUS_GRANULES', 'concentration_percent' => 100, 'target' => 'PH_DOWN', 'calculation_mode' => 'PER_DELTA',
        'amount_per_m3' => 10, 'per_delta' => 0.1, 'unit' => 'G', 'priority' => 5,
    ])->assertCreated();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $codes = collect($this->getJson(POOL_API.'/dosing-rules')->assertOk()->json('data'));

    expect($codes->pluck('code'))->not->toContain('ACME_PH_MINUS')
        ->and($codes->every(fn (array $rule): bool => $rule['is_global']))->toBeTrue();
});

test('a water log stores the readings, the index, the compliance and the evaluation', function (): void {
    poolSetUp($this);
    $installation = poolInstallation($this);

    $response = $this->postJson(POOL_API.'/chemistry/logs', ['installation_id' => (string) $installation->id, 'source' => 'MANUAL', 'logged_at' => '2027-03-01 08:30:00', 'readings' => poolReadings(['ph' => 7.4, 'tds_mg_l' => 1000]), 'notes' => 'Spring start'])
        ->assertCreated()
        ->assertJsonPath('data.lsi.state', 'BALANCED')
        ->assertJsonPath('data.compliance_status', 'COMPLIANT')
        ->assertJsonPath('data.readings.combined_chlorine_mg_l', 0.2)
        ->assertJsonPath('data.operator_name', 'Accountant');

    $log = WaterChemistryLog::query()->findOrFail($response->json('data.id'));

    expect((float) $log->lsi_value)->toBe(-0.13)
        ->and($log->evaluation['dosing'])->toBeArray()
        ->and($log->standard_profile->value)->toBe('NONE_PRIVATE');
    $this->getJson(POOL_API.'/chemistry/logs?installation_id='.$installation->id)->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.evaluation', null);
    $this->getJson(POOL_API.'/installations/'.$installation->id)->assertOk()->assertJsonPath('data.last_log.compliance_status', 'COMPLIANT');
});

test('a PoolLab payload, a Lovibond payload and controller telemetry are ingested as water logs', function (): void {
    poolSetUp($this);
    $installation = poolInstallation($this, ['has_dosing_control_unit' => true]);

    $this->postJson(POOL_API.'/chemistry/ingest', ['installation_id' => (string) $installation->id, 'device' => 'POOLLAB', 'payload' => [
        'timestamp' => '2027-03-01T07:00:00Z', 'measurements' => [['parameter' => 'pH', 'value' => 7.3], ['parameter' => 'Free Chlorine', 'value' => 1.2, 'unit' => 'mg/L'], ['parameter' => 'Total Chlorine', 'value' => 1.4], ['parameter' => 'Alkalinity', 'value' => 95]],
    ]])->assertCreated()->assertJsonPath('data.source', 'PHOTOMETER')->assertJsonPath('data.readings.ph', 7.3)->assertJsonPath('data.readings.total_alkalinity_tac_mg_l', 95.0);

    $this->postJson(POOL_API.'/chemistry/ingest', ['installation_id' => (string) $installation->id, 'device' => 'LOVIBOND', 'payload' => ['results' => [['test' => 'CYA', 'result' => 35], ['test' => 'pH', 'result' => 7.5]]]])
        ->assertCreated()->assertJsonPath('data.readings.cyanuric_acid_mg_l', 35.0);

    $this->postJson(POOL_API.'/chemistry/ingest', ['installation_id' => (string) $installation->id, 'device' => 'CONTROLLER', 'payload' => ['readings' => ['ph' => 7.2, 'redox_mv' => 730, 'temperature_c' => 27.5]]])
        ->assertCreated()->assertJsonPath('data.source', 'TELEMETRY')->assertJsonPath('data.readings.redox_potential_mv', 730.0)->assertJsonPath('data.readings.water_temperature_celsius', 27.5);

    $this->postJson(POOL_API.'/chemistry/ingest', ['installation_id' => (string) $installation->id, 'device' => 'POOLLAB', 'payload' => ['measurements' => [['parameter' => 'Unknown', 'value' => 1]]]])
        ->assertUnprocessable()->assertJsonPath('code', 'unrecognized_payload');
    $this->getJson(POOL_API.'/chemistry/logs?installation_id='.$installation->id)->assertOk()->assertJsonCount(3, 'data');
});

test('the readings are validated', function (): void {
    poolSetUp($this);

    $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => ['ph' => 15]])->assertUnprocessable()->assertJsonValidationErrors(['readings.ph']);
    $this->postJson(POOL_API.'/chemistry/evaluate', ['readings' => poolReadings()])->assertUnprocessable()->assertJsonValidationErrors(['volume_cubic_meters']);
    $this->postJson(POOL_API.'/chemistry/evaluate', ['volume_cubic_meters' => 50, 'readings' => ['free_chlorine_mg_l' => 1]])->assertUnprocessable()->assertJsonValidationErrors(['readings.ph']);
});
