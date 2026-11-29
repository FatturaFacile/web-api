<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\NotaryVertical\Models\DeedDossier;

require_once __DIR__.'/NotarySupport.php';

uses(RefreshDatabase::class);

test('a dossier is opened as a draft with a generated code', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/dossiers', ntDossierPayload())
        ->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.property_scenario', 'prima_casa')
        ->assertJsonPath('data.aml.status', 'pending');

    $code = (string) DeedDossier::query()->firstOrFail()->dossier_code;
    expect($code)->toStartWith('FN-2027-');
});

test('an Italian real estate deed needs its tax scenario and a Swiss deed needs the canton', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/dossiers', ntDossierPayload(['property_scenario' => null]))->assertUnprocessable()->assertJsonPath('code', 'scenario_required');
    $this->postJson(NT_API.'/dossiers', ntDossierPayload(['jurisdiction' => 'CH', 'property_scenario' => null]))->assertUnprocessable()->assertJsonPath('code', 'canton_required');
    $this->postJson(NT_API.'/dossiers', ntDossierPayload(['jurisdiction' => 'CH', 'canton' => 'ZH', 'property_scenario' => null]))->assertUnprocessable()->assertJsonValidationErrors(['canton']);
    $this->postJson(NT_API.'/dossiers', ntDossierPayload(['jurisdiction' => 'CH', 'canton' => 'TI', 'property_scenario' => null]))->assertCreated()->assertJsonPath('data.canton', 'TI');
});

test('the dossier code is unique inside the company', function (): void {
    ntSetUp($this);
    $this->postJson(NT_API.'/dossiers', ntDossierPayload(['dossier_code' => 'FN-CUSTOM']))->assertCreated();

    $this->postJson(NT_API.'/dossiers', ntDossierPayload(['dossier_code' => 'FN-CUSTOM']))->assertUnprocessable()->assertJsonValidationErrors(['dossier_code']);
});

test('the deed is not ready without parties, assets, a completed due diligence and the verified documents', function (): void {
    ntSetUp($this);
    $dossier = ntDossier($this);
    $id = (string) $dossier->id;
    $this->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'due_diligence'])->assertOk();

    $this->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'ready_for_deed'])->assertUnprocessable()->assertJsonPath('code', 'parties_required');

    $this->putJson(NT_API.'/dossiers/'.$id.'/parties', ['parties' => [['role' => 'buyer', 'name' => 'Laura Verdi']]])->assertOk();
    $this->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'ready_for_deed'])->assertUnprocessable()->assertJsonPath('code', 'assets_required');

    $this->putJson(NT_API.'/dossiers/'.$id.'/assets', ['assets' => [['asset_type' => 'real_estate', 'foglio' => '1', 'particella' => '2', 'declared_price' => 250000]]])->assertOk();
    $this->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'ready_for_deed'])->assertUnprocessable()->assertJsonPath('code', 'aml_not_completed');

    $this->putJson(NT_API.'/dossiers/'.$id.'/aml', ['identity_verified' => true])->assertOk();
    $this->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'ready_for_deed'])->assertUnprocessable()->assertJsonPath('code', 'checklist_incomplete');

    $this->putJson(NT_API.'/dossiers/'.$id.'/checklist', ['items' => array_map(
        static fn (string $type): array => ['item_type' => $type, 'status' => $type === 'ape' ? 'not_applicable' : 'verified'],
        (array) config('notary_vertical.ledger.checklist_items_real_estate'),
    )])->assertOk();
    $this->postJson(NT_API.'/dossiers/'.$id.'/transition', ['status' => 'ready_for_deed'])->assertOk()->assertJsonPath('data.status', 'ready_for_deed');
});

test('the stipulation, the registration and the transcription cannot be reached by a plain transition', function (): void {
    ntSetUp($this);
    $dossier = ntReady($this);

    foreach (['stipulated', 'registered_mui', 'transcribed'] as $status) {
        $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/transition', ['status' => $status])->assertUnprocessable()->assertJsonPath('code', 'transition_not_allowed');
    }

    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/transition', ['status' => 'draft'])->assertUnprocessable()->assertJsonPath('code', 'invalid_transition');
});

test('the stipulation issues the repertory number and freezes the dossier', function (): void {
    ntSetUp($this);
    $dossier = ntReady($this);

    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/stipulate', ['collected' => true])
        ->assertOk()
        ->assertJsonPath('data.status', 'stipulated')
        ->assertJsonPath('data.repertory.series', 'atti_tra_vivi')
        ->assertJsonPath('data.repertory.year', 2027)
        ->assertJsonPath('data.repertory.repertory_number', 1)
        ->assertJsonPath('data.repertory.collection_number', 1);

    $this->putJson(NT_API.'/dossiers/'.$dossier->id, ['declared_value' => 1])->assertUnprocessable()->assertJsonPath('code', 'dossier_frozen');
    $this->putJson(NT_API.'/dossiers/'.$dossier->id.'/parties', ['parties' => []])->assertUnprocessable()->assertJsonPath('code', 'dossier_frozen');
    $this->putJson(NT_API.'/dossiers/'.$dossier->id, ['notes' => 'Deed signed in the presence of the witnesses'])->assertOk()->assertJsonPath('data.notes', 'Deed signed in the presence of the witnesses');
    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/stipulate')->assertUnprocessable()->assertJsonPath('code', 'dossier_not_ready');
});

