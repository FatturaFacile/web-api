<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Laravel\Sanctum\Sanctum;
use Modules\AssetManagement\Models\AssetCategory;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\Quality\Models\QmsInstrument;

require_once __DIR__.'/../Logistics/fixtures.php';

const QMC_API = '/api/v1/qmc';

/**
 * Builders of the quality-maintenance tests (Mod 066): a company with an administrator, plant assets, measuring instruments and the records of the
 * module driven through the HTTP API, so that the routes, the validation, the policy and the services are exercised together.
 */
function qmcSetUp(object $test, string $role = 'admin'): void
{
    $test->tenant = Tenant::create(['name' => 'Officine '.Str::random(4), 'legal_name' => 'Officine SA', 'country' => 'IT', 'default_currency' => 'EUR']);
    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);
    $test->category = AssetCategory::factory()->create(['tenant_id' => $test->tenant->id]);
}

/**
 * Acts as a new member of the active company with the given role (the previous user stays logged in the database only).
 */
function qmcActAs(object $test, string $role, ?Tenant $tenant = null): User
{
    $tenant ??= $test->tenant;
    app(TenantContext::class)->setTenant($tenant);

    return logisticsUser($tenant, $role);
}

/**
 * A second company with an administrator and a plant asset; the context and the acting user stay on the first company.
 *
 * @return array{tenant: Tenant, user: User, asset: FixedAsset}
 */
function qmcOtherCompany(object $test): array
{
    $tenant = Tenant::create(['name' => 'Altra '.Str::random(4), 'legal_name' => 'Altra SA', 'country' => 'IT', 'default_currency' => 'EUR']);
    app(TenantContext::class)->setTenant($tenant);
    $user = User::create(['name' => 'other', 'email' => Str::uuid().'@example.com', 'password' => 'secret123']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => 'admin', 'permissions' => json_encode([])]);
    $category = AssetCategory::factory()->create(['tenant_id' => $tenant->id]);
    $asset = FixedAsset::factory()->active()->create(['tenant_id' => $tenant->id, 'category_id' => $category->id, 'name' => 'Altra macchina']);
    app(TenantContext::class)->setTenant($test->tenant);

    return ['tenant' => $tenant, 'user' => $user, 'asset' => $asset];
}

/**
 * Runs the callback inside another company (records are created there) and goes back to the first one.
 */
