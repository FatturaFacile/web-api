<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;

require_once __DIR__.'/MdmSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mdmSetUp($this);
});

test('saving a partner fills the search columns that the duplicate engine indexes', function (): void {
    $partner = mdmPartner(['company_name' => 'Rossi Costruzioni S.r.l.', 'phone' => '+39 02 1234567', 'email' => 'info@rossi-costruzioni.it']);

    $fresh = Contact::query()->findOrFail($partner->id);

    expect($fresh->normalized_legal_name)->toBe('rossi costruzioni')
        ->and($fresh->phonetic_code)->toBe('KSTRSN RS')
        ->and($fresh->normalized_phone)->toBe('021234567')
        ->and($fresh->email_domain)->toBe('rossi-costruzioni.it');

    $fresh->update(['company_name' => 'Bianchi SpA']);

    expect($fresh->refresh()->normalized_legal_name)->toBe('bianchi');
});

test('the same VAT number in another spelling is a 100 percent exact match', function (): void {
    $existing = mdmPartner(['company_name' => 'Impresa Edile F.lli Rossi', 'vat_number' => '00743110157']);

    $response = $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Rossi Costruzioni Srl', 'vat_number' => 'IT 007 43110157'])->assertOk();

    $response->assertJsonPath('meta.count', 1)
        ->assertJsonPath('data.0.partner.id', $existing->id)
        ->assertJsonPath('data.0.similarity_score_percentage', 100)
        ->assertJsonPath('data.0.match_reasons.0', 'ExactVatMatch');
});

test('a Swiss UID matches a partner stored with the VAT suffix', function (): void {
    $existing = mdmPartner(['company_name' => 'Alpina SA', 'country' => 'CH', 'vat_number' => 'CHE-116.281.710 MWST']);

    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Alpina', 'uid_number' => 'CHE-116.281.710'])->assertOk()
        ->assertJsonPath('data.0.partner.id', $existing->id)
        ->assertJsonPath('data.0.match_reasons.0', 'ExactVatMatch');
});

test('a misspelt name is found by trigram similarity and a similar-sounding one by the phonetic key', function (): void {
    $rossi = mdmPartner(['company_name' => 'Rossi Costruzioni S.r.l.']);
    mdmPartner(['company_name' => 'Verdi Giardini S.r.l.']);

    $response = $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Rosi Costruzioni'])->assertOk();

    $response->assertJsonPath('meta.count', 1)->assertJsonPath('data.0.partner.id', $rossi->id);
    expect($response->json('data.0.match_reasons'))->toContain('FuzzyNameTrigram', 'PhoneticMatch')
        ->and($response->json('data.0.similarity_score_percentage'))->toBeGreaterThan(70);
});

test('the same IBAN is a duplicate even under a different name, and its blind index never leaks the number', function (): void {
    $existing = mdmPartner(['company_name' => 'Uno Srl', 'iban' => 'IT60X0542811101000000123456']);

    $response = $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Totally Different', 'iban' => 'it60 x054 2811 1010 0000 0123 456'])->assertOk();

    $response->assertJsonPath('data.0.partner.id', $existing->id)->assertJsonPath('data.0.match_reasons.0', 'SameIban');
    expect($response->getContent())->not->toContain('IT60X0542811101000000123456');
});

test('the same phone number or the same company mailbox domain points to a duplicate, a shared free mailbox does not', function (): void {
    $byPhone = mdmPartner(['company_name' => 'Alfa', 'phone' => '02 1234567']);
    mdmPartner(['company_name' => 'Beta', 'email' => 'x@gmail.com']);

    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Gamma', 'phone' => '+39 021234567'])->assertOk()
        ->assertJsonPath('data.0.partner.id', $byPhone->id)
        ->assertJsonPath('data.0.match_reasons.0', 'SamePhoneOrDomain');

    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Delta', 'email' => 'y@gmail.com'])->assertOk()->assertJsonPath('meta.count', 0);
});

test('only the partners of the company are compared and a merged partner never comes back', function (): void {
    mdmPartner(['company_name' => 'Rossi Costruzioni', 'vat_number' => '00743110157'], $this->otherTenant);
    $merged = mdmPartner(['company_name' => 'Rossi Costruzioni', 'vat_number' => '00743110157']);
    $merged->forceFill(['merged_into_partner_id' => (string) Str::uuid()])->saveQuietly();

    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Rossi Costruzioni', 'vat_number' => '00743110157'])->assertOk()->assertJsonPath('meta.count', 0);
});

test('editing a partner excludes itself from its own duplicates', function (): void {
    $partner = mdmPartner(['company_name' => 'Rossi Costruzioni', 'vat_number' => '00743110157']);

    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Rossi Costruzioni', 'vat_number' => '00743110157', 'exclude_partner_id' => $partner->id])->assertOk()->assertJsonPath('meta.count', 0);
});

test('with persist the matches enter the review queue once, whatever the number of checks', function (): void {
    $existing = mdmPartner(['company_name' => 'Rossi Costruzioni', 'vat_number' => '00743110157']);
    $payload = ['company_name' => 'Rossi Costruzioni Srl', 'vat_number' => '00743110157', 'persist' => true];

    $first = $this->postJson(MDM_API.'/detect-duplicates', $payload)->assertOk();
    $second = $this->postJson(MDM_API.'/detect-duplicates', $payload)->assertOk();

    expect(MasterDataDeduplicationCandidate::query()->count())->toBe(1)
        ->and($first->json('data.0.candidate_id'))->toBe($second->json('data.0.candidate_id'));

    $candidate = MasterDataDeduplicationCandidate::query()->firstOrFail();
    expect($candidate->existing_partner_id)->toBe($existing->id)
        ->and($candidate->source)->toBe('pre_save')
        ->and($candidate->resolution_action->value)->toBe('Pending')
        ->and($candidate->match_reasons)->toContain('ExactVatMatch');
});

test('a detection without any key field is refused', function (): void {
    $this->postJson(MDM_API.'/detect-duplicates', [])->assertStatus(422);
    $this->postJson(MDM_API.'/detect-duplicates', ['country' => 'IT'])->assertStatus(422);
});

test('the score never falls under the configured minimum', function (): void {
    mdmPartner(['company_name' => 'Rossi Costruzioni']);
    config(['mdm.duplicates.min_score' => 95]);

    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Rosi Costruzioni'])->assertOk()->assertJsonPath('meta.count', 0);
});
