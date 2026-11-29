<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Database\Seeders\NotaryVerticalDictionarySeeder;
use Modules\NotaryVertical\Models\DeedDossier;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const NT_API = '/api/v1/notary';

/**
 * Builders of the notary vertical tests (Mod 361): an Italian company, a member signed in with a role, the global dictionary and fee brackets, and
 * deed dossiers driven through the API up to the stipulation. The clock stands on Monday 18 January 2027.
 */
function ntSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Studio Notarile '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Studio Notarile Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altro Studio', 'legal_name' => 'Altro Studio Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new NotaryVerticalDictionarySeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ntDossierPayload(array $overrides = []): array
{
    return array_merge([
        'jurisdiction' => 'IT', 'category' => 'real_estate_conveyance', 'property_scenario' => 'prima_casa', 'notary_name' => 'Notaio Demo',
        'notary_code' => 'NOT-001', 'declared_value' => 250000,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ntDossier(object $test, array $overrides = []): DeedDossier
{
    $id = (string) $test->postJson(NT_API.'/dossiers', ntDossierPayload($overrides))->assertCreated()->json('data.id');

    return DeedDossier::query()->findOrFail($id);
}

function ntClient(object $test, string $name = 'Cliente Srl'): Contact
{
    return Contact::factory()->create(['tenant_id' => $test->tenant->id, 'company_name' => $name, 'country' => 'IT']);
}

/**
 * A dossier with parties, assets, the verified checklist and the completed due diligence, moved to "ready for the deed".
 *
 * @param  array<string, mixed>  $overrides
 */
function ntReady(object $test, array $overrides = []): DeedDossier
{
    $dossier = ntDossier($test, $overrides);
    $id = (string) $dossier->id;
    $test->putJson(NT_API.'/dossiers/'.$id.'/parties', ['parties' => [
        ['role' => 'seller', 'name' => 'Marco Bianchi', 'fiscal_code' => 'BNCMRC70A01H501X', 'marital_regime' => 'comunione'],
        ['role' => 'buyer', 'name' => 'Laura Verdi', 'fiscal_code' => 'VRDLRA85M41F205Z', 'marital_regime' => 'separazione'],
    ]])->assertOk();

    if (($overrides['jurisdiction'] ?? 'IT') === 'IT') {
        $test->putJson(NT_API.'/dossiers/'.$id.'/assets', ['assets' => [
            ['asset_type' => 'real_estate', 'description' => 'Apartment', 'foglio' => '12', 'particella' => '345', 'subalterno' => '6', 'cadastral_category' => 'A/2', 'cadastral_income' => 800, 'declared_price' => 250000],
        ]])->assertOk();
    } else {
        $test->putJson(NT_API.'/dossiers/'.$id.'/assets', ['assets' => [
            ['asset_type' => 'real_estate', 'description' => 'Villa', 'egrid' => 'CH123456789012', 'grundbuch_folio' => 'LUG-4521', 'declared_price' => 850000],
        ]])->assertOk();
    }

    $test->putJson(NT_API.'/dossiers/'.$id.'/checklist', ['items' => array_map(
        static fn (string $type): array => ['item_type' => $type, 'status' => 'verified', 'reference' => 'REF-'.$type],
        (array) config('notary_vertical.ledger.checklist_items_real_estate'),
    )])->assertOk();
    $test->putJson(NT_API.'/dossiers/'.$id.'/aml', ['identity_verified' => true])->assertOk()->assertJsonPath('data.aml.status', 'completed');
    $test->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'due_diligence'])->assertOk();
    $test->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'ready_for_deed'])->assertOk();

    return DeedDossier::query()->findOrFail($id);
}

/**
 * A stipulated dossier (repertory number issued).
 *
 * @param  array<string, mixed>  $overrides
 */
function ntStipulated(object $test, array $overrides = [], bool $collected = false): DeedDossier
{
    $dossier = ntReady($test, $overrides);
    $test->postJson(NT_API.'/dossiers/'.$dossier->id.'/stipulate', ['collected' => $collected])->assertOk();

    return DeedDossier::query()->findOrFail($dossier->id);
}

/**
 * A stipulated dossier with its MUI generated (taxes of the first-home sale of 250,000 euro: 5,365.00).
 *
 * @return array{0: DeedDossier, 1: string}
 */
function ntWithMui(object $test, array $overrides = []): array
{
    $dossier = ntStipulated($test, $overrides);
    $muiId = (string) $test->postJson(NT_API.'/dossiers/'.$dossier->id.'/mui')->assertCreated()->json('data.id');

    return [$dossier, $muiId];
}

/**
 * Drives a submission up to the registration (or the transcription).
 */
function ntRegister(object $test, string $muiId, bool $transcribe = false, bool $clean = true): void
{
    $test->postJson(NT_API.'/mui/'.$muiId.'/transmit')->assertOk();
    $test->postJson(NT_API.'/mui/'.$muiId.'/register', ['registration_number' => 'REG-1', 'registration_date' => '2027-01-20'])->assertOk();

    if ($transcribe) {
        $test->postJson(NT_API.'/mui/'.$muiId.'/transcribe', [
            'transcription_note_number' => 'TR-1', 'transcription_date' => '2027-01-25', 'conservatoria' => 'Milano 1', 'clean' => $clean,
        ])->assertOk();
    }
}

/**
 * Registers a client payment: tax advances 5,365.00, price escrow 4,000.00 and fees 635.00 by default.
 *
 * @param  array<string, mixed>  $overrides
 */
function ntPay(object $test, DeedDossier $dossier, array $overrides = []): void
{
    $test->postJson(NT_API.'/ledger/payments', array_merge([
        'dossier_id' => (string) $dossier->id, 'amount' => 10000, 'tax_advance' => 5365, 'price_escrow' => 4000, 'fees' => 635,
        'value_date' => '2027-01-18', 'bank_reference' => 'WIRE-1', 'counterparty' => 'Buyer', 'escrow_beneficiary' => 'Marco Bianchi',
    ], $overrides))->assertCreated();
}
