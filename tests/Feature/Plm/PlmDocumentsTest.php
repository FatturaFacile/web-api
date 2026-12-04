<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Plm\Models\PlmDocument;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    $this->tenant = Tenant::create(['name' => 'Docs '.Str::random(4), 'legal_name' => 'Docs Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    pdocAct($this, 'owner');
    $this->item = MfgItem::factory()->create(['tenant_id' => $this->tenant->id]);
});

afterEach(fn () => app(TenantContext::class)->clear());

function pdocAct(object $test, string $role, ?Tenant $tenant = null): User
{
    $tenant ??= $test->tenant;
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@pdoc.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs($user);
    $test->withHeaders(['X-Tenant-Id' => (string) $tenant->id]);

    return $user;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pdocCreate(object $test, array $overrides = [], string $content = 'drawing-v1', string $name = 'drawing.pdf'): Illuminate\Testing\TestResponse
{
    return $test->post('/api/v1/plm/documents', [
        'mfg_item_id' => (string) $test->item->id,
        'code' => 'DWG-'.Str::upper(Str::random(5)),
        'title' => 'Assembly drawing',
        'category' => 'drawing',
        'file' => UploadedFile::fake()->createWithContent($name, $content),
        ...$overrides,
    ], ['Accept' => 'application/json']);
}

function pdocRevision(object $test, string $label = 'A'): array
{
    return $test->postJson('/api/v1/plm/revisions', ['mfg_item_id' => (string) $test->item->id, 'revision' => $label])->assertCreated()->json('data');
}

it('stores a document with its first checksummed version and an audit trail', function (): void {
    $data = pdocCreate($this, ['code' => 'DWG-001'], 'drawing-v1')->assertCreated()->json('data');

    expect($data['status'])->toBe('draft')
        ->and($data['current_version'])->toBe(1)
        ->and($data['versions'][0]['checksum_sha256'])->toBe(hash('sha256', 'drawing-v1'))
        ->and($data['versions'][0]['previewable'])->toBeTrue()
        ->and($data['versions'][0])->not->toHaveKey('storage_path')
        ->and(array_column($data['audit_trail'], 'event'))->toBe(['created', 'version_added']);

    Storage::disk('local')->assertExists(PlmDocument::query()->firstOrFail()->versions()->firstOrFail()->storage_path);
});

it('rejects duplicated codes, unknown extensions and a file identical to the current version', function (): void {
    $document = pdocCreate($this, ['code' => 'DWG-002'])->assertCreated()->json('data');

    pdocCreate($this, ['code' => 'DWG-002'])->assertUnprocessable()->assertJsonValidationErrors('code');
    pdocCreate($this, ['code' => 'EXE-1'], 'x', 'virus.exe')->assertUnprocessable()->assertJsonValidationErrors('file');

    $this->post("/api/v1/plm/documents/{$document['id']}/versions", ['file' => UploadedFile::fake()->createWithContent('drawing.pdf', 'drawing-v1')], ['Accept' => 'application/json'])
        ->assertUnprocessable()->assertJsonValidationErrors('file');
});

it('downloads a version with its checksum and previews only pdf and images inline', function (): void {
    $pdf = pdocCreate($this, ['code' => 'DWG-003'], 'pdf-bytes', 'a.pdf')->assertCreated()->json('data');
    $step = pdocCreate($this, ['code' => 'STP-003', 'category' => 'cad_model'], 'step-bytes', 'a.step')->assertCreated()->json('data');

    $download = $this->get("/api/v1/plm/documents/{$pdf['id']}/versions/1/download");
    $download->assertOk()->assertHeader('X-Checksum-Sha256', hash('sha256', 'pdf-bytes'));
    expect($download->headers->get('Content-Disposition'))->toContain('attachment');

    expect($this->get("/api/v1/plm/documents/{$pdf['id']}/versions/1/download?inline=1")->headers->get('Content-Disposition'))->toContain('inline')
        ->and($this->get("/api/v1/plm/documents/{$step['id']}/versions/1/download?inline=1")->headers->get('Content-Disposition'))->toContain('attachment');

    $this->get("/api/v1/plm/documents/{$pdf['id']}/versions/9/download")->assertNotFound();
});

it('refuses to download a file that was altered after upload', function (): void {
    $document = pdocCreate($this, ['code' => 'DWG-004'], 'original')->assertCreated()->json('data');
    $version = PlmDocument::query()->findOrFail($document['id'])->versions()->firstOrFail();
    Storage::disk('local')->put($version->storage_path, 'tampered');

    $this->getJson("/api/v1/plm/documents/{$document['id']}/versions/1/download")->assertUnprocessable()->assertJsonValidationErrors('file');
});

it('runs the approval workflow: submit, reject with a comment, resubmit, approve, new version reopens the draft', function (): void {
    $document = pdocCreate($this, ['code' => 'DWG-005'])->assertCreated()->json('data');
    $id = $document['id'];

    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'approve'])->assertUnprocessable();
    $this->postJson("/api/v1/plm/documents/{$id}/submit")->assertOk()->assertJsonPath('data.status', 'in_review');
    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'reject'])->assertUnprocessable()->assertJsonValidationErrors('comment');
    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'reject', 'comment' => 'Missing tolerances'])->assertOk()->assertJsonPath('data.status', 'draft');

    $this->postJson("/api/v1/plm/documents/{$id}/submit")->assertOk();
    $approved = $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'approve', 'comment' => 'OK'])->assertOk()->json('data');

    expect($approved['status'])->toBe('approved')
        ->and($approved['decided_by'])->not->toBeNull()
        ->and(array_column($approved['audit_trail'], 'event'))->toContain('submitted', 'rejected', 'approved');

    $this->post("/api/v1/plm/documents/{$id}/versions", ['file' => UploadedFile::fake()->createWithContent('drawing.pdf', 'drawing-v2'), 'change_note' => 'Tolerances added'], ['Accept' => 'application/json'])
        ->assertCreated()->assertJsonPath('data.current_version', 2)->assertJsonPath('data.status', 'draft');

    $this->deleteJson("/api/v1/plm/documents/{$id}")->assertNoContent();
});

