<?php

declare(strict_types=1);

use App\Contracts\Security\HostResolver;
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\InvoiceSdiMetadata;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Storage;
use Modules\DigitalPreservation\Domain\Exceptions\PreservationImmutableException;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationAuditLog;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationProcedureDossier;
use Modules\DigitalPreservation\Infrastructure\Services\MerkleTreeHasher;
use Tests\Support\StaticHostResolver;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

const GB = '/api/v1/preservation';

function gbInvoice(Tenant $tenant, string $number, string $date = '2027-03-15'): void
{
    $contact = Contact::create(['tenant_id' => $tenant->id, 'type' => 'customer', 'company_name' => 'Cliente Gamma '.$number, 'vat_number' => '09876543210']);
    $invoice = new Invoice(['contact_id' => $contact->id, 'invoice_type' => 'standard', 'invoice_number' => $number, 'date' => $date, 'due_date' => '2027-04-15', 'currency' => 'EUR', 'total_net' => 1000, 'total_tax' => 220, 'total_gross' => 1220, 'total_paid' => 0, 'payment_status' => 'unpaid']);
    $invoice->tenant_id = $tenant->id;
    $invoice->save();
    InvoiceSdiMetadata::create(['invoice_id' => $invoice->id, 'transmission_format' => 'FPR12', 'file_name' => "IT00811720580_{$number}.xml", 'xml_content' => "<fattura>{$number}</fattura>", 'sdi_identifier' => '9876543210']);
}

/**
 * @return array<string, mixed>
 */
function gbBatch(string $jurisdiction, string $from = '2027-03-01', string $to = '2027-06-30'): array
{
    return test()->postJson(GB.'/batches', ['document_category' => 'active_invoices', 'period_from' => $from, 'period_to' => $to, 'jurisdiction' => $jurisdiction])->assertCreated()->json('data');
}

/**
 * @return array<string, string>
 */
function gbDossierPayload(): array
{
    return [
        'title' => 'Verfahrensdokumentation 2027', 'organisation_description' => 'Finance department owns the archive.', 'responsibilities' => 'CFO approves, IT operates.',
        'process_description' => 'Monthly batches are sealed and time-stamped.', 'technical_description' => 'WORM vault, SHA-256, RFC 3161.',
        'security_measures' => 'Role based access, hash chained audit log.', 'periodic_check_policy' => 'Yearly availability, readability and integrity checks.', 'valid_from' => '2027-01-01',
    ];
}

function gbApproveDossier(): string
{
    $id = test()->postJson(GB.'/gebuev/dossiers', gbDossierPayload())->assertCreated()->json('data.id');
    test()->postJson(GB."/gebuev/dossiers/{$id}/approve")->assertOk()->assertJsonPath('data.status', 'approved');

    return $id;
}

