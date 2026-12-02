<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/IndustrialCostSupport.php';

uses(RefreshDatabase::class);

/**
 * The two pools of the tests: set-ups at 100 per set-up (500 over 5) and quality checks at 20 per check (100 over 5).
 *
 * @return array<string, string> the pool id by code
 */
function icaPools(object $test): array
{
    $pools = [];

    foreach ([['SETUP', 'Set-ups', 'MachineSetup', 500, 5], ['QC', 'Quality checks', 'QualityInspection', 100, 5]] as [$code, $name, $type, $cost, $volume]) {
        $pools[$code] = (string) $test->postJson(ICA_API.'/abc/pools', [
            'code' => $code, 'name' => $name, 'activity_type' => $type, 'total_activity_cost' => $cost, 'total_driver_volume' => $volume,
        ])->assertCreated()->json('data.id');
    }

    return $pools;
}

/**
 * A high-volume simple batch and a low-volume complex one.
 *
 * @return list<array<string, mixed>>
 */
function icaBatches(): array
{
    return [
        [
            'lot_number' => 'LOT-A', 'product_family' => 'F1', 'quantity' => 90, 'selling_price' => 50, 'direct_material' => 1500, 'direct_labor' => 500, 'direct_machine' => 300,
            'consumption' => [['pool_code' => 'SETUP', 'driver_volume' => 1], ['pool_code' => 'QC', 'driver_volume' => 2]],
        ],
        [
            'lot_number' => 'LOT-B', 'product_family' => 'F2', 'quantity' => 10, 'selling_price' => 30, 'direct_material' => 100, 'direct_labor' => 50, 'direct_machine' => 20,
            'consumption' => [['pool_code' => 'SETUP', 'driver_volume' => 4], ['pool_code' => 'QC', 'driver_volume' => 3]],
        ],
    ];
}

test('the pool rate is the activity cost over the driver volume and follows an update', function (): void {
    icaSetUp($this);
    $pools = icaPools($this);

    $this->getJson(ICA_API.'/abc/pools')->assertOk()->assertJsonCount(2, 'data');
    $this->putJson(ICA_API.'/abc/pools/'.$pools['SETUP'], ['total_activity_cost' => 1000])
        ->assertOk()
        ->assertJsonPath('data.calculated_rate_per_driver_unit', 200.0);
    $this->deleteJson(ICA_API.'/abc/pools/'.$pools['QC'])->assertOk();
    $this->getJson(ICA_API.'/abc/pools')->assertJsonCount(1, 'data');
});

test('the pool code is unique and the activity type is validated', function (): void {
    icaSetUp($this);
    icaPools($this);

    $this->postJson(ICA_API.'/abc/pools', ['code' => 'SETUP', 'name' => 'Dup', 'activity_type' => 'MachineSetup'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson(ICA_API.'/abc/pools', ['code' => 'NEW', 'name' => 'New', 'activity_type' => 'Nope'])->assertUnprocessable()->assertJsonValidationErrors(['activity_type']);
});

test('the batches are costed on the actual driver consumption and the low-volume one erodes the margin', function (): void {
    icaSetUp($this);
    icaPools($this);

    $results = $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'IT_OIC13', 'items' => icaBatches()])
        ->assertOk()
        ->json('data');

    // Traditional overhead: 600 of pool cost over 100 units = 6 per unit. ABC overhead: LOT-A 1 × 100 + 2 × 20 = 140, LOT-B 4 × 100 + 3 × 20 = 460.
    expect($results[0]['calculation']['contribution_margin_1'])->toBe(2500.0)
        ->and($results[0]['calculation']['contribution_margin_2'])->toBe(2200.0)
        ->and($results[0]['calculation']['contribution_margin_3'])->toBe(2060.0)
        ->and($results[0]['calculation']['is_low_volume_margin_erosion'])->toBeFalse()
        ->and($results[0]['calculation']['total_industrial_cost'])->toBe(2440.0)
        ->and($results[0]['calculation']['traditional_unit_cost'])->toBe(31.555556)
        ->and($results[0]['detail']['traditional_overhead'])->toBe(540.0)
        ->and($results[1]['calculation']['contribution_margin_3'])->toBe(-330.0)
        ->and($results[1]['calculation']['is_low_volume_margin_erosion'])->toBeTrue()
        ->and($results[1]['calculation']['unit_industrial_cost'])->toBe(63.0)
        ->and($results[1]['detail']['traditional_overhead'])->toBe(60.0);
});

