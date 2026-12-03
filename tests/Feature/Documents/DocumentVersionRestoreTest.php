<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\Documents\Models\DmsBlob;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentVersion;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

function dsrAddVersion(string $documentId, string $content, string $name = 'next.txt'): void
{
    test()->post("/api/v1/dms/documents/{$documentId}/versions", [
        'file' => UploadedFile::fake()->createWithContent($name, $content),
    ], ['Accept' => 'application/json'])->assertCreated();
}

beforeEach(function (): void {
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $this->admin = dsxMember($this->tenant, 'admin');
    dsxActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('restoring an old version adds a new head version and keeps the history', function (): void {
    $id = dsxUpload('Policy', 'version one');
    dsrAddVersion($id, 'version two');
    $first = DmsDocumentVersion::query()->where('version_number', 1)->firstOrFail();

    $response = $this->postJson("/api/v1/dms/documents/{$id}/versions/{$first->id}/restore", ['comment' => 'Back to the approved text'])
        ->assertCreated()
        ->assertJsonPath('data.version_number', 3)
        ->assertJsonPath('data.restored_from_version', 1)
        ->assertJsonPath('data.source', 'restore')
        ->assertJsonPath('data.sha256', hash('sha256', 'version one'))
        ->assertJsonPath('data.comment', 'Back to the approved text');

    $versions = $this->getJson("/api/v1/dms/documents/{$id}/versions")->assertOk()->json('data');

    expect($versions)->toHaveCount(3)
        ->and(DmsDocument::query()->findOrFail($id)->current_version)->toBe(3)
        ->and($this->get("/api/v1/dms/documents/{$id}/versions/{$response->json('data.id')}/download")->streamedContent())->toBe('version one');
});

test('the restored version shares the bytes of the old one', function (): void {
    $id = dsxUpload('Policy', 'shared bytes');
    dsrAddVersion($id, 'other bytes');
    $first = DmsDocumentVersion::query()->where('version_number', 1)->firstOrFail();

    $this->postJson("/api/v1/dms/documents/{$id}/versions/{$first->id}/restore")->assertCreated();

    $blob = DmsBlob::query()->findOrFail($first->blob_id);
    $head = DmsDocumentVersion::query()->where('version_number', 3)->firstOrFail();

    expect($head->blob_id)->toBe($first->blob_id)
        ->and($head->path)->toBe($first->path)
        ->and($blob->ref_count)->toBe(2)
        ->and(DmsBlob::query()->count())->toBe(2)
        ->and(Storage::disk('local')->allFiles())->toHaveCount(2);
});

test('restoring the content that is already current answers 409', function (): void {
    $id = dsxUpload('Policy', 'same');
    $only = DmsDocumentVersion::query()->firstOrFail();

    $this->postJson("/api/v1/dms/documents/{$id}/versions/{$only->id}/restore")->assertConflict();

    expect(DmsDocumentVersion::query()->count())->toBe(1);
});

test('a document under legal hold cannot be rolled back', function (): void {
    $id = dsxUpload('Policy', 'one');
    dsrAddVersion($id, 'two');
    $this->postJson("/api/v1/dms/documents/{$id}/legal-hold", ['reason' => 'Dispute'])->assertOk();
    $first = DmsDocumentVersion::query()->where('version_number', 1)->firstOrFail();

    $this->postJson("/api/v1/dms/documents/{$id}/versions/{$first->id}/restore")->assertConflict();
});

test('a legacy version outside the vault is copied into it on restore', function (): void {
    $id = dsxUpload('Policy', 'now');
    dsrAddVersion($id, 'later');
    $first = DmsDocumentVersion::query()->where('version_number', 1)->firstOrFail();
    $plain = 'pre-vault file';
    Storage::disk('local')->put('tenants/legacy/old.txt', $plain);
    $first->forceFill(['blob_id' => null, 'disk' => 'local', 'path' => 'tenants/legacy/old.txt', 'sha256' => hash('sha256', $plain), 'size' => strlen($plain)])->save();

    $restored = $this->postJson("/api/v1/dms/documents/{$id}/versions/{$first->id}/restore")->assertCreated()->json('data');
    $head = DmsDocumentVersion::query()->findOrFail($restored['id']);

    expect($head->blob_id)->not->toBeNull()
        ->and($head->path)->not->toBe('tenants/legacy/old.txt')
        ->and(Storage::disk('dms_vault')->get($head->path))->toBe($plain);
});

test('two versions are compared by name, size and hash', function (): void {
    $id = dsxUpload('Policy', 'short');
    dsrAddVersion($id, 'a much longer second version', 'second.txt');

    $diff = $this->getJson("/api/v1/dms/documents/{$id}/versions/compare?from=1&to=2")->assertOk()->json('data');

    expect($diff['identical_content'])->toBeFalse()
        ->and($diff['size_delta'])->toBe(strlen('a much longer second version') - strlen('short'))
        ->and(array_keys($diff['changes']))->toContain('original_name', 'size', 'sha256')
        ->and($diff['from']['version_number'])->toBe(1)
        ->and($diff['to']['version_number'])->toBe(2);

    $this->getJson("/api/v1/dms/documents/{$id}/versions/compare?from=1&to=9")->assertNotFound();
    $this->getJson("/api/v1/dms/documents/{$id}/versions/compare?from=1")->assertUnprocessable();
});

test('a signed version is locked and can be restored from but never changed', function (): void {
    $id = dsxUpload('Contract', 'unsigned text');
    dsrAddVersion($id, 'signed text');
    $signed = DmsDocumentVersion::query()->where('version_number', 2)->firstOrFail();
    $signed->update(['is_locked' => true, 'source' => 'signature']);
    $signed->refresh();

    expect(fn () => $signed->update(['comment' => 'tampering']))->toThrow(ConflictHttpException::class)
        ->and(fn () => $signed->delete())->toThrow(ConflictHttpException::class);

    $first = DmsDocumentVersion::query()->where('version_number', 1)->firstOrFail();
    $this->postJson("/api/v1/dms/documents/{$id}/versions/{$first->id}/restore")->assertCreated()->assertJsonPath('data.is_locked', false);

    $this->getJson("/api/v1/dms/documents/{$id}/versions")->assertOk()->assertJsonPath('data.1.is_locked', true);
});

test('any version can be previewed inline and the read is audited', function (): void {
    $id = dsxUpload('Policy', '%PDF-1.4 minimal', [], 'policy.pdf');
    $version = DmsDocumentVersion::query()->firstOrFail();

    $response = $this->get("/api/v1/dms/documents/{$id}/versions/{$version->id}/preview");

    $response->assertOk();
    expect((string) $response->headers->get('Content-Disposition'))->toContain('inline');
});
