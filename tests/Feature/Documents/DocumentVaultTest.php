<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\Documents\Models\DmsBlob;
use Modules\Documents\Models\DmsDocumentVersion;
use Modules\Documents\Services\DocumentVault;
use Modules\Documents\Services\StorageQuota;
use Modules\Documents\Vault\EncryptingFilesystemAdapter;

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $this->admin = dsxMember($this->tenant, 'admin');
    dsxActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('files are encrypted at rest and come back readable', function (): void {
    $id = dsxUpload('Lease', 'secret lease clauses');
    $version = DmsDocumentVersion::query()->firstOrFail();

    $raw = Storage::disk('local')->get($version->path);

    expect($version->disk)->toBe('dms_vault')
        ->and(str_starts_with($raw, EncryptingFilesystemAdapter::Magic))->toBeTrue()
        ->and($raw)->not->toContain('secret lease')
        ->and(Storage::disk('dms_vault')->get($version->path))->toBe('secret lease clauses')
        ->and(Storage::disk('dms_vault')->size($version->path))->toBe(strlen('secret lease clauses'));

    $download = $this->get("/api/v1/dms/documents/{$id}/versions/{$version->id}/download");

    expect($download->streamedContent())->toBe('secret lease clauses');
    $this->getJson("/api/v1/dms/documents/{$id}/versions/{$version->id}/verify")->assertOk()->assertJsonPath('data.is_intact', true);
});

test('the same bytes are stored once and the file leaves the disk with the last reference', function (): void {
    dsxUpload('A', 'identical bytes');
    dsxUpload('B', 'identical bytes', ['allow_duplicate' => 1], 'copy.txt');

    $blob = DmsBlob::query()->firstOrFail();
    $versions = DmsDocumentVersion::query()->get();

    expect(DmsBlob::query()->count())->toBe(1)
        ->and($blob->ref_count)->toBe(2)
        ->and($versions->pluck('path')->unique())->toHaveCount(1)
        ->and(Storage::disk('local')->allFiles())->toHaveCount(1);

    $vault = app(DocumentVault::class);
    $vault->release((string) $blob->id, (string) $blob->disk, (string) $blob->path);

    expect(Storage::disk('local')->exists($blob->path))->toBeTrue()
        ->and($blob->refresh()->ref_count)->toBe(1);

    $vault->release((string) $blob->id, (string) $blob->disk, (string) $blob->path);

    expect(Storage::disk('local')->exists($blob->path))->toBeFalse()
        ->and(DmsBlob::query()->count())->toBe(0);
});

test('the usage tells the physical bytes, the logical bytes and what deduplication saved', function (): void {
    dsxUpload('A', str_repeat('a', 500));
    dsxUpload('B', str_repeat('a', 500), ['allow_duplicate' => 1], 'copy.txt');

    $usage = $this->getJson('/api/v1/dms/storage')->assertOk()->json('data');

    expect($usage['logical_bytes'])->toBe(1000)
        ->and($usage['physical_bytes'])->toBe(500 + EncryptingFilesystemAdapter::Overhead)
        ->and($usage['saved_bytes'])->toBe(1000 - (500 + EncryptingFilesystemAdapter::Overhead))
        ->and($usage['blob_count'])->toBe(1);
});

test('a full vault refuses new files with 413 and frees up when the quota grows', function (): void {
    config(['dms.quota.default_bytes' => 1000]);

    dsxUpload('Fits', str_repeat('x', 400));

    $this->post('/api/v1/dms/documents', [
        'title' => 'Too big',
        'file' => UploadedFile::fake()->createWithContent('big.txt', str_repeat('y', 2000)),
    ], ['Accept' => 'application/json'])->assertStatus(413);

    expect(DmsDocumentVersion::query()->count())->toBe(1)
        ->and(app(StorageQuota::class)->usage()['is_full'])->toBeFalse();

    $this->putJson('/api/v1/dms/storage', ['quota_bytes' => 100000])->assertOk()->assertJsonPath('data.quota_bytes', 100000);

    dsxUpload('Now fits', str_repeat('y', 2000), [], 'big.txt');

    expect(DmsDocumentVersion::query()->count())->toBe(2);
});

test('a quota of null is unlimited and only managers change it', function (): void {
    $this->putJson('/api/v1/dms/storage', ['quota_bytes' => null])->assertOk()->assertJsonPath('data.quota_bytes', null)->assertJsonPath('data.available_bytes', null);

    $member = dsxMember($this->tenant, 'member');
    dsxActAs($member, $this->tenant);

    $this->putJson('/api/v1/dms/storage', ['quota_bytes' => 5])->assertForbidden();
    $this->getJson('/api/v1/dms/storage')->assertOk();
});

test('the quota is per tenant', function (): void {
    $other = Tenant::create(['name' => 'Beta', 'legal_name' => 'Beta SA']);
    $this->putJson('/api/v1/dms/storage', ['quota_bytes' => 12345])->assertOk();

    dsxActAs(dsxMember($other, 'admin'), $other);

    $this->getJson('/api/v1/dms/storage')->assertOk()->assertJsonPath('data.quota_bytes', (int) config('dms.quota.default_bytes'));
});