function qmcInCompany(Tenant $tenant, Closure $callback): mixed
{
    return app(TenantContext::class)->runWithTenant($tenant, $callback);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function qmcAsset(object $test, array $overrides = []): FixedAsset
{
    return FixedAsset::factory()->active()->create($overrides + ['tenant_id' => $test->tenant->id, 'category_id' => $test->category->id, 'name' => 'Pressa '.Str::random(4)]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function qmcInstrument(object $test, string $state = 'valid', array $overrides = []): QmsInstrument
{
    $due = match ($state) {
        'valid' => now()->addDays(200),
        'due_soon' => now()->addDays(10),
        'overdue' => now()->subDays(5),
        default => now()->addDays(200),
    };

    return QmsInstrument::factory()->create($overrides + [
        'tenant_id' => $test->tenant->id,
        'status' => in_array($state, ['quarantined', 'retired'], true) ? $state : 'active',
        'last_calibrated_on' => $due->copy()->subDays(365)->toDateString(),
        'next_due_on' => $due->toDateString(),
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function qmcPlanPayload(array $overrides = []): array
{
    return array_replace([
        'code' => 'PLAN-'.strtoupper(Str::random(5)),
        'name' => 'Incoming steel bar',
        'scope' => 'incoming',
        'sampling_method' => 'full',
        'items' => [
            ['characteristic_code' => 'DIAM', 'name' => 'Diameter', 'inspection_type' => 'quantitative', 'unit' => 'mm', 'nominal' => 20, 'lsl' => 19.9, 'usl' => 20.1, 'severity' => 'major'],
            ['characteristic_code' => 'SURF', 'name' => 'Surface', 'inspection_type' => 'qualitative', 'severity' => 'minor'],
            ['characteristic_code' => 'CRACK', 'name' => 'Cracks', 'inspection_type' => 'attribute', 'max_defects' => 0, 'severity' => 'critical'],
        ],
    ], $overrides);
}

/**
 * Creates an inspection plan through the API and activates it.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the plan resource
 */
function qmcPlan(object $test, array $overrides = [], bool $activate = true): array
{
    $plan = $test->postJson(QMC_API.'/inspection-plans', qmcPlanPayload($overrides))->assertCreated()->json('data');

    if ($activate) {
        $plan = $test->postJson(QMC_API.'/inspection-plans/'.$plan['id'].'/activate')->assertOk()->json('data');
    }

    return $plan;
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the inspection resource
 */
function qmcInspection(object $test, string $planId, array $overrides = []): array
{
    return $test->postJson(QMC_API.'/inspections', ['plan_id' => $planId] + $overrides)->assertCreated()->json('data');
}

/**
 * Records results and answers the test response (so a test can assert a refusal).
 *
 * @param  list<array<string, mixed>>  $results
 */
function qmcRecord(object $test, string $inspectionId, array $results, ?string $instrumentId = null): TestResponse
{
    return $test->putJson(QMC_API.'/inspections/'.$inspectionId.'/results', array_filter(['results' => $results, 'instrument_id' => $instrumentId]));
}

/**
 * The results that make every characteristic of qmcPlanPayload() pass.
 *
 * @return list<array<string, mixed>>
 */
function qmcGoodResults(): array
{
    return [
        ['characteristic_code' => 'DIAM', 'measured_value' => 20.0],
        ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'],
        ['characteristic_code' => 'CRACK', 'defect_count' => 0],
    ];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the NCR resource
 */
function qmcNcr(object $test, array $overrides = []): array
{
    return $test->postJson(QMC_API.'/ncrs', $overrides + [
        'title' => 'Burrs on the housing', 'severity' => 'minor', 'source' => 'manufacturing', 'lot_number' => 'LOT-1', 'quantity_affected' => 100, 'quantity_defective' => 7,
    ])->assertCreated()->json('data');
}

/**
 * Opens a standalone 8D report (origin other) led by the acting user.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the 8D resource
 */
function qmcEightD(object $test, array $overrides = []): array
{
    return $test->postJson(QMC_API.'/eight-d', $overrides + ['title' => 'Recurring burrs', 'origin' => 'other'])->assertCreated()->json('data');
}

/**
 * Brings an 8D report from its current discipline up to the given one filling the data each discipline needs; the corrective action of D5 is added and
 * the report stops there when $upTo is 5.
 */
function qmcFillEightD(object $test, string $id, int $upTo): void
{
    $steps = [
        1 => static fn () => $test->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/1', ['leader_id' => $test->actor->id, 'members' => [['user_id' => $test->actor->id, 'role' => 'quality']]]),
        2 => static fn () => $test->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/2', ['what' => 'Burrs', 'how_many' => '7 of 100']),
        3 => static fn () => $test->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/3', ['actions' => [['description' => 'Sort the lot', 'done' => true]]]),
        4 => static fn () => $test->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/4', ['why_chain' => ['Worn tool', 'No wear check'], 'escape_point' => 'Final inspection']),
    ];

    foreach (range(1, min($upTo - 1, 4)) as $discipline) {
        $steps[$discipline]()->assertOk();
        $test->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk();
    }
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the plant asset resource
 */
function qmcProfile(object $test, string $assetId, array $overrides = []): array
{
    return $test->putJson(QMC_API.'/assets/'.$assetId.'/profile', $overrides + ['criticality' => 'high', 'node_type' => 'machine'])->assertOk()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the maintenance plan resource
 */
function qmcMaintenancePlan(object $test, string $assetId, array $overrides = []): array
{
    return $test->postJson(QMC_API.'/plans', $overrides + [
        'asset_id' => $assetId, 'name' => 'Monthly lubrication', 'recurrence_unit' => 'monthly', 'recurrence_interval' => 1, 'next_due_date' => now()->addDays(10)->toDateString(),
        'checklist' => [['title' => 'Check oil level', 'required' => true], ['title' => 'Note remarks', 'required' => false]],
    ])->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the work order resource
 */
function qmcWorkOrder(object $test, string $assetId, string $kind = 'preventive', array $overrides = []): array
{
    return $test->postJson(QMC_API.'/work-orders', $overrides + ['asset_id' => $assetId, 'kind' => $kind, 'title' => ucfirst($kind).' job'])->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the condition rule resource
 */
function qmcRule(object $test, string $assetId, array $overrides = []): array
{
    return $test->postJson(QMC_API.'/condition-rules', $overrides + [
        'asset_id' => $assetId, 'name' => 'Spindle vibration', 'parameter_code' => 'vib_rms', 'unit' => 'mm/s', 'direction' => 'above',
        'warning_threshold' => 4.5, 'critical_threshold' => 7.1, 'auto_work_order' => true, 'cooldown_hours' => 24,
    ])->assertCreated()->json('data');
}

/**
 * Marks every required task of a work order done through the API.
 */
function qmcDoTasks(object $test, string $workOrderId): void
{
    $tasks = $test->getJson(QMC_API.'/work-orders/'.$workOrderId)->assertOk()->json('data.tasks');

    foreach ($tasks as $task) {
        if (! $task['is_done']) {
            $test->postJson(QMC_API.'/work-orders/'.$workOrderId.'/tasks/'.$task['id'].'/toggle')->assertOk();
        }
    }
}

/**
 * The first validation error of a 422 response for a field is found in errors.<field>; asserts it exists.
 */
function qmcAssertInvalid(TestResponse $response, string $field): void
{
    $response->assertStatus(422)->assertJsonValidationErrors([$field]);
}

/**
 * Makes the given user of the given company the acting one (context, token and tenant header).
 */
function qmcSwitch(object $test, Tenant $tenant, User $user): void
{
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', (string) $tenant->id);
}
