<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/MdmSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mdmSetUp($this);
});

test('a partner filled from an official registry stores and returns the certified registry metadata', function (): void {
    $response = $this->postJson('/api/v1/crm/contacts', [
        'type' => 'client', 'country' => 'IT', 'legal_type' => 'company', 'company_name' => 'Rossi Costruzioni S.r.l.', 'vat_number' => '00743110157',
        'registry_source' => 'ItalianBusinessRegisterCciaa', 'rea_number_province' => 'MI-1234567', 'share_capital' => 10000, 'legal_form' => 'SRL',
        'vat_active_status' => 'Active', 'registry_last_verified_at' => '2026-12-04T10:00:00Z', 'sdi_code' => 'ABC1234', 'pec' => 'rossi@pec.rossi.it',
    ])->assertCreated();

    $response->assertJsonPath('data.registry_source', 'ItalianBusinessRegisterCciaa')
        ->assertJsonPath('data.rea_number_province', 'MI-1234567')
        ->assertJsonPath('data.legal_form', 'SRL')
        ->assertJsonPath('data.vat_active_status', 'Active')
        ->assertJsonPath('data.share_capital', '10000.00');

    $partner = Contact::query()->findOrFail($response->json('data.id'));
    expect($partner->registry_last_verified_at)->not->toBeNull()
        ->and($partner->normalized_legal_name)->toBe('rossi costruzioni');
});

test('the registry metadata only accepts the values the registries produce', function (): void {
    $payload = ['type' => 'client', 'country' => 'IT', 'legal_type' => 'company', 'company_name' => 'Rossi'];

    $this->postJson('/api/v1/crm/contacts', $payload + ['legal_form' => 'LLC'])->assertStatus(422);
    $this->postJson('/api/v1/crm/contacts', $payload + ['vat_active_status' => 'Maybe'])->assertStatus(422);
    $this->postJson('/api/v1/crm/contacts', $payload + ['registry_source' => 'Wikipedia'])->assertStatus(422);
    $this->postJson('/api/v1/crm/contacts', $payload + ['share_capital' => -5])->assertStatus(422);
});

test('an existing partner can be updated with a fresh registry verification', function (): void {
    $partner = mdmPartner(['company_name' => 'Rossi', 'vat_number' => '00743110157']);

    $this->putJson('/api/v1/crm/contacts/'.$partner->id, ['company_name' => 'Rossi', 'registry_source' => 'EuViesVat', 'vat_active_status' => 'Active', 'registry_last_verified_at' => '2026-12-04T10:00:00Z'])
        ->assertOk()
        ->assertJsonPath('data.registry_source', 'EuViesVat');
});