it('makes an approved document obsolete and freezes it', function (): void {
    $id = pdocCreate($this, ['code' => 'DWG-006'])->assertCreated()->json('data.id');
    $this->postJson("/api/v1/plm/documents/{$id}/obsolete")->assertUnprocessable();
    $this->postJson("/api/v1/plm/documents/{$id}/submit")->assertOk();
    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'approve'])->assertOk();
    $this->deleteJson("/api/v1/plm/documents/{$id}")->assertUnprocessable();

    $this->postJson("/api/v1/plm/documents/{$id}/obsolete")->assertOk()->assertJsonPath('data.status', 'obsolete');
    $this->putJson("/api/v1/plm/documents/{$id}", ['title' => 'Changed'])->assertUnprocessable();
});

it('blocks the release of a revision until its documents are approved and freezes them afterwards', function (): void {
    $revision = pdocRevision($this);
    $id = pdocCreate($this, ['code' => 'DWG-007', 'revision_id' => $revision['id']])->assertCreated()->json('data.id');

    $this->postJson("/api/v1/plm/revisions/{$revision['id']}/release")->assertUnprocessable()->assertJsonValidationErrors('revision');

    $this->postJson("/api/v1/plm/documents/{$id}/submit")->assertOk();
    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'approve'])->assertOk();
    $this->postJson("/api/v1/plm/revisions/{$revision['id']}/release")->assertOk();

    $this->post("/api/v1/plm/documents/{$id}/versions", ['file' => UploadedFile::fake()->createWithContent('drawing.pdf', 'late-change')], ['Accept' => 'application/json'])
        ->assertUnprocessable()->assertJsonValidationErrors('revision_id');
    pdocCreate($this, ['code' => 'DWG-008', 'revision_id' => $revision['id']])->assertUnprocessable()->assertJsonValidationErrors('revision_id');
});

it('does not bind a document to a revision of another item', function (): void {
    $other = MfgItem::factory()->create(['tenant_id' => $this->tenant->id]);
    $revision = $this->postJson('/api/v1/plm/revisions', ['mfg_item_id' => (string) $other->id, 'revision' => 'A'])->assertCreated()->json('data');

    pdocCreate($this, ['revision_id' => $revision['id']])->assertUnprocessable()->assertJsonValidationErrors('revision_id');
});

it('compares the documents of two revisions by checksum', function (): void {
    $a = pdocRevision($this, 'A');
    $b = pdocRevision($this, 'B');

    pdocCreate($this, ['code' => 'SAME', 'revision_id' => $a['id']], 'same')->assertCreated();
    pdocCreate($this, ['code' => 'SAME', 'revision_id' => $b['id']], 'same')->assertUnprocessable();
    pdocCreate($this, ['code' => 'SAME-B', 'revision_id' => $b['id']], 'same')->assertCreated();
    pdocCreate($this, ['code' => 'ONLYA', 'revision_id' => $a['id']], 'only-a')->assertCreated();
    pdocCreate($this, ['code' => 'ONLYB', 'revision_id' => $b['id']], 'only-b')->assertCreated();

    $diff = $this->getJson("/api/v1/plm/documents-compare?from_revision_id={$a['id']}&to_revision_id={$b['id']}")->assertOk()->json('data');

    expect(array_column($diff['added'], 'code'))->toContain('SAME-B', 'ONLYB')
        ->and(array_column($diff['removed'], 'code'))->toContain('SAME', 'ONLYA')
        ->and($diff['changed'])->toBe([]);
});

it('filters the list and keeps documents inside the company', function (): void {
    pdocCreate($this, ['code' => 'DWG-100', 'title' => 'Pump casing'])->assertCreated();
    pdocCreate($this, ['code' => 'CRT-100', 'title' => 'CE certificate', 'category' => 'certificate'])->assertCreated();

    $this->getJson('/api/v1/plm/documents?category=certificate')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/plm/documents?search=casing')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.code', 'DWG-100');

    $id = PlmDocument::query()->where('code', 'DWG-100')->firstOrFail()->id;
    $other = Tenant::create(['name' => 'Other '.Str::random(4), 'legal_name' => 'Other Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    pdocAct($this, 'owner', $other);

    $this->getJson('/api/v1/plm/documents')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson("/api/v1/plm/documents/{$id}")->assertNotFound();
});

it('lets plain members read but not write, and reserves approvals to technical roles', function (): void {
    $id = pdocCreate($this, ['code' => 'DWG-200'])->assertCreated()->json('data.id');
    $this->postJson("/api/v1/plm/documents/{$id}/submit")->assertOk();

    pdocAct($this, 'accountant');
    $this->getJson("/api/v1/plm/documents/{$id}")->assertOk();
    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'approve'])->assertForbidden();

    pdocAct($this, 'technician');
    $this->postJson("/api/v1/plm/documents/{$id}/decide", ['decision' => 'approve'])->assertOk();
});
