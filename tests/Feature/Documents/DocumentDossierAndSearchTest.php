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

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

function dsdFiles(array $files): array
{
    return array_map(static fn (string $name, string $content): UploadedFile => UploadedFile::fake()->createWithContent($name, $content), array_keys($files), array_values($files));
}

beforeEach(function (): void {
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $this->other = Tenant::create(['name' => 'Beta', 'legal_name' => 'Beta SA']);
    $this->admin = dsxMember($this->tenant, 'admin');
    $this->customer = Contact::create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Acme']);
    dsxActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('files uploaded into a dossier are stored and linked to the record', function (): void {
    $response = $this->post("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents", [
        'files' => dsdFiles(['contract.txt' => 'contract body', 'id-card.txt' => 'identity body']),
        'document_type' => 'contract',
    ], ['Accept' => 'application/json'])->assertCreated();

    expect(collect($response->json('data'))->pluck('status')->all())->toBe(['created', 'created']);

    $documents = $this->getJson("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents")->assertOk();

    expect($documents->json('data'))->toHaveCount(2)
        ->and($documents->json('data.0.document_type'))->toBe('contract')
        ->and($documents->json('data.0.link_labels.0.linkable_type'))->toBe('contact')
        ->and($documents->json('data.0.link_labels.0.label'))->toBe('Acme');

    $summary = $this->getJson("/api/v1/dms/dossiers/contact/{$this->customer->id}/summary")->assertOk()->json('data');

    expect($summary['document_count'])->toBe(2)
        ->and($summary['by_type'])->toBe(['contract' => 2])
        ->and($summary['total_bytes'])->toBe(strlen('contract body') + strlen('identity body'))
        ->and($summary['signed_count'])->toBe(0);
});

test('a file already stored is reported as a duplicate and stored on request', function (): void {
    $url = "/api/v1/dms/dossiers/contact/{$this->customer->id}/documents";
    $first = $this->post($url, ['files' => dsdFiles(['a.txt' => 'same bytes'])], ['Accept' => 'application/json'])->assertCreated()->json('data.0.document_id');

    $again = $this->post($url, ['files' => dsdFiles(['b.txt' => 'same bytes'])], ['Accept' => 'application/json'])->assertCreated()->json('data.0');

    expect($again['status'])->toBe('duplicate')
        ->and($again['existing_document_id'])->toBe($first)
        ->and(DmsDocument::query()->count())->toBe(1);

    $forced = $this->post($url, ['files' => dsdFiles(['b.txt' => 'same bytes']), 'allow_duplicate' => 1], ['Accept' => 'application/json'])->assertCreated()->json('data.0.status');

    expect($forced)->toBe('created')->and(DmsDocument::query()->count())->toBe(2);
});

test('a full vault is reported per file instead of failing the batch', function (): void {
    config(['dms.quota.default_bytes' => 700]);

    $results = $this->post("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents", [
        'files' => dsdFiles(['small.txt' => str_repeat('a', 100), 'huge.txt' => str_repeat('b', 5000)]),
    ], ['Accept' => 'application/json'])->assertCreated()->json('data');

    expect(collect($results)->pluck('status')->all())->toBe(['created', 'quota_exceeded']);
});

test('a dossier of an unknown record, of another company or of an unknown type is not found', function (): void {
    $foreign = Contact::create(['tenant_id' => $this->other->id, 'type' => 'customer', 'company_name' => 'Foreign']);

    $this->getJson('/api/v1/dms/dossiers/contact/'.Str::uuid().'/documents')->assertNotFound();
    $this->getJson("/api/v1/dms/dossiers/contact/{$foreign->id}/documents")->assertNotFound();
    $this->getJson("/api/v1/dms/dossiers/spaceship/{$this->customer->id}/summary")->assertNotFound();
    $this->post("/api/v1/dms/dossiers/contact/{$foreign->id}/documents", ['files' => dsdFiles(['a.txt' => 'x'])], ['Accept' => 'application/json'])->assertNotFound();
});

test('the entity types of a dossier include every business record a document can link to', function (): void {
    $types = $this->getJson('/api/v1/dms/dossiers')->assertOk()->json('data');

    expect($types)->toContain('contact', 'supplier', 'sales_order', 'project', 'employee', 'quote', 'invoice');
});

test('keywords are searched inside the OCR text and come back with a highlighted excerpt', function (): void {
    $id = dsxUpload('Scan 17', 'Fattura numero 42 con scadenza venerdi prossimo', [], 'scan.txt');
    $this->postJson("/api/v1/dms/documents/{$id}/ocr")->assertStatus(202);

    expect(DmsDocument::query()->findOrFail($id)->ocr_text)->toContain('scadenza venerdi');

    $result = $this->getJson('/api/v1/dms/search?q=scadenza')->assertOk();

    expect($result->json('data'))->toHaveCount(1)
        ->and($result->json('data.0.id'))->toBe($id)
        ->and($result->json('data.0.snippet.source'))->toBe('ocr')
        ->and($result->json('data.0.snippet.text'))->toContain('scadenza')
        ->and($result->json('meta.terms'))->toBe(['scadenza']);

    $range = $result->json('data.0.snippet.ranges.0');
    expect(mb_substr($result->json('data.0.snippet.text'), $range['start'], $range['length']))->toBe('scadenza');

    $this->getJson('/api/v1/dms/search?q=inesistente')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/dms/search?q=scadenza+venerdi')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/dms/search?q=scadenza+lunedi')->assertOk()->assertJsonCount(0, 'data');
});

test('the OCR text is not part of the document response', function (): void {
    $id = dsxUpload('Scan', 'private words inside the scan', [], 'scan.txt');
    $this->postJson("/api/v1/dms/documents/{$id}/ocr")->assertStatus(202);

    $this->getJson("/api/v1/dms/documents/{$id}")->assertOk()->assertJsonMissingPath('data.ocr_text');
});

test('the search filters by linked record, category, tags, dates and signature state', function (): void {
    $this->post("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents", ['files' => dsdFiles(['a.txt' => 'alpha']), 'document_type' => 'contract'], ['Accept' => 'application/json'])->assertCreated();
    dsxUpload('Loose invoice', 'beta', ['document_type' => 'invoice']);

    $this->getJson("/api/v1/dms/search?linkable_type=contact&linkable_id={$this->customer->id}")->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/dms/search?document_type=invoice')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.title', 'Loose invoice');
    $this->getJson('/api/v1/dms/search?date_from='.now()->addDay()->toDateString())->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/dms/search?date_from='.now()->toDateString().'&date_to='.now()->toDateString())->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/dms/search?signature_status=none')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/dms/search?signature_status=signed')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/dms/search?signature_status=bogus')->assertUnprocessable();
    $this->getJson('/api/v1/dms/search?date_from=2030-01-02&date_to=2030-01-01')->assertUnprocessable();
});

