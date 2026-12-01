<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\SupplierPortalReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Models\SupplierCategory;
use Modules\SupplierPortal\Models\ComplianceOverride;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Support\SupplierDocumentCatalogue;

require_once __DIR__.'/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-10 09:00:00');
    $this->tenant = sqTenant();
    $this->admin = sqMember($this->tenant, 'admin');
    $this->buyer = sqMember($this->tenant, 'purchasing');
    $this->quality = sqMember($this->tenant, 'quality');
});

afterEach(fn () => app(TenantContext::class)->clear());

test('the dossier matrix shows each requirement with its status, countdown, criticality and blocking flag', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC', ['legal_reference' => 'D.M. 30/01/2015', 'issuing_authority' => 'INPS']);
    $iso = sqRequirement($this->tenant, 'ISO_9001', ['criticality' => 'WARNING', 'is_mandatory' => false, 'sort_order' => 20]);
    $insurance = sqRequirement($this->tenant, 'INSURANCE_RC', ['sort_order' => 30]);
    sqDocument($this->tenant, $supplier, $iso, 'accepted', '2028-03-30');
    sqDocument($this->tenant, $supplier, $iso, 'submitted', null);
    sqDocument($this->tenant, $supplier, $insurance, 'rejected', null, ['rejection_reason' => 'Wrong period', 'reviewer_notes' => 'Internal: call the broker']);

    $data = sqAct($this->quality, $this->tenant)->getJson("/api/v1/supplier-portal/suppliers/{$supplier->id}/compliance")->assertOk()->json('data');
    $rows = collect($data['rows'])->keyBy('requirement.code');

    expect($data['summary']['is_blocked'])->toBeTrue()
        ->and(collect($data['summary']['blocking_issues'])->pluck('reason', 'code')->all())->toBe(['DURC' => 'missing', 'INSURANCE_RC' => 'rejected'])
        ->and($data['summary']['completeness_percent'])->toBe('0.00')
        ->and($data['supplier']['country'])->toBe('IT')
        ->and($rows['DURC']['status'])->toBe('MISSING')->and($rows['DURC']['is_blocking'])->toBeTrue()->and($rows['DURC']['document'])->toBeNull()
        ->and($rows['DURC']['requirement']['legal_reference'])->toBe('D.M. 30/01/2015')->and($rows['DURC']['requirement']['alert_steps'])->toBe([30, 15, 7, 0])
        ->and($rows['ISO_9001']['status'])->toBe('APPROVED')->and($rows['ISO_9001']['is_blocking'])->toBeFalse()->and($rows['ISO_9001']['days_to_expiry'])->toBe(20)
        ->and($rows['ISO_9001']['requirement']['criticality'])->toBe('WARNING')->and($rows['ISO_9001']['pending_renewal']['verification_status'])->toBe('PENDING_REVIEW')
        ->and($rows['INSURANCE_RC']['status'])->toBe('REJECTED')->and($rows['INSURANCE_RC']['document']['rejection_reason'])->toBe('Wrong period')
        ->and($rows['INSURANCE_RC']['document']['reviewer_notes'])->toBe('Internal: call the broker');
});

test('the dossier shows the active override on the blocking lines', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC');

    sqAct($this->admin, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', ['supplier_id' => $supplier->id, 'scope' => 'BOTH', 'reason' => 'Plant shutdown risk', 'expires_at' => '2028-03-15T12:00:00Z'])->assertCreated();
    $data = $this->getJson("/api/v1/supplier-portal/suppliers/{$supplier->id}/compliance")->assertOk()->json('data');

    expect($data['overrides'])->toHaveCount(1)->and($data['rows'][0]['override']['scope'])->toBe('BOTH')->and($data['rows'][0]['override']['is_active'])->toBeTrue();
});