test('a dossier that is not ready cannot be stipulated', function (): void {
    ntSetUp($this);
    $dossier = ntDossier($this);

    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/stipulate')->assertUnprocessable()->assertJsonPath('code', 'dossier_not_ready');
});

test('the cadastral value of an asset is computed from its income with the revaluation and the multiplier of the scenario', function (): void {
    ntSetUp($this);
    $dossier = ntDossier($this);

    $this->putJson(NT_API.'/dossiers/'.$dossier->id.'/assets', ['assets' => [
        ['asset_type' => 'real_estate', 'cadastral_category' => 'A/2', 'cadastral_income' => 800, 'declared_price' => 240000],
        ['asset_type' => 'real_estate', 'cadastral_category' => 'C/6', 'cadastral_income' => 50, 'is_appurtenance' => true, 'declared_price' => 10000],
    ]])
        ->assertOk()
        // 800 x 1.05 x 110 = 92,400.00 and 50 x 1.05 x 110 = 5,775.00
        ->assertJsonPath('data.assets.0.cadastral_value', '92400.00')
        ->assertJsonPath('data.assets.1.cadastral_value', '5775.00');
});

test('the anti money laundering assessment scores the risk and flags the suspicious transaction report', function (): void {
    ntSetUp($this);
    $dossier = ntDossier($this);
    $this->putJson(NT_API.'/dossiers/'.$dossier->id.'/parties', ['parties' => [['role' => 'buyer', 'name' => 'Holding Srl', 'is_company' => true]]])->assertOk();

    $this->putJson(NT_API.'/dossiers/'.$dossier->id.'/aml', ['pep' => true, 'identity_verified' => false, 'sos_flagged' => true, 'sos_note' => 'Unusual source of funds'])
        ->assertOk()
        // PEP 40 + company without beneficial owner 25 + identity not verified 20
        ->assertJsonPath('data.aml.score', 85)
        ->assertJsonPath('data.aml.risk_level', 'high')
        ->assertJsonPath('data.aml.status', 'enhanced_required')
        ->assertJsonPath('data.aml.sos_flagged', true)
        ->assertJsonPath('data.aml.sos_channel', 'uif');

    $this->putJson(NT_API.'/dossiers/'.$dossier->id.'/aml', [
        'pep' => false, 'identity_verified' => true, 'beneficial_owners' => [['name' => 'Laura Verdi', 'fiscal_code' => 'VRDLRA85M41F205Z', 'ownership_percentage' => 100]],
    ])->assertOk()->assertJsonPath('data.aml.risk_level', 'low')->assertJsonPath('data.aml.status', 'completed')->assertJsonPath('data.aml.sos_channel', 'none');
});

test('a Swiss dossier sends the SOS to MROS', function (): void {
    ntSetUp($this);
    $dossier = ntDossier($this, ['jurisdiction' => 'CH', 'canton' => 'GE', 'property_scenario' => null]);

    $this->putJson(NT_API.'/dossiers/'.$dossier->id.'/aml', ['sos_flagged' => true])->assertOk()->assertJsonPath('data.aml.sos_channel', 'mros');
});

test('the dossiers are filtered by state and searched by party', function (): void {
    ntSetUp($this);
    $first = ntDossier($this);
    ntDossier($this, ['category' => 'succession_will', 'property_scenario' => null]);
    $this->putJson(NT_API.'/dossiers/'.$first->id.'/parties', ['parties' => [['role' => 'seller', 'name' => 'Giulia Esposito']]])->assertOk();

    $this->getJson(NT_API.'/dossiers?category=succession_will')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(NT_API.'/dossiers?q=esposito')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $first->id);
    $this->getJson(NT_API.'/dossiers?status=archived')->assertOk()->assertJsonCount(0, 'data');
});

test('the dossiers of another company are invisible', function (): void {
    ntSetUp($this);
    $dossier = ntDossier($this);
    $other = treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(NT_API.'/dossiers/'.$dossier->id)->assertNotFound()->assertJsonPath('code', 'dossier_not_found');
    $this->getJson(NT_API.'/dossiers')->assertOk()->assertJsonCount(0, 'data');
    expect($other)->not->toBeNull();
});

test('the dictionary serves the texts and the catalogues in the language of the request', function (): void {
    ntSetUp($this);

    $this->getJson('/api/v1/verticals/notary/dictionary')
        ->assertOk()
        ->assertJsonPath('data.catalogs.jurisdictions', ['IT', 'CH'])
        ->assertJsonPath('data.catalogs.dossier_transitions.draft', ['due_diligence'])
        ->assertJsonPath('data.catalogs.mui_transitions.transmitted', ['registered', 'rejected'])
        ->assertJsonStructure(['data' => ['locale', 'texts' => ['NOTARY.V.draft', 'NOTARY.TAX.registration_tax', 'NOTARY.UI.action.save'], 'catalogs']]);
});

test('a reader can look at the dossiers but cannot write them', function (): void {
    ntSetUp($this, 'sales');

    $this->getJson(NT_API.'/dossiers')->assertOk();
    $this->postJson(NT_API.'/dossiers', ntDossierPayload())->assertForbidden();
});
