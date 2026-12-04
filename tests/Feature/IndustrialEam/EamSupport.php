<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Models\Warehouse as AppWarehouse;
use App\Services\Inventory\StockService;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Database\Seeders\EamReferenceSeeder;
use Database\Seeders\EamTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\Logistics\Services\WarehouseStockService;

require_once __DIR__.'/../Logistics/fixtures.php';

const EAM_API = '/api/v1/eam';

/**
 * Builders of the industrial EAM tests (Mod 149, issue 395): a company with an administrator, the global dictionaries and reference data (ISO 14224 codes,
 * LOTO and inspection templates), a warehouse with 20 pieces of a spare part, and assets, plans, breakdowns and work orders driven through the API.
 *
 * Sets $test->tenant, $test->actor, $test->warehouse and $test->product.
 */
function eamSetUp(object $test, string $role = 'admin', string $country = 'IT'): void
{
    $test->seed(TranslationSeeder::class);
    (new EamTranslationsSeeder)->run();
    (new EamReferenceSeeder)->run();

    $test->tenant = logisticsTenant('Manutenzione Beta');

    if ($country !== 'IT') {
        $test->tenant->forceFill(['country' => $country])->save();
    }

    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);

    $test->warehouse = tfrWarehouse((string) $test->tenant->id, 'MAIN');
    $test->product = tfrProduct((string) $test->tenant->id, 'EAM-BEARING', 12.5, 30);
    app(WarehouseStockService::class)->receiveOpeningStock((string) $test->warehouse->id, (string) $test->product->id, 20);
}

/**
 * A second company (acts as its administrator from then on): Swiss when the country is CH, Italian otherwise.
 *
 * @return array{tenant: Tenant, user: User}
 */
function eamOtherCompany(string $name = 'Altra Spa', string $country = 'IT'): array
{
    $tenant = logisticsTenant($name);

    if ($country !== 'IT') {
        $tenant->forceFill(['country' => $country])->save();
    }

    app(TenantContext::class)->setTenant($tenant);

    return ['tenant' => $tenant, 'user' => logisticsUser($tenant)];
}

/**
 * Freezes both Carbon flavours (the module reads now() and CarbonImmutable::now()).
 */
function eamFreeze(CarbonInterface|string $at): CarbonImmutable
{
    $moment = CarbonImmutable::parse($at);

    Carbon::setTestNow($moment);
    CarbonImmutable::setTestNow($moment);

    return $moment;
}

function eamThaw(): void
{
    Carbon::setTestNow();
    CarbonImmutable::setTestNow();
}

/**
 * @param  array<string, mixed>  $overrides
 */