test('the dossier and the document lists never cross the company', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC');
    $supplier = sqSupplier($this->tenant);
    $document = sqDocument($this->tenant, $supplier, $requirement, 'accepted');

    $foreign = sqTenant('Straniera');
    $foreignAdmin = sqMember($foreign, 'admin');
    $foreignRequirement = sqRequirement($foreign, 'DURC');
    $foreignSupplier = sqSupplier($foreign);
    $foreignDocument = sqDocument($foreign, $foreignSupplier, $foreignRequirement, 'accepted');

    $client = sqAct($this->admin, $this->tenant);
    $client->getJson("/api/v1/supplier-portal/suppliers/{$foreignSupplier->id}/compliance")->assertNotFound();
    $client->getJson("/api/v1/supplier-portal/suppliers/{$foreignSupplier->id}/portal-users")->assertNotFound();
    $client->getJson("/api/v1/supplier-portal/documents/{$foreignDocument->id}/preview")->assertNotFound();
    $client->getJson("/api/v1/supplier-portal/suppliers/{$supplier->id}/compliance/requirements/{$foreignRequirement->id}/history")->assertNotFound();
    expect(collect($client->getJson('/api/v1/supplier-portal/compliance/documents')->assertOk()->json('data'))->pluck('id')->all())->toBe([(string) $document->id]);
    $client->postJson('/api/v1/supplier-portal/compliance/overrides', ['supplier_id' => $foreignSupplier->id, 'scope' => 'BOTH', 'reason' => 'Not mine', 'expires_at' => '2028-03-12T12:00:00Z'])->assertUnprocessable()->assertJsonValidationErrors('supplier_id');

    $foreignClient = sqAct($foreignAdmin, $foreign);
    expect(collect($foreignClient->getJson('/api/v1/supplier-portal/compliance/documents')->assertOk()->json('data'))->pluck('id')->all())->toBe([(string) $foreignDocument->id]);
});

test('documents are listed with their verification status and filtered by status, supplier, criticality and expiry', function (): void {
    $blocking = sqRequirement($this->tenant, 'DURC');
    $warning = sqRequirement($this->tenant, 'ISO_9001', ['criticality' => 'WARNING', 'sort_order' => 20]);
    $first = sqSupplier($this->tenant);
    $second = sqSupplier($this->tenant);

    $approved = sqDocument($this->tenant, $first, $blocking, 'accepted', '2028-03-25');
    $pending = sqDocument($this->tenant, $first, $warning, 'submitted', null);
    $rejected = sqDocument($this->tenant, $second, $blocking, 'rejected', null);
    $expiredStored = sqDocument($this->tenant, $second, $warning, 'expired', '2028-02-01');
    $expiredByDate = sqDocument($this->tenant, $second, $warning, 'accepted', '2028-03-01');
    $client = sqAct($this->quality, $this->tenant);

    $ids = static fn (string $query): array => collect($client->getJson('/api/v1/supplier-portal/compliance/documents'.$query)->assertOk()->json('data'))->pluck('id')->sort()->values()->all();
    $sorted = static fn (array $documents): array => collect($documents)->map(fn ($document) => (string) $document->id)->sort()->values()->all();

    expect($ids('?verification_status=APPROVED'))->toBe($sorted([$approved]))
        ->and($ids('?verification_status=PENDING_REVIEW'))->toBe($sorted([$pending]))
        ->and($ids('?verification_status=REJECTED'))->toBe($sorted([$rejected]))
        ->and($ids('?verification_status=EXPIRED'))->toBe($sorted([$expiredStored, $expiredByDate]))
        ->and($ids('?supplier_id='.$second->id))->toBe($sorted([$rejected, $expiredStored, $expiredByDate]))
        ->and($ids('?criticality=WARNING&supplier_id='.$first->id))->toBe($sorted([$pending]))
        ->and($ids('?expiring_within_days=30'))->toBe($sorted([$approved, $expiredByDate]));

    $client->getJson('/api/v1/supplier-portal/compliance/documents?verification_status=NOPE')->assertUnprocessable();
    $row = collect($client->getJson('/api/v1/supplier-portal/compliance/documents?verification_status=EXPIRED&supplier_id='.$second->id)->json('data'))->firstWhere('id', (string) $expiredByDate->id);
    expect($row['verification_status'])->toBe('EXPIRED')->and($row['criticality'])->toBe('WARNING')->and($row['days_to_expiry'])->toBe(-9);
});

