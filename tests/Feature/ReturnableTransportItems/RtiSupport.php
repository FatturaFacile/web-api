<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\RtiTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/../Logistics/fixtures.php';

const RTI_API = '/api/v1/rti';

/**
 * Builders of the returnable transport items tests (Mod 234): an Italian company with an administrator, the dictionaries, a warehouse and two customers; container
 * types, units and movements are driven through the API. The clock stands on Monday 15 June 2026, 09:00.
 */
function rtiSetUp(object $test, string $role = 'admin'): void
{
    $test->travelTo('2026-06-15 09:00:00');
    $test->seed(TranslationSeeder::class);
    (new RtiTranslationsSeeder)->run();

    $test->tenant = logisticsTenant('Rti Alfa');
    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);

    $test->customer = tfrCustomer((string) $test->tenant->id, 'Cliente Alfa');
    $test->secondCustomer = tfrCustomer((string) $test->tenant->id, 'Cliente Beta');
    $test->warehouse = tfrWarehouse((string) $test->tenant->id, 'MAIN');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function rtiType(object $test, array $overrides = []): array
{
    return $test->postJson(RTI_API.'/container-types', array_merge([
        'code' => 'T'.random_int(1000, 9999),
        'name' => 'Container',
        'category' => 'other',
        'tracking_mode' => 'pool_quantitative',
        'default_free_days' => 10,
        'default_daily_demurrage_rate' => 1,
        'replacement_value' => 20,
        'currency' => 'EUR',
    ], $overrides))->assertCreated()->json('data');
}

/**
 * An IBC tank: serialized, cleaned after every return, with a periodic ADR inspection every 30 months, 30 free days at 2.00 per day, replacement value 900.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function rtiIbcType(object $test, array $overrides = []): array
{
    return rtiType($test, array_merge([
        'code' => 'IBC1000',
        'name' => 'IBC 1000 l',
        'category' => 'ibc_tank',
        'tracking_mode' => 'serialized',
        'capacity_liters' => 1000,
        'default_free_days' => 30,
        'default_daily_demurrage_rate' => 2,
        'replacement_value' => 900,
        'requires_sanitation_on_return' => true,
        'max_uses_before_sanitation' => 1,
        'requires_periodic_inspection' => true,
        'inspection_interval_months' => 30,
    ], $overrides));
}

/**
 * A pool type (KLT box): quantities, 10 free days at 0.50 per day, replacement value 12.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function rtiKltType(object $test, array $overrides = []): array
{
    return rtiType($test, array_merge([
        'code' => 'KLT4328',
        'name' => 'KLT 4328',
        'category' => 'klt_box',
        'tracking_mode' => 'pool_quantitative',
        'default_free_days' => 10,
        'default_daily_demurrage_rate' => 0.5,
        'replacement_value' => 12,
    ], $overrides));
}

/**
 * A serialized unit in the house with a valid inspection (next one in a year).
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function rtiUnit(object $test, string $typeId, string $serial, array $overrides = []): array
{
    return $test->postJson(RTI_API.'/units', array_merge([
        'rti_container_type_id' => $typeId,
        'serial_number' => $serial,
        'warehouse_id' => (string) $test->warehouse->id,
        'last_inspection_at' => '2026-01-10',
        'next_inspection_due_at' => '2027-06-30',
    ], $overrides))->assertCreated()->json('data');
}

/**
 * @param  list<array<string, mixed>>  $items
 * @param  array<string, mixed>  $overrides
 */
function rtiDispatch(object $test, array $items, array $overrides = [], ?string $date = null): TestResponse
{
    return $test->postJson(RTI_API.'/movements/dispatch', array_merge([
        'counterparty_type' => 'customer',
        'counterparty_id' => (string) $test->customer->id,
        'movement_date' => $date,
        'items' => $items,
    ], $overrides));
}

/**
 * @param  list<array<string, mixed>>  $items
 * @param  array<string, mixed>  $overrides
 */
function rtiReturn(object $test, array $items, array $overrides = [], ?string $date = null): TestResponse
{
    return $test->postJson(RTI_API.'/movements/return', array_merge([
        'counterparty_type' => 'customer',
        'counterparty_id' => (string) $test->customer->id,
        'warehouse_id' => (string) $test->warehouse->id,
        'movement_date' => $date,
        'items' => $items,
    ], $overrides));
}

function rtiUnitStatus(object $test, string $unitId): string
{
    return (string) $test->getJson(RTI_API.'/units/'.$unitId)->assertOk()->json('data.status');
}
