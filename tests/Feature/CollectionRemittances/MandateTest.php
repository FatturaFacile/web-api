<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\CollectionRemittances\Models\DirectDebitMandate;

require_once __DIR__.'/CollectionSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    crfSetUp($this);
});

test('a mandate gets an automatic UMR, starts as a draft with the FRST sequence and is activated only with its signed document', function (): void {
    $id = $this->postJson(CRF_API.'/mandates', [
        'customer_id' => $this->customer->id, 'scheme_type' => 'SEPA_SDD_CORE', 'creditor_identifier' => CRF_CREDITOR_ID, 'debtor_iban' => 'DE89 3704 0044 0532 0130 00',
        'debtor_name' => 'Cliente Alfa Spa',
    ])->assertCreated()
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.sequence_type', 'FRST')
        ->assertJsonPath('data.debtor_iban', CRF_IBAN_DE)
        ->assertJsonPath('data.has_signed_document', false)
        ->json('data.id');

    expect(DirectDebitMandate::query()->findOrFail($id)->unique_mandate_reference)->toMatch('/^UMR-\d{4}-000001$/');

    $this->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertStatus(422)->assertJsonPath('code', 'mandate_document_required');

    $this->postJson(CRF_API.'/mandates/'.$id.'/document', ['document' => UploadedFile::fake()->create('signed.pdf', 20, 'application/pdf'), 'signed_at' => now()->subDay()->toDateString()])
        ->assertOk()
        ->assertJsonPath('data.status', 'PENDING_SIGNATURE')
        ->assertJsonPath('data.has_signed_document', true);

    $this->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertOk()->assertJsonPath('data.status', 'ACTIVE')->assertJsonPath('data.is_collectable', true);
});

test('the IBAN checksum, the BIC and the creditor identifier are validated', function (): void {
    $base = ['customer_id' => $this->customer->id, 'scheme_type' => 'SEPA_SDD_CORE', 'creditor_identifier' => CRF_CREDITOR_ID, 'debtor_iban' => CRF_IBAN_DE, 'debtor_name' => 'Cliente'];

    $this->postJson(CRF_API.'/mandates', array_merge($base, ['debtor_iban' => 'DE89370400440532013001']))->assertStatus(422)->assertJsonPath('code', 'invalid_iban');
    $this->postJson(CRF_API.'/mandates', array_merge($base, ['debtor_bic' => 'XX']))->assertStatus(422)->assertJsonPath('code', 'invalid_bic');
    $this->postJson(CRF_API.'/mandates', array_merge($base, ['creditor_identifier' => 'IT00ZZZ01234567890']))->assertStatus(422)->assertJsonPath('code', 'invalid_creditor_identifier');
});

test('a SEPA B2B mandate needs a business debtor and its registration at the debtor bank, a Swiss one a Swiss IBAN', function (): void {
    $base = ['customer_id' => $this->customer->id, 'scheme_type' => 'SEPA_SDD_B2B', 'creditor_identifier' => CRF_CREDITOR_ID, 'debtor_iban' => CRF_IBAN_DE, 'debtor_name' => 'Cliente'];

    $this->postJson(CRF_API.'/mandates', array_merge($base, ['debtor_is_business' => false]))->assertStatus(422)->assertJsonPath('code', 'b2b_requires_business_debtor');

    $id = $this->postJson(CRF_API.'/mandates', array_merge($base, ['debtor_is_business' => true]))->assertCreated()->json('data.id');
    $this->postJson(CRF_API.'/mandates/'.$id.'/document', ['document' => UploadedFile::fake()->create('signed.pdf', 10, 'application/pdf')])->assertOk();
    $this->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertStatus(422)->assertJsonPath('code', 'b2b_bank_mandate_not_registered');

    $this->putJson(CRF_API.'/mandates/'.$id, ['bank_mandate_registered' => true])->assertOk();
    $this->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertOk()->assertJsonPath('data.status', 'ACTIVE');

    $this->postJson(CRF_API.'/mandates', ['customer_id' => $this->customer->id, 'scheme_type' => 'CH_LSV_PLUS', 'creditor_identifier' => 'LSV12345', 'debtor_iban' => CRF_IBAN_DE, 'debtor_name' => 'Cliente'])
        ->assertStatus(422)->assertJsonPath('code', 'swiss_debtor_iban_required');
});

test('an active mandate is suspended and reactivated, a revoked one is final and an active one cannot be edited', function (): void {
    $id = crfActiveMandate($this);

    $this->putJson(CRF_API.'/mandates/'.$id, ['debtor_name' => 'Altro'])->assertStatus(422)->assertJsonPath('code', 'mandate_not_editable');
    $this->postJson(CRF_API.'/mandates/'.$id.'/suspend')->assertOk()->assertJsonPath('data.status', 'SUSPENDED');
    $this->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertOk()->assertJsonPath('data.status', 'ACTIVE');
    $this->postJson(CRF_API.'/mandates/'.$id.'/revoke', [])->assertStatus(422);
    $this->postJson(CRF_API.'/mandates/'.$id.'/revoke', ['reason' => 'Customer request'])->assertOk()->assertJsonPath('data.status', 'REVOKED')->assertJsonPath('data.revocation_reason', 'Customer request');
    $this->postJson(CRF_API.'/mandates/'.$id.'/revoke', ['reason' => 'Again'])->assertStatus(422)->assertJsonPath('code', 'mandate_not_revocable');
    $this->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertStatus(422)->assertJsonPath('code', 'mandate_not_activatable');
});

test('the archive is searchable and filterable and the printable mandate is a PDF', function (): void {
    $core = crfActiveMandate($this);
    $this->postJson(CRF_API.'/mandates', ['customer_id' => $this->customer->id, 'scheme_type' => 'CH_LSV_PLUS', 'creditor_identifier' => 'LSV12345', 'debtor_iban' => CRF_IBAN_CH, 'debtor_name' => 'Cliente Svizzero'])->assertCreated();

    $this->getJson(CRF_API.'/mandates')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(CRF_API.'/mandates?scheme_type=CH_LSV_PLUS')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.debtor_name', 'Cliente Svizzero');
    $this->getJson(CRF_API.'/mandates?status=ACTIVE')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.id', $core);
    $this->getJson(CRF_API.'/mandates?q=svizzero')->assertOk()->assertJsonPath('meta.total', 1);

    $response = $this->get(CRF_API.'/mandates/'.$core.'/pdf');
    $response->assertOk();

    expect($response->headers->get('Content-Type'))->toContain('application/pdf')->and(substr((string) $response->getContent(), 0, 4))->toBe('%PDF');
});

test('the mandates of another company are not visible', function (): void {
    $id = crfActiveMandate($this);

    $other = treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(CRF_API.'/mandates')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(CRF_API.'/mandates/'.$id)->assertNotFound();

    expect($other->id)->not->toBeEmpty();
});

test('a member without a finance role is refused', function (): void {
    treasuryActor($this, 'member');

    $this->getJson(CRF_API.'/mandates')->assertForbidden();
});