test('the suppliers list shows the blocked ones and filters them', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC');
    $compliant = sqSupplier($this->tenant);
    $blocked = sqSupplier($this->tenant);
    sqOnboarding($this->tenant, $compliant);
    sqOnboarding($this->tenant, $blocked);
    sqDocument($this->tenant, $compliant, $requirement, 'accepted', '2028-12-31');
    $client = sqAct($this->buyer, $this->tenant);

    $all = $client->getJson('/api/v1/supplier-portal/compliance/suppliers')->assertOk()->json();
    expect($all['meta']['total'])->toBe(2);

    $onlyBlocked = $client->getJson('/api/v1/supplier-portal/compliance/suppliers?blocked=1')->assertOk()->json('data');
    $onlyCompliant = $client->getJson('/api/v1/supplier-portal/compliance/suppliers?blocked=0')->assertOk()->json('data');

    expect(collect($onlyBlocked)->pluck('supplier_id')->all())->toBe([(string) $blocked->id])
        ->and($onlyBlocked[0]['blocking_issues'][0]['code'])->toBe('DURC')
        ->and(collect($onlyCompliant)->pluck('supplier_id')->all())->toBe([(string) $compliant->id])
        ->and($onlyCompliant[0]['completeness_percent'])->toBe('100.00');
});

test('a document is uploaded, hashed, previewed inline and kept in the history after a replacement', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC');
    $supplier = sqSupplier($this->tenant);
    $client = sqAct($this->buyer, $this->tenant);

    $file = UploadedFile::fake()->create('durc.pdf', 40, 'application/pdf');
    $first = $client->post('/api/v1/supplier-portal/documents', ['supplier_id' => $supplier->id, 'requirement_id' => $requirement->id, 'issued_at' => '2028-03-01', 'file' => $file], ['Accept' => 'application/json'])->assertCreated()->json('data');
    expect($first['verification_status'])->toBe('PENDING_REVIEW')->and($first['has_file'])->toBeTrue();

    $stored = app(TenantContext::class)->runWithTenant($this->tenant, fn () => SupplierDocumentSubmission::query()->findOrFail($first['id']));
    expect($stored->file_sha256)->toBe(hash_file('sha256', $file->getRealPath()))->and($stored->file_path)->toStartWith("supplier-portal/{$this->tenant->id}/{$supplier->id}");

    $client->get("/api/v1/supplier-portal/documents/{$first['id']}/preview")->assertOk()
        ->assertHeader('X-Content-Type-Options', 'nosniff')
        ->assertHeader('Content-Type', 'application/pdf');
    expect($client->get("/api/v1/supplier-portal/documents/{$first['id']}/preview")->headers->get('Content-Disposition'))->toStartWith('inline');

    $this->travel(1)->second();
    $second = $client->post('/api/v1/supplier-portal/documents', ['supplier_id' => $supplier->id, 'requirement_id' => $requirement->id, 'issued_at' => '2028-03-05', 'file' => UploadedFile::fake()->create('durc2.pdf', 40, 'application/pdf')], ['Accept' => 'application/json'])->assertCreated()->json('data');

    $history = $client->getJson("/api/v1/supplier-portal/suppliers/{$supplier->id}/compliance/requirements/{$requirement->id}/history")->assertOk()->json('data');
    expect(collect($history)->pluck('id')->all())->toBe([$second['id'], $first['id']])
        ->and(collect($history)->pluck('verification_status')->all())->toBe(['PENDING_REVIEW', 'SUPERSEDED'])
        ->and($history[1]['superseded_by_id'])->toBe($second['id']);

    $client->getJson("/api/v1/supplier-portal/documents/{$second['id']}/download")->assertOk();
});

