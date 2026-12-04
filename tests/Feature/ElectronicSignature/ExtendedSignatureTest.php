<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Modules\CRM\Models\Consent;
use Modules\CRM\Services\ConsentService;
use Modules\ElectronicSignature\DTOs\SignatureAppearance;
use Modules\ElectronicSignature\Enums\AuditEvent;
use Modules\ElectronicSignature\Models\SignatureAuditLog;
use Modules\ElectronicSignature\Models\SignatureRecipient;
use Modules\ElectronicSignature\Services\GraphometricEvidenceService;
use Modules\ElectronicSignature\Services\PdfSignatureService;
use Modules\ElectronicSignature\Services\PlatformSealService;

require_once __DIR__.'/ElectronicSignatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    esigSetUp($this);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function esigProvider(object $test, string $provider, string $jurisdiction, array $overrides = []): string
{
    return $test->postJson('/api/v1/signatures/providers', array_merge([
        'provider' => $provider, 'jurisdiction' => $jurisdiction, 'name' => ucfirst($provider), 'is_sandbox' => true, 'is_active' => true, 'is_default' => false,
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * @return list<array{x: int, y: int, pressure: float, t: int, stroke: int}>
 */
function esigPenStrokes(): array
{
    $points = [];

    foreach ([0, 1] as $stroke) {
        for ($i = 0; $i < 12; $i++) {
            $points[] = ['x' => 20 + $i * 12, 'y' => 30 + $stroke * 25 + ($i % 3) * 4, 'pressure' => 0.3 + ($i % 5) * 0.1, 't' => $stroke * 500 + $i * 25, 'stroke' => $stroke];
        }
    }

    return $points;
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function esigGraphometricPayload(array $overrides = []): array
{
    return array_merge([
        'strokes' => esigPenStrokes(),
        'canvas' => ['width' => 600, 'height' => 200],
        'device' => ['name' => 'Wacom STU-540', 'pressure_supported' => true],
        'consent_terms' => true,
        'consent_legal' => true,
        'identity' => ['id_document_type' => 'passport', 'id_document_number' => 'X1234567'],
    ], $overrides);
}

it('exposes the three new providers, the dual jurisdiction and the new authentication methods in the lookups', function (): void {
    $lookups = $this->getJson('/api/v1/signatures/lookups')->assertOk()->json('data');

    expect($lookups['providers'])->toContain('skribble', 'deepsign', 'aruba')
        ->and($lookups['jurisdictions'])->toContain('DUAL')
        ->and($lookups['auth_methods'])->toContain('video_id', 'graphometric_tablet')
        ->and($lookups['signable_types'])->toContain('gdpr_consent')
        ->and($lookups['sequential_only_providers'])->toContain('skribble', 'deepsign', 'aruba');
});

it('lists what each provider can issue, and a dual signature only where both frameworks are covered', function (): void {
    $capabilities = $this->getJson('/api/v1/signatures/lookups')->assertOk()->json('data.capabilities');

    expect($capabilities['skribble']['ZertES'])->toBe(['FES', 'FEA', 'FEQ'])
        ->and($capabilities['skribble']['eIDAS'])->toBe(['FES', 'FEA', 'FEQ'])
        ->and($capabilities['skribble']['DUAL'])->toBe(['FES', 'FEA', 'FEQ'])
        ->and($capabilities['deepsign']['DUAL'])->toBe(['FEA', 'FEQ'])
        ->and($capabilities['aruba']['eIDAS'])->toBe(['FEA', 'FEQ'])
        ->and($capabilities['aruba']['ZertES'])->toBe([])
        ->and($capabilities['aruba']['DUAL'])->toBe([])
        ->and($capabilities['namirial']['DUAL'])->toBe([])
        ->and($capabilities['swisscom']['DUAL'])->toBe(['FEA', 'FEQ'])
        ->and($capabilities['native']['DUAL'])->toBe(['FES', 'FEA']);
});

it('accepts the credentials of the new providers and refuses the ones that belong to another provider', function (): void {
    $this->postJson('/api/v1/signatures/providers', [
        'provider' => 'skribble', 'jurisdiction' => 'BOTH', 'name' => 'Skribble', 'is_sandbox' => false, 'is_active' => true, 'is_default' => false,
        'credentials' => ['username' => 'api-user', 'api_key' => 'skribble-secret-key'],
    ])->assertCreated();

    $this->postJson('/api/v1/signatures/providers', [
        'provider' => 'aruba', 'jurisdiction' => 'EU', 'name' => 'Aruba', 'is_sandbox' => false, 'is_active' => true, 'is_default' => false,
        'credentials' => ['client_id' => 'aruba-client', 'client_secret' => 'aruba-secret', 'signer_alias' => 'company-signer'],
    ])->assertCreated();

    $this->postJson('/api/v1/signatures/providers', [
        'provider' => 'skribble', 'jurisdiction' => 'BOTH', 'name' => 'Skribble wrong', 'is_sandbox' => false, 'is_active' => true, 'is_default' => false,
        'credentials' => ['client_secret' => 'belongs-to-another-provider'],
    ])->assertStatus(422);
});

it('signs with Skribble in the sandbox under ZertES at the qualified tier, one signer after the other', function (): void {
    $providerId = esigProvider($this, 'skribble', 'BOTH', ['is_default' => true]);
    $id = esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'phone' => '+41791234567', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'sms_otp'],
    ], ['required_level' => 'FEQ', 'jurisdiction' => 'ZertES', 'routing_mode' => 'sequential', 'provider_config_id' => $providerId])->assertCreated()->json('data.id');
    $token = esigTokens()['anna@example.com'];

    $code = $this->postJson("/api/v1/public/sign/{$token}/challenge")->assertOk()->json('data.sandbox_code');

    $this->postJson("/api/v1/public/sign/{$token}/sign", esigSignPayload(['otp' => '999999']))->assertClientError();
    $this->postJson("/api/v1/public/sign/{$token}/sign", esigSignPayload(['otp' => $code]))->assertOk();

    $envelope = $this->getJson("/api/v1/signatures/envelopes/{$id}")->assertOk()->json('data');

    expect($envelope['status'])->toBe('completed')
        ->and($envelope['provider'])->toBe('skribble')
        ->and($envelope['jurisdiction'])->toBe('ZertES');
});

it('refuses a parallel envelope for the providers that sign hashes one after the other', function (string $provider): void {
    $providerId = esigProvider($this, $provider, 'BOTH');

    esigCreate($this, null, ['required_level' => 'FEA', 'jurisdiction' => 'eIDAS', 'routing_mode' => 'parallel', 'provider_config_id' => $providerId, 'recipients' => [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'phone' => '+41791234567', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'sms_otp'],
    ]])->assertStatus(422)->assertJsonPath('code', 'parallel_not_supported_by_provider');
})->with(['skribble', 'deepsign', 'aruba']);

it('sends an envelope under both frameworks with the built-in engine and shows the dual legal notice to the signer', function (): void {
    $id = esigCreate($this, null, ['jurisdiction' => 'DUAL', 'required_level' => 'FES'])->assertCreated()->json('data.id');
    $token = esigTokens()['anna@example.com'];

    expect($this->getJson("/api/v1/signatures/envelopes/{$id}")->json('data.jurisdiction'))->toBe('DUAL');

    $portal = $this->getJson("/api/v1/public/sign/{$token}")->assertOk();

    expect((string) json_encode($portal->json('data')))->toContain('signatures.consent.legal.FES.DUAL');
});

it('refuses a dual signature with a provider that covers only one framework', function (): void {
    $aruba = esigProvider($this, 'aruba', 'EU');

    esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'phone' => '+41791234567', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'sms_otp'],
    ], ['required_level' => 'FEA', 'jurisdiction' => 'DUAL', 'routing_mode' => 'sequential', 'provider_config_id' => $aruba])
        ->assertStatus(422)->assertJsonPath('code', 'provider_cannot_issue_level');
});