function eamAsset(object $test, string $code, string $level = 'machine', ?string $parentId = null, array $overrides = []): string
{
    $response = $test->postJson(EAM_API.'/assets', array_merge([
        'asset_code' => $code,
        'name' => 'Asset '.$code,
        'hierarchy_level' => $level,
        'parent_asset_id' => $parentId,
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * A plant > department > line > machine > sub-assembly chain; returns the ids by level.
 *
 * @return array{plant: string, department: string, line: string, machine: string, subassembly: string}
 */
function eamChain(object $test, string $prefix = 'T'): array
{
    $plant = eamAsset($test, $prefix.'-PLANT', 'plant');
    $department = eamAsset($test, $prefix.'-DEP', 'department', $plant);
    $line = eamAsset($test, $prefix.'-LINE', 'line', $department);
    $machine = eamAsset($test, $prefix.'-MACH', 'machine', $line);
    $subassembly = eamAsset($test, $prefix.'-SUB', 'subassembly', $machine);

    return ['plant' => $plant, 'department' => $department, 'line' => $line, 'machine' => $machine, 'subassembly' => $subassembly];
}

/**
 * A preventive plan (calendar trigger every 30 days unless overridden).
 *
 * @param  array<string, mixed>  $overrides
 */
function eamPlan(object $test, string $assetId, array $overrides = []): string
{
    $response = $test->postJson(EAM_API.'/preventive-plans', array_merge([
        'asset_id' => $assetId,
        'plan_code' => 'PM-'.Str::upper(Str::random(6)),
        'title' => 'Lubrication round',
        'trigger_type' => 'CalendarDays',
        'calendar_interval_days' => 30,
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * Reports a breakdown on the asset and returns the id of the corrective work order.
 *
 * @param  array<string, mixed>  $overrides
 */
function eamBreakdown(object $test, string $assetId, array $overrides = []): string
{
    $response = $test->postJson(EAM_API.'/work-orders/breakdown', array_merge([
        'asset_id' => $assetId,
        'failure_description' => 'Spindle stopped under load',
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * A work order opened by hand (a preventive one without LOTO unless overridden).
 *
 * @param  array<string, mixed>  $overrides
 */
function eamManualOrder(object $test, string $assetId, array $overrides = []): string
{
    $response = $test->postJson(EAM_API.'/work-orders', array_merge([
        'asset_id' => $assetId,
        'maintenance_type' => 'Preventive',
        'failure_description' => 'Scheduled lubrication',
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * Signs the LOTO permit with every step of the procedure of the work order.
 *
 * @param  array<string, mixed>  $overrides
 */
function eamSignLoto(object $test, string $workOrderId, array $overrides = []): TestResponse
{
    $steps = array_map(
        static fn (array $step): int => (int) $step['step'],
        (array) $test->getJson(EAM_API."/work-orders/{$workOrderId}")->assertOk()->json('data.loto_steps'),
    );

    return $test->postJson(EAM_API."/work-orders/{$workOrderId}/sign-loto", array_merge([
        'completed_steps' => $steps,
        'padlock_reference' => 'PL-0042',
        'signature' => 'M. Rossi',
    ], $overrides))->assertOk();
}

/**
 * Completes the work order (the response is returned unasserted: failing completions are tested too).
 *
 * @param  array<string, mixed>  $overrides
 */
function eamComplete(object $test, string $workOrderId, array $overrides = []): TestResponse
{
    return $test->postJson(EAM_API."/work-orders/{$workOrderId}/complete", array_merge([
        'failure_code_iso14224' => 'FM-BRD',
        'internal_labor_hours' => 2,
        'operator_signature' => 'Operator Verdi',
        'technician_signature' => 'Technician Bianchi',
    ], $overrides));
}

/**
 * Reports a breakdown, signs the LOTO permit, starts the work, books the parts, then completes it `$downtimeMinutes` after the stop. The clock is frozen at
 * the stop and left at the restart so that consecutive calls never overlap.
 *
 * @param  array<string, mixed>  $completion  overrides of the completion payload
 * @param  list<array{warehouse_item_id: string, warehouse_id?: string, consumed_qty: int|float, unit_cost?: int|float}>  $parts
 * @return string id of the closed work order
 */
function eamClosedBreakdown(object $test, string $assetId, int $downtimeMinutes, array $completion = [], array $parts = []): string
{
    $stoppedAt = eamFreeze(CarbonImmutable::now());

    $id = eamBreakdown($test, $assetId);
    eamSignLoto($test, $id);
    $test->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    if ($parts !== []) {
        $test->postJson(EAM_API."/work-orders/{$id}/consume-parts", ['parts' => $parts])->assertOk();
    }

    eamFreeze($stoppedAt->addMinutes($downtimeMinutes));
    eamComplete($test, $id, $completion)->assertOk();

    return $id;
}

/**
 * Configures a critical spare part (the test product, minimum 8) for the asset.
 *
 * @param  array<string, mixed>  $overrides
 */
function eamSpare(object $test, string $assetId, array $overrides = []): string
{
    $response = $test->postJson(EAM_API.'/mro-spares', array_merge([
        'asset_id' => $assetId,
        'warehouse_item_id' => (string) $test->product->id,
        'min_stock_threshold' => 8,
        'reorder_qty' => 25,
        'lead_time_days' => 10,
        'is_critical_spare' => true,
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * A kit line of a plan: `$quantity` pieces of the test product.
 *
 * @return list<array{warehouse_item_id: string, quantity: int|float}>
 */
function eamKit(object $test, int|float $quantity = 4): array
{
    return [['warehouse_item_id' => (string) $test->product->id, 'quantity' => $quantity]];
}

function eamOnHand(object $test): float
{
    return app(WarehouseStockService::class)->onHand((string) $test->warehouse->id, (string) $test->product->id);
}

function eamLowerStockTo(object $test, float $onHand): void
{
    $take = eamOnHand($test) - $onHand;

    if ($take > 0) {
        app(StockService::class)->record((string) $test->product->id, 'out', $take, null, AppWarehouse::query()->findOrFail((string) $test->warehouse->id));
    }
}

/**
 * A text of the EAM dictionary (translation store, language of the current user) with its {placeholders} replaced.
 *
 * @param  array<string, scalar>  $replace
 */
function eamText(object $test, string $key, array $replace = []): string
{
    $text = (string) ($test->getJson(EAM_API.'/dictionary')->assertOk()->json('data.texts')[$key] ?? $key);

    foreach ($replace as $name => $value) {
        $text = str_replace('{'.$name.'}', (string) $value, $text);
    }

    return $text;
}

/**
 * Asserts an RFC 7807 problem raised by a business rule of the module: status, code, title and a detail that comes from the translation store.
 */
function eamAssertProblem(TestResponse $response, int $status, string $code): TestResponse
{
    $response->assertStatus($status)
        ->assertJsonPath('code', $code)
        ->assertJsonPath('title', $code)
        ->assertJsonPath('status', $status);

    expect((string) $response->headers->get('Content-Type'))->toContain('application/problem+json');
    expect((string) $response->json('detail'))->not->toBe('')->not->toBe('EAM.ERR.'.$code);

    return $response;
}
