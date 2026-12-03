<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\IndustrialCostDriverSeeder;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;
use Modules\IndustrialCostAccounting\Models\IndustrialCostCenter;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const ICA_API = '/api/v1/industrial-accounting';

/**
 * Builders of the industrial cost accounting tests (Mod 148): an Italian company with a controller signed in, the default drivers, cost centers and
 * driver matrix cells driven through the API.
 */
function icaSetUp(object $test, string $role = 'accountant'): void
{
    $test->tenant = Tenant::create([
        'name' => 'Officine '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Officine Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altre Officine', 'legal_name' => 'Altre Officine Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new IndustrialCostDriverSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function icaCenterPayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'P1', 'name' => 'Pressa 1', 'category' => 'ProductionDirect', 'allocation_order' => 10, 'capacity_normal_hours' => 1000,
        'capacity_practical_hours' => 1200, 'fixed_cost_pool' => 2000, 'variable_cost_pool' => 0, 'standard_hourly_rate' => 5,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function icaCenter(object $test, array $overrides = []): string
{
    return (string) $test->postJson(ICA_API.'/cost-centers', icaCenterPayload($overrides))->assertCreated()->json('data.id');
}

/**
 * The four-center BAB of the tests: maintenance (M, 1000) and energy (E, 500) serve each other and the two presses P1 (2000) and P2 (3000).
 *
 * @return array<string, string> the id of each center by code
 */
function icaBab(object $test, int $year = 2027, int $month = 1): array
{
    $ids = [
        'M' => icaCenter($test, ['code' => 'M', 'name' => 'Maintenance', 'category' => 'AuxiliaryService', 'allocation_order' => 1, 'fixed_cost_pool' => 1000, 'capacity_normal_hours' => 0, 'standard_hourly_rate' => 0]),
        'E' => icaCenter($test, ['code' => 'E', 'name' => 'Energy', 'category' => 'AuxiliaryService', 'allocation_order' => 2, 'fixed_cost_pool' => 500, 'capacity_normal_hours' => 0, 'standard_hourly_rate' => 0]),
        'P1' => icaCenter($test, ['code' => 'P1', 'name' => 'Press 1', 'allocation_order' => 10, 'fixed_cost_pool' => 2000, 'capacity_normal_hours' => 1000, 'standard_hourly_rate' => 5]),
        'P2' => icaCenter($test, ['code' => 'P2', 'name' => 'Press 2', 'allocation_order' => 11, 'fixed_cost_pool' => 3000, 'capacity_normal_hours' => 1000, 'standard_hourly_rate' => 7]),
    ];

    $cells = [['M', 'E', 1], ['M', 'P1', 2], ['M', 'P2', 1], ['E', 'M', 1], ['E', 'P1', 1], ['E', 'P2', 2]];

    $test->putJson(ICA_API.'/driver-matrix', [
        'period_year' => $year,
        'period_month' => $month,
        'cells' => array_map(static fn (array $c): array => ['source_cost_center_id' => $ids[$c[0]], 'target_cost_center_id' => $ids[$c[1]], 'driver_quantity' => $c[2]], $cells),
    ])->assertOk();

    return $ids;
}

/**
 * @param  array<string, string>  $ids
 * @return array<string, mixed>
 */
function icaRunPayload(array $ids, string $standard = 'IT_OIC13', string $method = 'STEP_DOWN', int $year = 2027, int $month = 1): array
{
    return [
        'period_year' => $year,
        'period_month' => $month,
        'accounting_standard' => $standard,
        'allocation_method' => $method,
        'collect_from_erp' => false,
        'hours' => [
            ['cost_center_id' => $ids['P1'], 'actual_hours' => 800, 'standard_hours_allowed' => 780],
            ['cost_center_id' => $ids['P2'], 'actual_hours' => 900, 'standard_hours_allowed' => 900],
        ],
    ];
}

/**
 * The result row of a cost center in the response of a run.
 *
 * @param  array<int, array<string, mixed>>  $results
 * @return array<string, mixed>
 */
function icaResult(array $results, string $code): array
{
    foreach ($results as $result) {
        if (($result['cost_center']['code'] ?? null) === $code) {
            return $result;
        }
    }

    throw new RuntimeException("No result for the cost center {$code}.");
}

function icaForeignCenter(object $test): IndustrialCostCenter
{
    return treasuryInTenant($test->otherTenant, fn (): IndustrialCostCenter => IndustrialCostCenter::withoutGlobalScopes()->create([
        'tenant_id' => $test->otherTenant->id, 'code' => 'X1', 'name' => 'Foreign', 'category' => 'ProductionDirect',
    ]));
}

function icaForeignRun(object $test): CostAllocationCascadeRun
{
    return treasuryInTenant($test->otherTenant, fn (): CostAllocationCascadeRun => CostAllocationCascadeRun::withoutGlobalScopes()->create([
        'tenant_id' => $test->otherTenant->id, 'period_year' => 2027, 'period_month' => 1, 'accounting_standard' => 'IT_OIC13', 'allocation_method' => 'STEP_DOWN', 'status' => 'SIMULATED',
    ]));
}