it('validates a signed PDF uploaded to the validator endpoint', function (): void {
    $key = app(PlatformSealService::class)->generate('Supplier Signer');
    $appearance = new SignatureAppearance('Supplier', new DateTimeImmutable('2027-02-01 10:00:00', new DateTimeZone('UTC')), 'Test', 'Lugano', null, ['Signed']);
    $signed = app(PdfSignatureService::class)->signWithKey(esigPdf(), $appearance, $key['certificate'], $key['key']);

    $report = $this->postJson('/api/v1/signatures/validator', ['file' => UploadedFile::fake()->createWithContent('supplier.pdf', $signed)])
        ->assertOk()->json('data');

    expect($report['signature_format'])->toBe('PAdES')
        ->and($report['integrity_intact'])->toBeTrue()
        ->and($report['is_valid'])->toBeTrue()
        ->and($report['file_name'])->toBe('supplier.pdf')
        ->and($report['signers'][0]['subject_dn'])->toContain('Supplier Signer')
        ->and(array_keys($report['jurisdiction_compliance']))->toBe(['eidas', 'zertes']);

    $tampered = $signed;
    $tampered[10] = $tampered[10] === 'A' ? 'B' : 'A';

    $this->postJson('/api/v1/signatures/validator', ['file' => UploadedFile::fake()->createWithContent('supplier.pdf', $tampered)])
        ->assertOk()->assertJsonPath('data.integrity_intact', false)->assertJsonPath('data.is_valid', false);
});

