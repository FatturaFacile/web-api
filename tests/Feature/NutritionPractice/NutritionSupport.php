<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use Database\Seeders\NutritionReferenceDataSeeder;
use Database\Seeders\NutritionVerticalDictionarySeeder;
use Modules\NutritionPractice\Models\FoodReference;
use Modules\NutritionPractice\Models\NutritionRecord;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const NU_API = '/api/v1/nutrition';

/**
 * Builders of the nutrition practice tests (Mod 270): an Italian company, a practitioner signed in with a role, the global dictionary and food references,
 * patient records and visits driven through the API. The clock stands on Monday 18 January 2027.
 */
function nuSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Studio Nutrizione '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Studio Nutrizione Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altro Studio', 'legal_name' => 'Altro Studio Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new NutritionVerticalDictionarySeeder)->run();
    (new NutritionReferenceDataSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function nuRecordPayload(array $overrides = []): array
{
    return array_merge([
        'patient_name' => 'Giulia Rossi', 'biological_sex' => 'female', 'birth_date' => '1990-06-15', 'height_cm' => 168, 'activity_level_pal' => 1.55,
        'practitioner_category' => 'biologist_nutritionist', 'clinical_notes' => 'Lactose intolerance, reflux', 'allergies_intolerances' => ['lactose'],
        'target_weight_kg' => 60, 'target_kcal' => 1800, 'macro_split_target' => ['proteins_pct' => 25, 'carbs_pct' => 45, 'fats_pct' => 30],
        'informed_consent_at' => '2027-01-10 10:00:00', 'privacy_policy_version' => '2026-1',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function nuRecord(object $test, array $overrides = []): NutritionRecord
{
    $id = (string) $test->postJson(NU_API.'/records', nuRecordPayload($overrides))->assertCreated()->json('data.id');

    return NutritionRecord::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function nuClient(object $test, array $overrides = []): Contact
{
    return Contact::factory()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'first_name' => 'Giulia', 'last_name' => 'Rossi', 'country' => 'IT', 'fiscal_code' => 'RSSGLI90H55H501X',
        'email' => 'giulia@example.com', 'phone' => '+39 333 1234567',
    ], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function nuVisitPayload(array $overrides = []): array
{
    return array_merge(['measured_at' => '2027-01-18 09:00:00', 'weight_kg' => 68.5, 'waist_cm' => 78, 'hip_cm' => 98, 'resistance_rz_ohm' => 520, 'reactance_xc_ohm' => 52], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function nuVisit(object $test, string $recordId, array $overrides = []): string
{
    return (string) $test->postJson(NU_API.'/records/'.$recordId.'/measurements', nuVisitPayload($overrides))->assertCreated()->json('data.id');
}

function nuFood(string $name): FoodReference
{
    return FoodReference::query()->where('name', $name)->firstOrFail();
}

/**
 * A second user of the company with the given role; the session stays on the previous user.
 */
function nuUser(object $test, string $role): User
{
    $previous = $test->actor;
    $user = treasuryActor($test, $role);
    treasuryActAs($test, $previous);

    return $user;
}
