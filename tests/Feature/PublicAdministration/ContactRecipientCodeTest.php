<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function paxContactPayload(array $overrides = []): array
{
    return array_merge(['type' => 'client', 'country' => 'IT', 'company_name' => 'ASL Roma 1'], $overrides);
}

it('accepts the six character office code of a public administration and keeps its profile', function (): void {
    $response = $this->postJson('/api/v1/crm/contacts', paxContactPayload([
        'sdi_code' => 'ufabcd',
        'is_public_administration' => true,
        'is_healthcare_entity' => true,
        'nso_endpoint_id' => '0201:UFABCD',
    ]))->assertCreated();

    $response->assertJsonPath('data.sdi_code', 'UFABCD')
        ->assertJsonPath('data.is_public_administration', true)
        ->assertJsonPath('data.is_healthcare_entity', true)
        ->assertJsonPath('data.nso_endpoint_id', '0201:UFABCD')
        ->assertJsonPath('data.ipa_status', null)
        ->assertJsonPath('data.ipa_verified_at', null);

    $stored = Contact::query()->findOrFail($response->json('data.id'));

    expect($stored->sdi_code)->toBe('UFABCD')
        ->and($stored->is_public_administration)->toBeTrue()
        ->and($stored->is_healthcare_entity)->toBeTrue()
        ->and($stored->nso_endpoint_id)->toBe('0201:UFABCD');
});

it('keeps accepting the seven character code of a private recipient', function (): void {
    $this->postJson('/api/v1/crm/contacts', paxContactPayload(['company_name' => 'Acme SRL', 'sdi_code' => 'm5uxcr1']))
        ->assertCreated()
        ->assertJsonPath('data.sdi_code', 'M5UXCR1')
        ->assertJsonPath('data.is_public_administration', false)
        ->assertJsonPath('data.is_healthcare_entity', false)
        ->assertJsonPath('data.nso_endpoint_id', null);
});

it('still refuses a code that is neither a recipient code nor an office code', function (string $code): void {
    $this->postJson('/api/v1/crm/contacts', paxContactPayload(['sdi_code' => $code]))
        ->assertUnprocessable()
        ->assertJsonValidationErrors('sdi_code');
})->with([
    'hyphen in a seven character code' => ['M5UX-R1'],
    'five characters' => ['ABCDE'],
    'eight characters' => ['ABCDEFGH'],
    'hyphen in a six character code' => ['UF-BCD'],
]);

it('explains a refused recipient code in the language of the user', function (): void {
    $response = $this->postJson('/api/v1/crm/contacts', paxContactPayload(['sdi_code' => 'M5UX-R1']))->assertUnprocessable();

    expect($response->json('errors.sdi_code.0'))
        ->toBe('The recipient code "M5UX-R1" is not valid: 7 characters for private recipients or 6 (IPA office code) for public administrations.');

    $italian = $this->withHeader('X-Language-Code', 'it')->postJson('/api/v1/crm/contacts', paxContactPayload(['sdi_code' => 'M5UX-R1']))->assertUnprocessable();

    expect($italian->json('errors.sdi_code.0'))->toContain('Il codice destinatario «M5UX-R1» non è valido');
});

it('refuses an NSO endpoint that is not a scheme and an identifier, with the localized message', function (): void {
    $response = $this->postJson('/api/v1/crm/contacts', paxContactPayload(['nso_endpoint_id' => 'ABC123']))
        ->assertUnprocessable()
        ->assertJsonValidationErrors('nso_endpoint_id');

    expect($response->json('errors.nso_endpoint_id.0'))
        ->toBe('The NSO endpoint "ABC123" is not valid: use the scheme and the identifier, for example 0201:ABC123.');
});

it('accepts the NSO endpoints of the IPA and of the VAT scheme', function (string $endpoint): void {
    $this->postJson('/api/v1/crm/contacts', paxContactPayload(['nso_endpoint_id' => $endpoint, 'company_name' => 'Ente '.$endpoint]))
        ->assertCreated()
        ->assertJsonPath('data.nso_endpoint_id', $endpoint);
})->with(['0201:UFABCD', '9906:01234567897']);

it('updates the public administration profile of a customer', function (): void {
    $contact = paxContact($this->tenant, ['sdi_code' => 'ABC1234', 'company_name' => 'Ente futuro']);

    $this->putJson("/api/v1/crm/contacts/{$contact->id}", ['sdi_code' => 'UFABCD', 'is_public_administration' => true, 'nso_endpoint_id' => '0201:UFABCD'])
        ->assertOk()
        ->assertJsonPath('data.sdi_code', 'UFABCD')
        ->assertJsonPath('data.is_public_administration', true)
        ->assertJsonPath('data.nso_endpoint_id', '0201:UFABCD');

    $this->putJson("/api/v1/crm/contacts/{$contact->id}", ['nso_endpoint_id' => 'bad'])->assertUnprocessable()->assertJsonValidationErrors('nso_endpoint_id');
    $this->putJson("/api/v1/crm/contacts/{$contact->id}", ['is_healthcare_entity' => 'maybe'])->assertUnprocessable()->assertJsonValidationErrors('is_healthcare_entity');
});