it('refuses files the validator does not take and callers that are not signed in', function (): void {
    $this->postJson('/api/v1/signatures/validator', ['file' => UploadedFile::fake()->createWithContent('notes.docx', 'x')])->assertStatus(422);
    $this->postJson('/api/v1/signatures/validator', [])->assertStatus(422);

    $this->refreshApplication();

    $this->withHeader('X-Tenant-Id', (string) $this->tenant->id)->postJson('/api/v1/signatures/validator', ['file' => UploadedFile::fake()->createWithContent('a.pdf', 'x')])->assertUnauthorized();
});

it('lets every member read the trusted lists but keeps the refresh to the administrators', function (string $role, int $read, int $sync): void {
    treasuryActor($this, $role);
    config(['electronic_signature.trust_lists.zertes_tsl.url' => null, 'electronic_signature.trust_lists.eu_lotl.url' => null]);

    $this->getJson('/api/v1/signatures/trust-lists')->assertStatus($read);
    $this->postJson('/api/v1/signatures/trust-lists/sync')->assertStatus($sync);
})->with([
    'owner' => ['owner', 200, 200],
    'accountant' => ['accountant', 200, 403],
    'plain member' => ['member', 200, 403],
]);

it('refreshes a trusted list on request and returns the state of every source', function (): void {
    $anchor = app(PlatformSealService::class)->generate('Swiss QTSP');
    $der = trim((string) preg_replace('/-----[A-Z ]+-----|\s+/', '', $anchor['certificate']));
    config(['electronic_signature.trust_lists.zertes_tsl.url' => 'https://tsl.example.test/ch.xml', 'electronic_signature.trust_lists.eu_lotl.url' => null]);
    Http::fake(['tsl.example.test/*' => Http::response('<?xml version="1.0"?><TrustServiceStatusList xmlns="http://uri.etsi.org/02231/v2#"><SchemeInformation><SchemeTerritory>CH</SchemeTerritory></SchemeInformation><TrustServiceProviderList><TrustServiceProvider><TSPServices><TSPService><ServiceInformation><ServiceTypeIdentifier>http://uri.etsi.org/TrstSvc/Svctype/CA/QC</ServiceTypeIdentifier><ServiceName><Name xml:lang="en">Swiss QTSP</Name></ServiceName><ServiceDigitalIdentity><DigitalId><X509Certificate>'.$der.'</X509Certificate></DigitalId></ServiceDigitalIdentity><ServiceStatus>http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted</ServiceStatus></ServiceInformation></TSPService></TSPServices></TrustServiceProvider></TrustServiceProviderList></TrustServiceStatusList>')]);

    $state = $this->postJson('/api/v1/signatures/trust-lists/sync', ['source' => 'zertes_tsl'])->assertOk()->json('data');

    expect($state[1]['source'])->toBe('zertes_tsl')
        ->and($state[1]['anchors_count'])->toBe(1)
        ->and($state[1]['synced_at'])->not->toBeNull();

    $this->postJson('/api/v1/signatures/trust-lists/sync', ['source' => 'eu_lotl'])->assertStatus(422)->assertJsonPath('code', 'trust_list_not_configured');
    $this->postJson('/api/v1/signatures/trust-lists/sync', ['source' => 'elsewhere'])->assertStatus(422);
});