test('confidential documents are only visible to the roles that may read them', function (): void {
    $id = dsxUpload('Salary review', 'salaries', ['is_confidential' => 1]);
    dsxUpload('Public memo', 'memo');

    $accountant = dsxMember($this->tenant, 'accountant');
    $member = dsxMember($this->tenant, 'member');

    dsxActAs($accountant, $this->tenant);
    $this->getJson("/api/v1/dms/documents/{$id}")->assertOk()->assertJsonPath('data.is_confidential', true);
    $this->getJson('/api/v1/dms/search')->assertOk()->assertJsonCount(2, 'data');

    dsxActAs($member, $this->tenant);
    $this->getJson("/api/v1/dms/documents/{$id}")->assertNotFound();
    $this->getJson("/api/v1/dms/documents/{$id}/versions")->assertNotFound();
    $this->getJson('/api/v1/dms/search')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.title', 'Public memo');
    $this->getJson('/api/v1/dms/search?q=salaries')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson("/api/v1/dms/dossiers/contact/{$this->customer->id}/summary")->assertOk();
});

test('only the roles that may read confidential documents can mark one', function (): void {
    dsxActAs(dsxMember($this->tenant, 'member'), $this->tenant);

    $this->post('/api/v1/dms/documents', [
        'title' => 'Sneaky',
        'file' => UploadedFile::fake()->createWithContent('a.txt', 'x'),
        'is_confidential' => 1,
    ], ['Accept' => 'application/json'])->assertForbidden();

    $this->post("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents", [
        'files' => dsdFiles(['a.txt' => 'x']),
        'is_confidential' => 1,
    ], ['Accept' => 'application/json'])->assertForbidden();

    $id = dsxUpload('Fine', 'ok');
    $this->putJson("/api/v1/dms/documents/{$id}", ['is_confidential' => true])->assertForbidden();
});

test('the dossier summary counts confidential documents for those who can see them', function (): void {
    $this->post("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents", ['files' => dsdFiles(['a.txt' => 'one']), 'is_confidential' => 1], ['Accept' => 'application/json'])->assertCreated();
    $this->post("/api/v1/dms/dossiers/contact/{$this->customer->id}/documents", ['files' => dsdFiles(['b.txt' => 'two'])], ['Accept' => 'application/json'])->assertCreated();

    $this->getJson("/api/v1/dms/dossiers/contact/{$this->customer->id}/summary")->assertOk()
        ->assertJsonPath('data.document_count', 2)
        ->assertJsonPath('data.confidential_count', 1);

    dsxActAs(dsxMember($this->tenant, 'member'), $this->tenant);

    $this->getJson("/api/v1/dms/dossiers/contact/{$this->customer->id}/summary")->assertOk()
        ->assertJsonPath('data.document_count', 1)
        ->assertJsonPath('data.confidential_count', 0);
});

test('another company never sees the documents of this one in a search', function (): void {
    dsxUpload('Mine', 'my words');

    dsxActAs(dsxMember($this->other, 'admin'), $this->other);

    $this->getJson('/api/v1/dms/search?q=words')->assertOk()->assertJsonCount(0, 'data');
});
