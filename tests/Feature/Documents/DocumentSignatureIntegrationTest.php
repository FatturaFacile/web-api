<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentVersion;
use Modules\Documents\Services\DocumentLibrary;
use Modules\Documents\Services\DocumentSignatureStatus;
use Modules\ElectronicSignature\Models\SignatureEnvelope;

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

function dssEnvelope(Tenant $tenant, string $documentId, string $status, string $jurisdiction = 'ZertES', string $level = 'FEQ'): SignatureEnvelope
{
    return SignatureEnvelope::create([
        'tenant_id' => $tenant->id,
        'signable_type' => 'document',
        'signable_id' => $documentId,
        'verification_code' => Str::upper(Str::random(16)),
        'title' => 'Agreement',
        'required_level' => $level,
        'jurisdiction' => $jurisdiction,
        'routing_mode' => 'parallel',
        'status' => $status,
        'provider' => 'native',
    ]);
}

beforeEach(function (): void {
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $this->admin = dsxMember($this->tenant, 'admin');
    dsxActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('the signature state of a document comes from its envelopes', function (): void {
    $draftOnly = dsxUpload('Unsigned', 'one');
    $pending = dsxUpload('Pending', 'two');
    $signed = dsxUpload('Signed', 'three');
    $declined = dsxUpload('Declined', 'four');
    dssEnvelope($this->tenant, $pending, 'pending', 'eIDAS', 'FEA');
    dssEnvelope($this->tenant, $signed, 'completed');
    dssEnvelope($this->tenant, $declined, 'declined');

    $states = app(DocumentSignatureStatus::class)->forDocuments([$draftOnly, $pending, $signed, $declined]);

    expect($states[$draftOnly]['status'])->toBe('none')
        ->and($states[$pending]['status'])->toBe('pending')
        ->and($states[$pending]['jurisdiction'])->toBe('eIDAS')
        ->and($states[$pending]['level'])->toBe('FEA')
        ->and($states[$signed]['status'])->toBe('signed')
        ->and($states[$signed]['jurisdiction'])->toBe('ZertES')
        ->and($states[$declined]['status'])->toBe('declined');
});

test('a completed envelope wins over a later cancelled one', function (): void {
    $id = dsxUpload('Contract', 'text');
    dssEnvelope($this->tenant, $id, 'completed');
    dssEnvelope($this->tenant, $id, 'cancelled');

    expect(app(DocumentSignatureStatus::class)->forDocuments([$id])[$id]['status'])->toBe('signed');
});

test('the search filters by signature state and the results carry the badge', function (): void {
    $unsigned = dsxUpload('Unsigned', 'one');
    $pending = dsxUpload('Pending', 'two');
    $signed = dsxUpload('Signed', 'three');
    dssEnvelope($this->tenant, $pending, 'partially_signed', 'eIDAS', 'FEA');
    dssEnvelope($this->tenant, $signed, 'completed');

    $this->getJson('/api/v1/dms/search?signature_status=signed')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $signed)
        ->assertJsonPath('data.0.signature.status', 'signed')->assertJsonPath('data.0.signature.jurisdiction', 'ZertES');
    $this->getJson('/api/v1/dms/search?signature_status=pending')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $pending);
    $this->getJson('/api/v1/dms/search?signature_status=none')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $unsigned);
    $this->getJson('/api/v1/dms/search?signature_status=declined')->assertOk()->assertJsonCount(0, 'data');
});

test('the signed file joins the document as a locked version that history keeps', function (): void {
    $id = dsxUpload('Agreement', 'unsigned agreement');
    $envelope = dssEnvelope($this->tenant, $id, 'completed');
    $document = DmsDocument::query()->findOrFail($id);

    $version = app(DocumentLibrary::class)->addVersion(
        $document,
        UploadedFile::fake()->createWithContent('agreement-signed.pdf', '%PDF-1.4 signed'),
        'Signed',
        $this->admin,
        ['source' => 'signature', 'is_locked' => true, 'signature_envelope_id' => (string) $envelope->id]
    );

    expect($version->is_locked)->toBeTrue()
        ->and($version->source)->toBe('signature')
        ->and($version->signature_envelope_id)->toBe((string) $envelope->id);

    $versions = $this->getJson("/api/v1/dms/documents/{$id}/versions")->assertOk()->json('data');

    expect($versions[0]['is_locked'])->toBeTrue()
        ->and($versions[0]['signature_envelope_id'])->toBe((string) $envelope->id)
        ->and($versions[1]['is_locked'])->toBeFalse();

    // The unsigned original can still be restored from: it becomes an unlocked head version.
    $original = DmsDocumentVersion::query()->where('version_number', 1)->firstOrFail();
    $this->postJson("/api/v1/dms/documents/{$id}/versions/{$original->id}/restore")->assertCreated()->assertJsonPath('data.is_locked', false);
});

test('a dossier lists the signature state of its documents and counts the signed ones', function (): void {
    $customer = Contact::create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Acme']);
    $uploads = collect(['a' => 'alpha', 'b' => 'beta'])->map(fn (string $content, string $name) => $this->post("/api/v1/dms/dossiers/contact/{$customer->id}/documents", [
        'files' => [UploadedFile::fake()->createWithContent("{$name}.txt", $content)],
    ], ['Accept' => 'application/json'])->assertCreated()->json('data.0.document_id'))->values();
    dssEnvelope($this->tenant, $uploads[0], 'completed');
    dssEnvelope($this->tenant, $uploads[1], 'pending');

    $this->getJson("/api/v1/dms/dossiers/contact/{$customer->id}/summary")->assertOk()
        ->assertJsonPath('data.signed_count', 1)
        ->assertJsonPath('data.pending_signature_count', 1);

    $this->getJson("/api/v1/dms/dossiers/contact/{$customer->id}/documents?signature_status=signed")->assertOk()->assertJsonCount(1, 'data');
});