test('a document without a file has nothing to preview', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC');
    $supplier = sqSupplier($this->tenant);
    $document = sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);

    sqAct($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/documents/{$document->id}/preview")->assertNotFound();
});

test('a reviewer approves with notes, and rejects only with a reason; both keep the notes', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC', ['requires_expiry' => false, 'validity_days' => null]);
    $supplier = sqSupplier($this->tenant);
    $toApprove = sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);
    $client = sqAct($this->quality, $this->tenant);

    $client->postJson("/api/v1/supplier-portal/documents/{$toApprove->id}/accept", ['expires_at' => '2028-06-30', 'reviewer_notes' => 'Checked on the INPS site'])->assertOk()
        ->assertJsonPath('data.status', 'accepted')->assertJsonPath('data.verification_status', 'APPROVED')->assertJsonPath('data.reviewer_notes', 'Checked on the INPS site');

    $toReject = sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);
    $client->postJson("/api/v1/supplier-portal/documents/{$toReject->id}/reject", ['reviewer_notes' => 'No reason'])->assertUnprocessable()->assertJsonValidationErrors('reason');
    $client->postJson("/api/v1/supplier-portal/documents/{$toReject->id}/reject", ['reason' => 'Expired attachment', 'reviewer_notes' => 'Ask again'])->assertOk()
        ->assertJsonPath('data.verification_status', 'REJECTED')->assertJsonPath('data.rejection_reason', 'Expired attachment')->assertJsonPath('data.reviewer_notes', 'Ask again');
});

test('the catalogue lists the standard templates and whether the company has them', function (): void {
    $client = sqAct($this->buyer, $this->tenant);
    $before = $client->getJson('/api/v1/supplier-portal/compliance/catalogue')->assertOk()->json('data');

    expect($before)->toHaveCount(count(SupplierDocumentCatalogue::all()))->and(collect($before)->pluck('exists')->unique()->all())->toBe([false])
        ->and(collect($before)->firstWhere('code', 'DURC')['criticality'])->toBe('BLOCKING');

    $client->postJson('/api/v1/supplier-portal/document-requirements/seed-defaults')->assertOk()->assertJsonPath('created', count($before))->assertJsonPath('updated', 0);
    $after = $client->getJson('/api/v1/supplier-portal/compliance/catalogue')->assertOk()->json('data');

    expect(collect($after)->pluck('exists')->unique()->all())->toBe([true])->and(collect($after)->firstWhere('code', 'SOA')['requirement_id'])->not->toBeNull();
});

test('seeding fills the metadata of the older requirements and only aligns criticality when asked', function (): void {
    $legacy = sqRequirement($this->tenant, 'DURC', ['criticality' => 'WARNING', 'alert_days' => 30, 'alert_thresholds' => null, 'is_mandatory' => false]);
    $client = sqAct($this->buyer, $this->tenant);

    $client->postJson('/api/v1/supplier-portal/document-requirements/seed-defaults')->assertOk()->assertJsonPath('updated', 1);
    $legacy->refresh();
    expect($legacy->name_key)->toBe('SUPPLIER_QUALIFICATION.DOC.DURC.NAME')->and($legacy->legal_reference)->not->toBeNull()->and($legacy->alert_thresholds)->toBe([30, 15, 7])
        ->and($legacy->criticality)->toBe('WARNING')->and($legacy->is_mandatory)->toBeFalse();

    $client->postJson('/api/v1/supplier-portal/document-requirements/seed-defaults')->assertOk()->assertJsonPath('created', 0)->assertJsonPath('updated', 0);

    $client->postJson('/api/v1/supplier-portal/document-requirements/seed-defaults', ['apply_criticality' => true])->assertOk()->assertJsonPath('updated', 1);
    $legacy->refresh();
    expect($legacy->criticality)->toBe('BLOCKING')->and($legacy->is_mandatory)->toBeTrue();
});

