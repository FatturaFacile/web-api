<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Modules\SolarOm\Models\PlantTwin;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const SO_API = '/api/v1/solar-om';

/**
 * An Italian O&M company with an accountant signed in. The clock stands on Saturday 28 November 2026.
 */
function soSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2026-11-28 09:00:00');
    $test->tenant = Tenant::create(['name' => 'O&M Solare', 'legal_name' => 'O&M Solare Srl', 'country' => 'IT', 'default_currency' => 'EUR', 'vat_number' => '00811720580', 'fiscal_code' => '00811720580']);
    $test->otherTenant = Tenant::create(['name' => 'Altro O&M', 'legal_name' => 'Altro O&M Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function soPlantPayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'IT-PV-001',
        'name' => 'Parco Alfa',
        'country' => 'IT',
        'plant_type' => 'utility_scale',
        'nominal_power_kwp' => 1000,
        'nominal_power_kw' => 850,
        'latitude' => 41.2,
        'longitude' => 14.5,
        'tracker_type' => 'fixed',
        'commissioning_date' => '2022-03-15',
        'design_pr_percent' => 82,
        'guaranteed_availability_percent' => 98.5,
        'energy_tariff' => 0.1,
        'currency' => 'EUR',
        'washing_cost_per_kwp' => 10,
        'om_monthly_fee' => 550,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function soPlant(object $test, array $overrides = []): PlantTwin
{
    $id = (string) $test->postJson(SO_API.'/plants', soPlantPayload($overrides))->assertCreated()->json('data.id');

    return treasuryInTenant($test->tenant, fn (): PlantTwin => PlantTwin::query()->findOrFail($id));
}

/**
 * A subfield with one inverter, one MPPT and the given strings (the first one carries `$modules` modules on table T1).
 *
 * @param  list<string>  $strings
 * @return array{node: string, inverter: string, mppt: string, strings: array<string, string>}
 */
function soTwin(object $test, PlantTwin $plant, array $strings = ['S1'], int $modules = 0): array
{
    $node = (string) $test->postJson(SO_API.'/plants/'.$plant->id.'/nodes', ['node_type' => 'subfield', 'code' => 'SF1', 'name' => 'Subfield 1'])->assertCreated()->json('data.id');
    $inverter = (string) $test->postJson(SO_API.'/plants/'.$plant->id.'/elements', ['element_kind' => 'inverter', 'node_id' => $node, 'code' => 'INV-1', 'rated_power_kw' => 250])->assertCreated()->json('data.id');
    $mppt = (string) $test->postJson(SO_API.'/plants/'.$plant->id.'/elements', ['element_kind' => 'mppt', 'node_id' => $node, 'parent_id' => $inverter, 'code' => 'INV-1-M1'])->assertCreated()->json('data.id');
    $ids = [];

    foreach ($strings as $index => $code) {
        $ids[$code] = (string) $test->postJson(SO_API.'/plants/'.$plant->id.'/elements', [
            'element_kind' => 'string', 'node_id' => $node, 'parent_id' => $mppt, 'code' => $code, 'modules_count' => 4, 'string_kwp' => 2.2, 'expected_impp_a' => 9.0,
        ])->assertCreated()->json('data.id');

        if ($index === 0 && $modules > 0) {
            soModules($test, $ids[$code], $modules);
        }
    }

    return ['node' => $node, 'inverter' => $inverter, 'mppt' => $mppt, 'strings' => $ids];
}

function soModules(object $test, string $stringId, int $count): void
{
    $rows = [];

    for ($position = 1; $position <= $count; $position++) {
        $rows[] = [
            'table_code' => 'T1', 'row_index' => 0, 'col_index' => $position - 1, 'module_position_number' => $position, 'serial_number' => 'SN-'.$position,
            'manufacturer' => 'Jinko', 'model' => 'Tiger Neo', 'flash_test_pmax_wp' => 545.5, 'flash_test_voc' => 49.5, 'flash_test_isc' => 13.9,
            'flash_test_vmpp' => 41.2, 'flash_test_impp' => 13.2, 'temperature_coeff_pmax' => -0.29, 'installation_date' => '2023-05-01', 'warranty_years' => 25,
        ];
    }

    $test->postJson(SO_API.'/strings/'.$stringId.'/modules', ['modules' => $rows])->assertCreated();
}

/**
 * Daily SCADA aggregates ending today: irradiation 5 kWh/m2, module temperature 45 degrees (temperature factor 0.93 with the default
 * coefficient) and the energy that gives each day the temperature corrected performance ratio in `$ratios`.
 *
 * @param  list<float|int>  $ratios  oldest day first
 * @param  array<int, array<string, mixed>>  $overrides  extra fields by day index (0 based, oldest first)
 * @return list<array<string, mixed>>
 */
function soDays(array $ratios, array $overrides = [], int $endDaysAgo = 0): array
{
    $days = [];
    $count = count($ratios);

    foreach ($ratios as $index => $ratio) {
        $days[] = array_merge([
            'metric_date' => now()->subDays($endDaysAgo + ($count - 1 - $index))->toDateString(),
            'h_poa_kwh_m2' => 5,
            'module_temp_c' => 45,
            'actual_ac_energy_kwh' => round($ratio * 46.5, 3),
            'total_sunlight_hours' => 8,
        ], $overrides[$index] ?? []);
    }

    return $days;
}

function soCustomer(object $test): Contact
{
    return Contact::factory()->create(['tenant_id' => $test->tenant->id, 'company_name' => 'Energia Cliente Spa', 'country' => 'IT']);
}
