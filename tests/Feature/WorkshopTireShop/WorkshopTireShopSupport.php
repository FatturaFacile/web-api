<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Database\Seeders\WorkshopTireShopDictionarySeeder;
use Database\Seeders\WorkshopTireShopReferenceDataSeeder;
use Modules\Inventory\Models\Warehouse;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const WTS_API = '/api/v1/workshop-tire-shop';

/**
 * Builders of the workshop and tire shop tests (Mod 124): a Swiss company (the Italian one is a second tenant of the cross-border cases), the global
 * dictionary and tariff reference data, vehicles, deposits and work orders driven through the API. The clock stands on Monday 18 January 2027.
 */
function wtsSetUp(object $test, string $country = 'CH', string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Garage '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Garage Srl',
        'country' => $country,
        'default_currency' => $country === 'CH' ? 'CHF' : 'EUR',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altro Garage', 'legal_name' => 'Altro Garage Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new WorkshopTireShopDictionarySeeder)->run();
    (new WorkshopTireShopReferenceDataSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * A warehouse of the company with the tire hotel racks provisioned through the setup endpoint.
 */
function wtsWarehouse(object $test): Warehouse
{
    $warehouse = Warehouse::create(['tenant_id' => $test->tenant->id, 'name' => 'Main', 'code' => 'MAIN', 'is_primary' => true]);
    $test->postJson(WTS_API.'/setup/provision')->assertOk();

    return $warehouse;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function wtsCustomer(object $test, array $overrides = []): Contact
{
    return Contact::factory()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'first_name' => 'Mario', 'last_name' => 'Keller', 'country' => 'CH', 'email' => 'mario@example.com', 'phone' => '+41 79 123 45 67',
    ], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function wtsVehiclePayload(array $overrides = []): array
{
    return array_merge([
        'license_plate' => 'TI 123456', 'country_code' => 'CH', 'vehicle_class' => 'passenger', 'make' => 'Volkswagen', 'model' => 'Golf', 'kw_power' => 110,
        'first_registration_date' => '2020-03-10', 'current_mileage_km' => 64000, 'swiss_type_approval_code' => '1ab234', 'approved_tire_sizes' => ['205/55 R16'],
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the "data" of the created vehicle
 */
function wtsVehicle(object $test, array $overrides = []): array
{
    return (array) $test->postJson(WTS_API.'/vehicles', wtsVehiclePayload($overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the whole response data of the check-in (deposit, warnings, labels, receipt_html)
 */
function wtsCheckIn(object $test, string $vehicleId, array $overrides = []): array
{
    return (array) $test->postJson(WTS_API.'/tire-deposits', array_merge([
        'vehicle_id' => $vehicleId, 'season_type' => 'winter', 'tire_brand' => 'Continental', 'tire_size' => '205/55 R16 91H', 'dot_code' => '2223',
        'tread_depth_fl_mm' => 6.5, 'tread_depth_fr_mm' => 6.2, 'tread_depth_rl_mm' => 6.0, 'tread_depth_rr_mm' => 6.1, 'with_rims' => true, 'rim_type' => 'alloy',
    ], $overrides))->assertCreated()->json('data');
}
