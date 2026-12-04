<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\DockSchedulingTranslationsSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Testing\TestResponse;
use Modules\Inventory\Models\Warehouse;

require_once __DIR__.'/../Invoicing/InvoicingBillingSupport.php';

const DOCK_API = '/api/v1/dock-scheduling';
const DOCK_PUBLIC = '/api/v1/public';

/**
 * Two Italian companies with an accountant signed in on the first one, the translations seeded and a warehouse with two docks (D1 hydraulic ramp, C1 cold
 * storage with a forklift). The clock stands on Monday 15 June 2026, 07:00; the docks open Monday to Friday 07:00-18:00 with a lunch break 12:00-13:00.
 */
function dockSetUp(object $test): void
{
    $test->travelTo('2026-06-15 07:00:00');
    billingSetUp($test);
    (new DockSchedulingTranslationsSeeder)->run();
    // The administrator configures the docks; the accountant of billingSetUp only operates them (see DockSchedulingPolicy).
    $test->admin = billingActor($test, 'admin');
    $test->warehouse = dockWarehouse($test->tenant, 'Magazzino Milano');
    $test->otherWarehouse = dockWarehouse($test->otherTenant, 'Magazzino Beta');
    $test->dockA = dockCreate($test, ['code' => 'D1', 'name' => 'Ribalta 1']);
    $test->dockCold = dockCreate($test, ['code' => 'C1', 'name' => 'Cella frigo', 'dock_type' => 'cold_storage', 'required_equipment' => ['forklift', 'cold_seal']]);
}

function dockWarehouse(Tenant $tenant, string $name): Warehouse
{
    return billingInTenant($tenant, static fn (): Warehouse => Warehouse::query()->create(['tenant_id' => $tenant->id, 'code' => strtoupper(substr($name, -3)), 'name' => $name, 'address' => 'Via Logistica 1, 20100 Milano']));
}

/**
 * Creates a dock through the API and returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function dockCreate(object $test, array $overrides = []): string
{
    return (string) $test->postJson(DOCK_API.'/docks', array_merge([
        'warehouse_id' => $test->warehouse->id,
        'code' => 'D'.random_int(10, 99),
        'name' => 'Ribalta',
        'dock_type' => 'hydraulic_ramp',
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function dockAppointment(object $test, array $overrides = []): TestResponse
{
    return $test->postJson(DOCK_API.'/appointments', array_merge([
        'warehouse_id' => $test->warehouse->id,
        'reference_type' => 'manual',
        'pallet_count' => 10,
        'parcel_count' => 4,
        'carrier_company_name' => 'Trasporti Rossi',
        'tractor_plate' => 'AB 123 CD',
        'driver_name' => 'Luca Rossi',
        'driver_phone' => '+393331234567',
        'driver_language' => 'it',
    ], $overrides));
}

/**
 * A confirmed appointment on dock D1 on Tuesday 16 June 2026 at the given time (10 pallets and 4 parcels: 45 minutes); returns the appointment data.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function dockConfirmed(object $test, string $time = '09:00', array $overrides = []): array
{
    return dockAppointment($test, array_merge(['loading_dock_id' => $test->dockA, 'scheduled_start_at' => '2026-06-16T'.$time.':00+00:00'], $overrides))->assertCreated()->json('data');
}

/**
 * Kiosk check-in payload with the whole PPE ticked and a signature.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function dockCheckInPayload(array $overrides = []): array
{
    return array_merge([
        'locale' => 'de',
        'safety_rules_version' => config('dock_scheduling.safety_rules_version'),
        'signature_data' => 'data:image/png;base64,'.base64_encode('signature-of-the-driver'),
        'ppe' => ['hi_vis_vest' => true, 'safety_shoes' => true, 'helmet' => true],
        'kiosk_id' => 'gate-1',
    ], $overrides);
}

/**
 * Checks a confirmed appointment in at the kiosk (QR code), returns the response.
 *
 * @param  array<string, mixed>  $appointment
 * @param  array<string, mixed>  $overrides
 */
function dockKioskCheckIn(object $test, array $appointment, array $overrides = []): TestResponse
{
    return $test->postJson(DOCK_PUBLIC.'/dock-kiosk/check-in', array_merge(dockCheckInPayload($overrides), ['qr_code' => $appointment['qr_access_code']]));
}

function dockCountRows(string $table): int
{
    return DB::table($table)->count();
}