it('records a signature written on a tablet: seals the pen vectors, signs the document and writes the audit event', function (): void {
    $id = esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'graphometric_tablet'],
    ], ['required_level' => 'FEA', 'jurisdiction' => 'eIDAS', 'routing_mode' => 'sequential'])->assertCreated()->json('data.id');
    $recipientId = $this->getJson("/api/v1/signatures/envelopes/{$id}")->json('data.recipients.0.id');

    $response = $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$recipientId}/graphometric", esigGraphometricPayload())->assertOk();

    expect($response->json('data.envelope_status'))->toBe('completed')
        ->and($response->json('data.features.points'))->toBe(24)
        ->and($response->json('data.features.strokes'))->toBe(2);

    $stored = (string) DB::table('signature_recipients')->where('id', $recipientId)->value('biometric_payload');
    $recipient = SignatureRecipient::query()->findOrFail($recipientId);

    expect($stored)->toStartWith('v1.')->not->toContain('pressure')
        ->and($recipient->biometric_document_sha256)->toHaveLength(64)
        ->and($recipient->biometric_captured_at)->not->toBeNull()
        ->and($this->getJson("/api/v1/signatures/envelopes/{$id}")->getContent())->not->toContain('biometric_payload')->not->toContain($stored)
        ->and(SignatureAuditLog::query()->where('envelope_id', $id)->where('event', AuditEvent::GraphometricCaptured->value)->count())->toBe(1);
});

it('lets a forensic examiner open the sealed vectors of a recorded signature', function (): void {
    $id = esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'graphometric_tablet'],
    ], ['required_level' => 'FEA', 'jurisdiction' => 'eIDAS', 'routing_mode' => 'sequential'])->assertCreated()->json('data.id');
    $recipientId = $this->getJson("/api/v1/signatures/envelopes/{$id}")->json('data.recipients.0.id');
    $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$recipientId}/graphometric", esigGraphometricPayload())->assertOk();

    $opened = treasuryInTenant($this->tenant, fn (): array => app(GraphometricEvidenceService::class)->open(SignatureRecipient::query()->findOrFail($recipientId)));

    expect($opened['strokes'])->toHaveCount(24)
        ->and($opened['canvas'])->toBe(['width' => 600, 'height' => 200])
        ->and($opened['device']['name'])->toBe('Wacom STU-540');
});