test('the seeder fills every company, once', function (): void {
    $other = sqTenant('Seconda');

    $this->seed(SupplierPortalReferenceSeeder::class);
    $this->seed(SupplierPortalReferenceSeeder::class);

    foreach ([$this->tenant, $other] as $tenant) {
        $codes = DocumentRequirement::query()->withoutGlobalScopes()->where('tenant_id', $tenant->id)->pluck('code')->sort()->values()->all();
        $expected = SupplierDocumentCatalogue::codes();
        sort($expected);

        expect($codes)->toBe($expected);
    }
});

test('a requirement is defined with criticality, category, legal reference, authority and its own alert steps', function (): void {
    $category = app(TenantContext::class)->runWithTenant($this->tenant, fn () => SupplierCategory::factory()->create(['tenant_id' => $this->tenant->id]));
    $client = sqAct($this->buyer, $this->tenant);

    $created = $client->postJson('/api/v1/supplier-portal/document-requirements', [
        'code' => 'SOA_OG1', 'name' => 'SOA OG1', 'country' => 'IT', 'criticality' => 'BLOCKING', 'supplier_category_id' => $category->id,
        'legal_reference' => 'D.P.R. 207/2010', 'issuing_authority' => 'SOA body', 'alert_thresholds' => [90, 30, 7],
    ])->assertCreated()->json('data');

    expect($created['criticality'])->toBe('BLOCKING')->and($created['supplier_category_id'])->toBe((string) $category->id)->and($created['alert_thresholds'])->toBe([90, 30, 7])
        ->and($created['alert_days'])->toBe(90)->and($created['alert_steps'])->toBe([90, 30, 7, 0]);

    $client->putJson("/api/v1/supplier-portal/document-requirements/{$created['id']}", ['criticality' => 'WARNING', 'alert_thresholds' => [14]])->assertOk()
        ->assertJsonPath('data.criticality', 'WARNING')->assertJsonPath('data.alert_steps', [14, 0]);

    $client->postJson('/api/v1/supplier-portal/document-requirements', ['code' => 'BAD_ONE', 'name' => 'Bad', 'criticality' => 'FATAL'])->assertUnprocessable()->assertJsonValidationErrors('criticality');
    $client->postJson('/api/v1/supplier-portal/document-requirements', ['code' => 'BAD_TWO', 'name' => 'Bad', 'supplier_category_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors('supplier_category_id');
    $client->postJson('/api/v1/supplier-portal/document-requirements', ['code' => 'BAD_THREE', 'name' => 'Bad', 'alert_thresholds' => [30, 30]])->assertUnprocessable();
    $client->postJson('/api/v1/supplier-portal/document-requirements', ['code' => 'SOA_OG1', 'name' => 'Duplicate'])->assertUnprocessable()->assertJsonValidationErrors('code');

    $listed = collect($client->getJson('/api/v1/supplier-portal/document-requirements')->assertOk()->json('data'))->firstWhere('code', 'SOA_OG1');
    expect($listed['legal_reference'])->toBe('D.P.R. 207/2010')->and($listed['issuing_authority'])->toBe('SOA body');
});

test('only owners, administrators, procurement managers and members granted the permission grant an override', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC');
    $payload = ['supplier_id' => $supplier->id, 'scope' => 'PURCHASE_ORDER', 'reason' => 'Line stopped without it', 'expires_at' => '2028-03-14T12:00:00Z'];

    sqAct($this->buyer, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', $payload)->assertForbidden();
    sqAct($this->quality, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', $payload)->assertForbidden();

    $granted = sqMember($this->tenant, 'purchasing', ['supplier_portal.compliance_override']);
    sqAct($granted, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', $payload)->assertCreated()->assertJsonPath('data.is_active', true)->assertJsonPath('data.granted_by', (string) $granted->id);

    $manager = sqMember($this->tenant, 'procurement_manager');
    sqAct($manager, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', [...$payload, 'scope' => 'PAYMENT'])->assertCreated();
    sqAct($this->admin, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', [...$payload, 'scope' => 'BOTH'])->assertCreated();

    expect(ComplianceOverride::query()->withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(3);
});

test('an override request is validated: reason, scope, a future expiry within the allowed period', function (): void {
    $supplier = sqSupplier($this->tenant);
    $client = sqAct($this->admin, $this->tenant);
    $valid = ['supplier_id' => $supplier->id, 'scope' => 'BOTH', 'reason' => 'Emergency delivery', 'expires_at' => '2028-03-20T12:00:00Z'];

    $client->postJson('/api/v1/supplier-portal/compliance/overrides', [...$valid, 'reason' => ''])->assertUnprocessable()->assertJsonValidationErrors('reason');
    $client->postJson('/api/v1/supplier-portal/compliance/overrides', [...$valid, 'scope' => 'EVERYTHING'])->assertUnprocessable()->assertJsonValidationErrors('scope');
    $client->postJson('/api/v1/supplier-portal/compliance/overrides', [...$valid, 'expires_at' => null])->assertUnprocessable()->assertJsonValidationErrors('expires_at');

    $past = $client->postJson('/api/v1/supplier-portal/compliance/overrides', [...$valid, 'expires_at' => '2028-03-01T00:00:00Z'])->assertUnprocessable();
    expect($past->json('invalid_params.0.code'))->toBe('override_expiry_in_past');

    $tooFar = $client->postJson('/api/v1/supplier-portal/compliance/overrides', [...$valid, 'expires_at' => '2028-12-01T00:00:00Z'])->assertUnprocessable();
    expect($tooFar->json('invalid_params.0.code'))->toBe('override_expiry_too_far')->and($tooFar->json('invalid_params.0.params.days'))->toBe(90);
});

test('overrides are listed, filtered by supplier and activity, and revoked once', function (): void {
    $first = sqSupplier($this->tenant);
    $second = sqSupplier($this->tenant);
    $client = sqAct($this->admin, $this->tenant);
    $body = static fn (string $supplierId): array => ['supplier_id' => $supplierId, 'scope' => 'BOTH', 'reason' => 'Emergency delivery', 'expires_at' => '2028-03-20T12:00:00Z'];

    $one = $client->postJson('/api/v1/supplier-portal/compliance/overrides', $body((string) $first->id))->assertCreated()->json('data.id');
    $client->postJson('/api/v1/supplier-portal/compliance/overrides', $body((string) $second->id))->assertCreated();

    expect($client->getJson('/api/v1/supplier-portal/compliance/overrides')->json('data'))->toHaveCount(2)
        ->and($client->getJson('/api/v1/supplier-portal/compliance/overrides?supplier_id='.$first->id)->json('data'))->toHaveCount(1);

    sqAct($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/compliance/overrides/{$one}/revoke")->assertForbidden();

    $client = sqAct($this->admin, $this->tenant);
    $client->postJson("/api/v1/supplier-portal/compliance/overrides/{$one}/revoke", ['reason' => 'Document arrived'])->assertOk()
        ->assertJsonPath('data.is_active', false)->assertJsonPath('data.revoked_by', (string) $this->admin->id)->assertJsonPath('data.revoke_reason', 'Document arrived');
    $client->postJson("/api/v1/supplier-portal/compliance/overrides/{$one}/revoke")->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'override_already_revoked');

    expect($client->getJson('/api/v1/supplier-portal/compliance/overrides?active=1')->json('data'))->toHaveCount(1);

    $foreign = sqTenant('Terza');
    $foreignAdmin = sqMember($foreign, 'admin');
    sqAct($foreignAdmin, $foreign)->postJson("/api/v1/supplier-portal/compliance/overrides/{$one}/revoke")->assertNotFound();
});
