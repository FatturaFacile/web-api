<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Database\Seeders\SurgeryClinicReferenceDataSeeder;
use Database\Seeders\SurgeryClinicVerticalDictionarySeeder;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const SC_API = '/api/v1/surgery-clinic';

/**
 * Builders of the outpatient surgery clinic tests (Mod 309): a Swiss company, a clinic manager signed in with a role, the global reference data, the master
 * data (rooms, team, kit) created through the API and procedures driven through the WHO checklist. The clock stands on Monday 1 March 2027, 07:00.
 */
function scSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-03-01 07:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Clinica Demo '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Clinica Demo SA',
        'country' => 'CH',
        'default_currency' => 'CHF',
        'vat_number' => 'CHE-123.456.789',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Clinica', 'legal_name' => 'Altra Clinica SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    (new SurgeryClinicVerticalDictionarySeeder)->run();
    (new SurgeryClinicReferenceDataSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $payload
 */
function scMaster(object $test, string $entity, array $payload): string
{
    return (string) $test->postJson(SC_API.'/master/'.$entity, $payload)->assertCreated()->json('data.id');
}

/**
 * A complete clinic: two operating rooms, two recovery beds, the four members of the team, a sterile kit and the fee rules.
 *
 * @return array<string, string>
 */
function scClinic(object $test): array
{
    $ids = [
        'or1' => scMaster($test, 'rooms', ['code' => 'OR1', 'name' => 'Operating room 1', 'room_type' => 'operating_room', 'turnover_minutes' => 15, 'sanitization_minutes' => 20]),
        'or2' => scMaster($test, 'rooms', ['code' => 'OR2', 'name' => 'Operating room 2', 'room_type' => 'operating_room', 'turnover_minutes' => 10, 'sanitization_minutes' => 10]),
        'bed1' => scMaster($test, 'rooms', ['code' => 'REC1', 'name' => 'Recovery bed 1', 'room_type' => 'recovery_bed', 'turnover_minutes' => 0, 'sanitization_minutes' => 5]),
        'surgeon' => scMaster($test, 'staff', ['name' => 'Dr. Anna Keller', 'role' => 'surgeon']),
        'surgeon2' => scMaster($test, 'staff', ['name' => 'Dr. Marco Ferri', 'role' => 'surgeon']),
        'assistant' => scMaster($test, 'staff', ['name' => 'Dr. Luca Moretti', 'role' => 'assistant_surgeon']),
        'anesth' => scMaster($test, 'staff', ['name' => 'Dr. Sara Brunner', 'role' => 'anesthesiologist']),
        'scrub' => scMaster($test, 'staff', ['name' => 'Giulia Conti', 'role' => 'scrub_nurse']),
        'scrub2' => scMaster($test, 'staff', ['name' => 'Elena Rossi', 'role' => 'scrub_nurse']),
        'kit' => scMaster($test, 'kits', ['code' => 'KIT-1', 'name' => 'Laparoscopy set', 'instrument_count' => 28]),
        'kit2' => scMaster($test, 'kits', ['code' => 'KIT-2', 'name' => 'General set', 'instrument_count' => 30]),
    ];

    foreach (['kit', 'kit2'] as $kit) {
        $test->postJson(SC_API.'/kits/'.$ids[$kit].'/sterilize', ['autoclave_ref' => 'AC-1', 'passed' => true])->assertCreated();
    }

    foreach ([['lead_surgeon', 60], ['assistant_surgeon', 15], ['anesthesiologist', 15]] as [$role, $percent]) {
        scMaster($test, 'fee-rules', ['role' => $role, 'rule_type' => 'percentage', 'rule_value' => $percent, 'deduct_room_rental' => true, 'deduct_materials' => true]);
    }

    return $ids;
}

/**
 * @param  array<string, string>  $clinic
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function scBooking(array $clinic, array $overrides = []): array
{
    return array_merge([
        'patient_name' => 'Mario Rossi', 'patient_birth_date' => '1975-04-12', 'patient_insurance_number' => '756.1234.5678.97', 'clinical_notes' => 'Inguinal hernia, no allergies',
        'jurisdiction' => 'CH', 'care_setting' => 'ambulatory', 'tariff_system' => 'tarmed', 'tariff_code' => '39.0300', 'procedure_name' => 'Inguinal hernia repair',
        'billable_amount' => 10000, 'room_rental_amount' => 1500, 'materials_amount' => 500,
        'operating_room_id' => $clinic['or1'], 'recovery_room_id' => $clinic['bed1'], 'lead_surgeon_id' => $clinic['surgeon'], 'assistant_surgeon_id' => $clinic['assistant'],
        'anesthesiologist_id' => $clinic['anesth'], 'scrub_nurse_id' => $clinic['scrub'], 'sterile_instrument_kit_id' => $clinic['kit'],
        'surgery_start_at' => '2027-03-02 09:00:00', 'duration_minutes' => 60, 'prep_minutes' => 15, 'recovery_minutes' => 90,
    ], $overrides);
}

/**
 * @param  array<string, string>  $clinic
 * @param  array<string, mixed>  $overrides
 */
function scProcedure(object $test, array $clinic, array $overrides = []): SurgicalProcedure
{
    $id = (string) $test->postJson(SC_API.'/procedures', scBooking($clinic, $overrides))->assertCreated()->json('data.id');

    return SurgicalProcedure::query()->findOrFail($id);
}

/**
 * Signs a WHO phase with every item ticked.
 */
function scSignPhase(object $test, string $procedureId, string $phase): void
{
    $items = collect($test->getJson(SC_API.'/procedures/'.$procedureId.'/checklists')->assertOk()->json('data'))
        ->firstWhere('phase', $phase)['items'];

    $test->postJson(SC_API.'/procedures/'.$procedureId.'/checklists/'.$phase.'/complete', [
        'items' => array_map(static fn (array $item): array => ['key' => $item['key'], 'checked' => true], $items),
    ])->assertOk();
}

/**
 * Takes a booked procedure to the skin incision: check-in, initial counts, Sign-In, Time-Out, incision.
 */
function scToSurgery(object $test, string $procedureId): void
{
    $test->postJson(SC_API.'/procedures/'.$procedureId.'/advance', ['target' => 'checked_in'])->assertOk();
    $test->postJson(SC_API.'/procedures/'.$procedureId.'/counts', ['stage' => 'initial', 'gauze_count' => 20, 'instrument_count' => 28])->assertOk();
    scSignPhase($test, $procedureId, 'sign_in');
    scSignPhase($test, $procedureId, 'time_out');
    $test->postJson(SC_API.'/procedures/'.$procedureId.'/advance', ['target' => 'in_surgery'])->assertOk()->assertJsonPath('data.status', 'in_surgery');
}

/**
 * Takes a procedure in surgery to the closure: final counts, Sign-Out, completed.
 */
function scToCompleted(object $test, string $procedureId): void
{
    $test->postJson(SC_API.'/procedures/'.$procedureId.'/counts', ['stage' => 'final', 'gauze_count' => 20, 'instrument_count' => 28])->assertOk()->assertJsonPath('data.counts.reconciled', true);
    scSignPhase($test, $procedureId, 'sign_out');
    $test->postJson(SC_API.'/procedures/'.$procedureId.'/advance', ['target' => 'completed'])->assertOk()->assertJsonPath('data.status', 'completed');
}

function scCustomer(Tenant $tenant, string $name = 'Mario Rossi'): Contact
{
    return Contact::factory()->create(['tenant_id' => $tenant->id, 'first_name' => $name, 'last_name' => 'Patient', 'country' => 'CH', 'email' => 'patient@example.com']);
}