beforeEach(function (): void {
    Storage::fake('local');
    Storage::fake('preservation_worm');
    config(['filesystems.private_disk' => 'local', 'digital_preservation.pdfa_driver' => 'simulated']);
    app()->instance(HostResolver::class, new StaticHostResolver);
    $this->tenant = complianceTenant();
    $this->admin = actingAsMember($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('a Swiss batch cannot be sealed without an approved procedure dossier and the dossier becomes immutable once approved', function (): void {
    gbInvoice($this->tenant, 'FT-1');
    $batch = gbBatch('CH');

    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertUnprocessable();
    expect(PreservationBatch::findOrFail($batch['id'])->status->value)->toBe('draft');

    $first = gbApproveDossier();
    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertOk()->assertJsonPath('data.status', 'timestamped');

    $second = $this->postJson(GB.'/gebuev/dossiers', ['title' => 'Revision'] + gbDossierPayload())->assertCreated()->json('data');
    expect($second['version'])->toBe(2)->and($second['status'])->toBe('draft');
    $this->postJson(GB."/gebuev/dossiers/{$second['id']}/approve")->assertOk();

    $list = $this->getJson(GB.'/gebuev/dossiers')->assertOk()->json('data');
    expect($list['active']['version'])->toBe(2)->and(collect($list['versions'])->firstWhere('id', $first)['status'])->toBe('superseded');
    $this->postJson(GB."/gebuev/dossiers/{$second['id']}/approve")->assertUnprocessable();

    $approved = PreservationProcedureDossier::findOrFail($second['id']);
    expect(fn () => $approved->update(['title' => 'Tampered']))->toThrow(LogicException::class);
    expect(fn () => $approved->delete())->toThrow(LogicException::class);
    $this->postJson(GB.'/gebuev/dossiers', ['valid_from' => 'not a date'])->assertUnprocessable();
});

test('the retention is ten years from the end of the business year for CH and unchanged for IT', function (): void {
    gbInvoice($this->tenant, 'FT-1');

    $ch = gbBatch('CH');
    expect($ch['retention_until'])->toBe('2037-12-31');
});

test('an Italian-only batch keeps the AgID retention and is outside the Swiss rule set', function (): void {
    gbInvoice($this->tenant, 'FT-1');
    $it = gbBatch('IT');
    expect($it['retention_until'])->toBe('2037-06-30');

    $this->postJson(GB."/batches/{$it['id']}/seal")->assertOk();
    $this->postJson(GB."/batches/{$it['id']}/periodic-checks")->assertUnprocessable();
    $this->getJson(GB."/batches/{$it['id']}/integrity-audit-report")->assertUnprocessable();
    $this->getJson(GB."/batches/{$it['id']}/gebuev-manifest")->assertUnprocessable();
});

test('periodic checks, the integrity audit report and the manifest reflect the real state of a Swiss batch', function (): void {
    gbInvoice($this->tenant, 'FT-1');
    gbInvoice($this->tenant, 'FT-2');
    gbApproveDossier();
    $batch = gbBatch('DUAL');
    $this->postJson(GB."/batches/{$batch['id']}/periodic-checks")->assertUnprocessable();
    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertOk();

    $beforeChecks = $this->getJson(GB."/batches/{$batch['id']}/integrity-audit-report")->assertOk()->json('data');
    expect($beforeChecks['compliant'])->toBeFalse()->and($beforeChecks['periodic_checks']['ok'])->toBeFalse()->and($beforeChecks['periodic_checks']['availability']['due'])->toBeTrue()
        ->and($beforeChecks['retention']['ok'])->toBeTrue()->and($beforeChecks['procedure_documentation']['ok'])->toBeTrue()->and($beforeChecks['verification']['ok'])->toBeTrue();

    $checks = $this->postJson(GB."/batches/{$batch['id']}/periodic-checks")->assertCreated()->json('data');
    expect(collect($checks)->pluck('check_type')->all())->toBe(['availability', 'readability', 'integrity'])->and(collect($checks)->every(fn (array $c): bool => $c['passed'] === true))->toBeTrue();

    $report = $this->getJson(GB."/batches/{$batch['id']}/integrity-audit-report")->assertOk()->json('data');
    expect($report['compliant'])->toBeTrue()->and($report['periodic_checks']['integrity']['last_passed'])->toBeTrue()->and($report['manifest_sha256'])->toMatch('/^[0-9a-f]{64}$/');
    expect($this->getJson(GB."/batches/{$batch['id']}/periodic-checks")->assertOk()->json('data'))->toHaveCount(3);

    $manifest = $this->getJson(GB."/batches/{$batch['id']}/gebuev-manifest")->assertOk()->json('data');
    expect($manifest)->toMatchArray(['framework' => 'GeBüV/Olico', 'retention_years' => 10, 'item_count' => 2])
        ->and($manifest['records'])->toHaveCount(2)->and($manifest['procedure_documentation']['version'])->toBe(1)
        ->and($manifest['integrity']['merkle_root_sha256'])->toBe(PreservationBatch::findOrFail($batch['id'])->merkle_root_sha256);

    // A corrupted file fails the integrity check and the report.
    $item = PreservationBatchItem::query()->where('preservation_batch_id', $batch['id'])->orderBy('sequence')->firstOrFail();
    Storage::disk('preservation_worm')->put($item->archive_path, 'bit rot');
    $failed = collect($this->postJson(GB."/batches/{$batch['id']}/periodic-checks")->assertCreated()->json('data'))->keyBy('check_type');
    expect($failed['integrity']['passed'])->toBeFalse()->and($failed['integrity']['files_failed'])->toBe(1)->and($failed['availability']['passed'])->toBeTrue();
    expect($this->getJson(GB."/batches/{$batch['id']}/integrity-audit-report")->json('data.compliant'))->toBeFalse();

    // A missing file fails availability.
    Storage::disk('preservation_worm')->delete($item->archive_path);
    $missing = collect($this->postJson(GB."/batches/{$batch['id']}/periodic-checks")->json('data'))->keyBy('check_type');
    expect($missing['availability']['passed'])->toBeFalse();
});

test('a Merkle inclusion proof verifies for every document and the exhibition package carries the proofs and the Swiss manifest', function (): void {
    foreach (['FT-1', 'FT-2', 'FT-3'] as $number) {
        gbInvoice($this->tenant, $number);
    }

    $batch = gbBatch('DUAL');
    $this->getJson(GB.'/items?per_page=50')->assertOk();
    $firstItem = PreservationBatchItem::query()->where('preservation_batch_id', $batch['id'])->firstOrFail();
    $this->getJson(GB."/items/{$firstItem->id}/merkle-proof")->assertUnprocessable();

    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertOk();
    $root = PreservationBatch::findOrFail($batch['id'])->merkle_root_sha256;
    $hasher = app(MerkleTreeHasher::class);

    foreach (PreservationBatchItem::query()->where('preservation_batch_id', $batch['id'])->orderBy('sequence')->get() as $item) {
        $proof = $this->getJson(GB."/items/{$item->id}/merkle-proof")->assertOk()->json('data');
        expect($proof)->toMatchArray(['verified' => true, 'leaf_count' => 3, 'root_sha256' => $root, 'leaf_sha256' => $item->sha256_hash])
            ->and($hasher->verifyProof($item->sha256_hash, $proof['proof'], $root))->toBeTrue()
            ->and($hasher->verifyProof(str_repeat('a', 64), $proof['proof'], $root))->toBeFalse();
    }

    expect(PreservationAuditLog::query()->where('action', 'merkle_proof_issued')->count())->toBe(3);

    $zipPath = tempnam(sys_get_temp_dir(), 'gbpdd');
    file_put_contents($zipPath, $this->get(GB."/batches/{$batch['id']}/export-pdd")->assertOk()->streamedContent());
    $zip = new ZipArchive;
    expect($zip->open($zipPath))->toBeTrue();
    $proofs = json_decode((string) $zip->getFromName('merkle_proofs.json'), true);
    expect($proofs['root_sha256'])->toBe($root)->and($proofs['proofs'])->toHaveCount(3)->and(collect($proofs['proofs'])->every(fn (array $p): bool => $p['verified']))->toBeTrue()
        ->and(json_decode((string) $zip->getFromName('GeBueV_manifest.json'), true)['framework'])->toBe('GeBüV/Olico');
    $zip->close();
    @unlink($zipPath);

    $itemZipPath = tempnam(sys_get_temp_dir(), 'gbitem');
    file_put_contents($itemZipPath, $this->get(GB."/items/{$firstItem->id}/export-pdd")->assertOk()->streamedContent());
    $zip = new ZipArchive;
    $zip->open($itemZipPath);
    expect(json_decode((string) $zip->getFromName('merkle_proofs.json'), true)['proofs'])->toHaveCount(1);
    $zip->close();
    @unlink($itemZipPath);
});

test('mass updates and deletes of the evidence are refused and the verification command detects raw SQL tampering', function (): void {
    gbInvoice($this->tenant, 'FT-1');
    gbInvoice($this->tenant, 'FT-2');
    gbApproveDossier();
    $batch = gbBatch('CH');
    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertOk();

    expect(fn () => PreservationBatch::query()->where('id', $batch['id'])->update(['merkle_root_sha256' => str_repeat('0', 64)]))->toThrow(PreservationImmutableException::class);
    expect(fn () => PreservationBatch::query()->whereKey($batch['id'])->update(['retention_until' => '2020-01-01']))->toThrow(PreservationImmutableException::class);
    expect(fn () => PreservationBatch::query()->delete())->toThrow(PreservationImmutableException::class);
    expect(fn () => PreservationBatchItem::query()->update(['sha256_hash' => str_repeat('1', 64)]))->toThrow(PreservationImmutableException::class);
    expect(fn () => PreservationAuditLog::query()->update(['action' => 'forged']))->toThrow(PreservationImmutableException::class);
    expect(fn () => PreservationAuditLog::query()->delete())->toThrow(PreservationImmutableException::class);
    // Lifecycle columns stay writable in bulk, and the model path is untouched.
    expect(PreservationBatch::query()->whereKey($batch['id'])->update(['status' => 'dispatched']))->toBe(1);

    expect(Artisan::call('fatturafacile:preservation:verify-immutability', ['--tenant' => $this->tenant->id]))->toBe(0);

    DB::table('preservation_batches')->where('id', $batch['id'])->update(['retention_until' => '2020-01-01']);
    expect(Artisan::call('fatturafacile:preservation:verify-immutability', ['--tenant' => $this->tenant->id]))->toBe(1)
        ->and(Artisan::output())->toContain('evidence_hash_mismatch');
});

test('the Swiss conservator adapter sends the GeBüV manifest and refuses an Italian-only batch', function (): void {
    gbInvoice($this->tenant, 'FT-1');
    gbApproveDossier();
    config(['digital_preservation.swiss.conservator_base_url' => 'https://conservator.example.ch/api']);
    $this->putJson(GB.'/configuration', [
        'jurisdiction' => 'CH', 'provider' => 'swiss_conservator', 'credentials' => ['api_key' => 'test-key'], 'auto_seal_frequency' => 'monthly', 'default_retention_years' => 10, 'is_active' => true,
    ])->assertOk();

    Http::fake(['conservator.example.ch/*' => Http::response(['depositId' => 'CH-77', 'confirmed' => true], 201)]);

    $batch = gbBatch('CH');
    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertOk();
    $dispatched = $this->postJson(GB."/batches/{$batch['id']}/dispatch")->assertOk()->json('data');
    expect($dispatched['status'])->toBe('confirmed')->and($dispatched['external_conservator_id'])->toBe('CH-77');

    Http::assertSent(function ($request): bool {
        $body = $request->data();

        return str_ends_with($request->url(), '/deposits') && $request->hasHeader('Authorization', 'Bearer test-key')
            && ($body['gebuevManifest']['framework'] ?? null) === 'GeBüV/Olico' && ($body['hashAlgorithm'] ?? null) === 'SHA-256';
    });

    gbInvoice($this->tenant, 'FT-9', '2027-09-10');
    $italian = gbBatch('IT', '2027-09-01', '2027-09-30');
    $this->postJson(GB."/batches/{$italian['id']}/seal")->assertOk();
    $this->postJson(GB."/batches/{$italian['id']}/dispatch")->assertStatus(502);
});

test('another tenant cannot read or run anything on a Swiss batch', function (): void {
    gbInvoice($this->tenant, 'FT-1');
    gbApproveDossier();
    $batch = gbBatch('CH');
    $this->postJson(GB."/batches/{$batch['id']}/seal")->assertOk();
    $item = PreservationBatchItem::query()->where('preservation_batch_id', $batch['id'])->firstOrFail();
    $dossier = PreservationProcedureDossier::query()->firstOrFail();

    app(TenantContext::class)->clear();
    $other = complianceTenant('Beta');
    actingAsMember($other);

    foreach ([
        ['get', GB."/batches/{$batch['id']}/integrity-audit-report"],
        ['get', GB."/batches/{$batch['id']}/gebuev-manifest"],
        ['get', GB."/batches/{$batch['id']}/periodic-checks"],
        ['post', GB."/batches/{$batch['id']}/periodic-checks"],
        ['get', GB."/items/{$item->id}/merkle-proof"],
        ['post', GB."/gebuev/dossiers/{$dossier->id}/approve"],
    ] as [$method, $url]) {
        expect($this->{$method.'Json'}($url)->getStatusCode())->toBeIn([403, 404]);
    }

    expect($this->getJson(GB.'/gebuev/dossiers')->assertOk()->json('data.active'))->toBeNull();
});