test('the Swiss strategy keeps the administration and sales overhead out of the Herstellkosten but in the Selbstkosten', function (): void {
    icaSetUp($this);
    icaPools($this);

    $calculation = $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'CH_BAB_FER', 'items' => [icaBatches()[0]]])
        ->assertOk()
        ->json('data.0.calculation');

    // Direct 2'300 + ABC overhead 140 = 2'440 Herstellkosten; 8 % of it (config default) on top gives the Selbstkosten.
    expect($calculation['total_industrial_cost'])->toBe(2440.0)
        ->and($calculation['commercial_admin_overhead_cost'])->toBe(195.2)
        ->and($calculation['full_commercial_cost'])->toBe(2635.2)
        ->and($calculation['valuation_strategy'])->toBe('CH_BAB_FER');
});

test('a simulation is not stored, a calculation is', function (): void {
    icaSetUp($this);
    icaPools($this);

    $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'IT_OIC13', 'items' => icaBatches(), 'persist' => false])->assertOk();
    expect(DB::table('abc_product_cost_calculations')->count())->toBe(0);

    $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'IT_OIC13', 'items' => icaBatches()])->assertOk();
    expect(DB::table('abc_product_cost_calculations')->count())->toBe(2);

    $this->getJson(ICA_API.'/abc/calculations?eroding=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.lot_number', 'LOT-B');
});

test('the contribution margin statement groups the stored batches by family', function (): void {
    icaSetUp($this);
    icaPools($this);
    $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'IT_OIC13', 'items' => icaBatches()])->assertOk();

    $rows = collect($this->getJson(ICA_API.'/abc/contribution-margin?group_by=family')->assertOk()->assertJsonPath('meta.group_by', 'family')->json('data'))->keyBy('group');

    expect($rows['F1']['revenue'])->toBe(4500.0)
        ->and($rows['F1']['cm1'])->toBe(2500.0)
        ->and($rows['F1']['cm2'])->toBe(2200.0)
        ->and($rows['F1']['cm3'])->toBe(2060.0)
        ->and($rows['F1']['eroding_batches'])->toBe(0)
        ->and($rows['F2']['cm3'])->toBe(-330.0)
        ->and($rows['F2']['eroding_batches'])->toBe(1);

    $byProduct = $this->getJson(ICA_API.'/abc/contribution-margin?group_by=product')->assertOk()->json('data');
    expect($byProduct)->toHaveCount(1)->and($byProduct[0]['batches'])->toBe(2);
});

test('the costing request is validated', function (): void {
    icaSetUp($this);

    $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'IT_OIC13', 'items' => []])->assertUnprocessable()->assertJsonValidationErrors(['items']);
    $this->postJson(ICA_API.'/abc/calculations/compute', ['accounting_standard' => 'IT_OIC13', 'items' => [['quantity' => 0]]])->assertUnprocessable()->assertJsonValidationErrors(['items.0.quantity']);
});

test('a read-only accountant reads the pools but cannot create one', function (): void {
    icaSetUp($this, 'accountant_readonly');

    $this->getJson(ICA_API.'/abc/pools')->assertOk();
    $this->postJson(ICA_API.'/abc/pools', ['code' => 'X', 'name' => 'X', 'activity_type' => 'Custom'])->assertForbidden();
});