it('refuses a graphometric capture that is too short, unconsented, or for a signer who does not sign on a tablet', function (): void {
    $id = esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'graphometric_tablet'],
        ['full_name' => 'Bruno Bianchi', 'email' => 'bruno@example.com', 'phone' => '+41791234568', 'role' => 'SIGNER', 'signing_order' => 2, 'auth_method' => 'sms_otp'],
    ], ['required_level' => 'FEA', 'jurisdiction' => 'eIDAS', 'routing_mode' => 'sequential'])->assertCreated()->json('data.id');
    $recipients = $this->getJson("/api/v1/signatures/envelopes/{$id}")->json('data.recipients');
    $tablet = $recipients[0]['id'];
    $sms = $recipients[1]['id'];

    $short = array_slice(esigPenStrokes(), 0, 9);
    $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$tablet}/graphometric", esigGraphometricPayload(['strokes' => array_map(static fn (array $point): array => array_merge($point, ['t' => 0]), $short)]))
        ->assertStatus(422)->assertJsonPath('code', 'graphometric_too_short');

    $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$tablet}/graphometric", esigGraphometricPayload(['consent_legal' => false]))->assertStatus(422);
    $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$tablet}/graphometric", esigGraphometricPayload(['strokes' => array_slice(esigPenStrokes(), 0, 3)]))->assertStatus(422);
    $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$sms}/graphometric", esigGraphometricPayload())->assertStatus(422)->assertJsonPath('code', 'graphometric_not_required');

    expect(SignatureRecipient::query()->findOrFail($tablet)->biometric_payload)->toBeNull();
});

it('keeps the graphometric signature to the built-in engine', function (): void {
    $providerId = esigProvider($this, 'skribble', 'BOTH');

    esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'graphometric_tablet'],
    ], ['required_level' => 'FEA', 'jurisdiction' => 'eIDAS', 'routing_mode' => 'sequential', 'provider_config_id' => $providerId])
        ->assertStatus(422)->assertJsonPath('code', 'graphometric_requires_native');
});

it('does not let another company record a signature on tablet or read the envelope', function (): void {
    $id = esigCreate($this, [
        ['full_name' => 'Anna Rossi', 'email' => 'anna@example.com', 'role' => 'SIGNER', 'signing_order' => 1, 'auth_method' => 'graphometric_tablet'],
    ], ['required_level' => 'FEA', 'jurisdiction' => 'eIDAS', 'routing_mode' => 'sequential'])->assertCreated()->json('data.id');
    $recipientId = $this->getJson("/api/v1/signatures/envelopes/{$id}")->json('data.recipients.0.id');

    treasuryActor($this, 'owner', $this->otherTenant);

    $this->postJson("/api/v1/signatures/envelopes/{$id}/recipients/{$recipientId}/graphometric", esigGraphometricPayload())->assertNotFound();
});

it('sends a GDPR consent for signature and appends a granted record when the contact signs', function (): void {
    $contact = treasuryInTenant($this->tenant, fn (): Contact => Contact::create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Cliente Consenso Sagl']));
    $consent = treasuryInTenant($this->tenant, fn (): Consent => app(ConsentService::class)->record((string) $this->tenant->id, [
        'contact_id' => $contact->id, 'channel' => 'email', 'purpose' => 'marketing', 'status' => Consent::Withdrawn, 'source' => 'in_person',
    ], null));

    $id = esigCreate($this, null, ['signable_type' => 'gdpr_consent', 'signable_id' => $consent->id, 'file' => null, 'jurisdiction' => 'ZertES', 'required_level' => 'FES'])
        ->assertCreated()->json('data.id');
    $token = esigTokens()['anna@example.com'];

    $this->postJson("/api/v1/public/sign/{$token}/sign", esigSignPayload())->assertOk();

    $latest = treasuryInTenant($this->tenant, fn (): Consent => Consent::query()->where('contact_id', $contact->id)->where('status', Consent::Granted)->firstOrFail());

    expect($this->getJson("/api/v1/signatures/envelopes/{$id}")->json('data.status'))->toBe('completed')
        ->and($latest->channel)->toBe('email')
        ->and($latest->purpose)->toBe('marketing')
        ->and((string) $latest->evidence)->toContain('esignature:')->toContain('sha256:');
});
