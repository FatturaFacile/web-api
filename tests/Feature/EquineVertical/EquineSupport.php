<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Carbon\Carbon;
use Database\Seeders\EquineVerticalDictionarySeeder;
use Modules\EquineVertical\Models\MedicationLot;
use Modules\EquineVertical\Models\PatientDossier;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const EQ_API = '/api/v1/equine';

/**
 * Builders of the equine vertical tests (Mod 377): an Italian company, a member signed in with a role, the global substance catalogue and horses, lots,
 * owners and boxes created through the API. The clock stands on Monday 18 January 2027.
 */
function eqSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Scuderia '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Scuderia Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Scuderia', 'legal_name' => 'Altra Scuderia Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new EquineVerticalDictionarySeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function eqHorsePayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'Stella di Monte', 'sex' => 'MARE', 'jurisdiction' => 'IT', 'ueln_code' => '380A00123456789', 'microchip_code' => '380260000123456',
        'passport_number' => 'IT-FISE-0001', 'passport_authority' => 'FISE', 'food_chain_status' => 'DPA',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function eqHorse(object $test, array $overrides = []): PatientDossier
{
    $id = (string) $test->postJson(EQ_API.'/dossiers', eqHorsePayload($overrides))->assertCreated()->json('data.id');

    return PatientDossier::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function eqOwner(object $test, string $name, array $overrides = []): Contact
{
    return Contact::factory()->create(array_merge(['tenant_id' => $test->tenant->id, 'company_name' => $name, 'country' => 'IT'], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function eqLot(object $test, array $overrides = []): MedicationLot
{
    $id = (string) $test->postJson(EQ_API.'/medication-lots', array_merge([
        'location_type' => 'CLINIC', 'location_label' => 'Clinic pharmacy', 'product_name' => 'Finadyne', 'substance_code' => 'flunixin_meglumine',
        'lot_code' => 'LOT-001', 'expires_on' => '2028-01-01', 'ml_total' => 100, 'unit_cost_per_ml' => 0.5,
    ], $overrides))->assertCreated()->json('data.id');

    return MedicationLot::query()->findOrFail($id);
}

/**
 * Shares of a horse: a list of [owner, percentage].
 *
 * @param  list<array{0: Contact, 1: float|int|string}>  $owners
 */
function eqShares(object $test, PatientDossier $horse, array $owners): void
{
    $test->putJson(EQ_API.'/dossiers/'.$horse->id.'/shares', ['shares' => array_map(
        static fn (array $row, int $index): array => ['owner_customer_id' => (string) $row[0]->id, 'ownership_percentage' => $row[1], 'is_syndicate_manager' => $index === 0],
        $owners,
        array_keys($owners),
    )])->assertOk();
}

function eqHoursBetween(string $from, string $to): int
{
    return (int) Carbon::parse($from)->diffInHours(Carbon::parse($to), true);
}
