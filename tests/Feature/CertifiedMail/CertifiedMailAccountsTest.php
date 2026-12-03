<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Storage;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Application\Services\ConnectorRegistry;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ConnectionStatus;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;

require_once __DIR__.'/CertifiedMailSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    cmSetUp($this);
});

test('a PEC mailbox is created from a provider preset and its secrets are never returned', function (): void {
    $data = $this->postJson(CM_API.'/accounts', ['name' => 'PEC Aruba', 'preset' => 'aruba', 'address' => 'Studio.Rossi@pec.example.it', 'username' => 'studio', 'password' => 'secret-pass'])
        ->assertCreated()->json('data');

    expect($data['provider_type'])->toBe('pec_it')->and($data['jurisdiction'])->toBe('IT')->and($data['address'])->toBe('studio.rossi@pec.example.it')
        ->and($data['imap_host'])->toBe('imaps.pec.aruba.it')->and($data['imap_port'])->toBe(993)->and($data['smtp_port'])->toBe(465)
        ->and($data['has_password'])->toBeTrue()->and($data['connection_status'])->toBe('never')->and($data)->not->toHaveKey('password');

    $stored = CertifiedMailAccount::query()->findOrFail($data['id']);
    expect($stored->getRawOriginal('password'))->not->toBe('secret-pass')->and($stored->password)->toBe('secret-pass');
});

test('a Swiss IncaMail mailbox keeps its API credentials, compliance flags and organization certificate subject', function (): void {
    $key = openssl_pkey_new(['private_key_bits' => 2048]);
    $csr = openssl_csr_new(['commonName' => 'Studio Rossi AG', 'organizationName' => 'Studio Rossi'], $key);
    $certificate = openssl_csr_sign($csr, null, $key, 365);
    openssl_x509_export($certificate, $pem);

    $data = $this->postJson(CM_API.'/accounts', [
        'name' => 'IncaMail', 'preset' => 'incamail', 'address' => 'studio@incamail.example.ch', 'api_base_url' => 'https://api.example-platform.ch/v1', 'api_key' => 'key-123',
        'compliance_flags' => ['zertes' => true, 'oel_lp' => true, 'schkg' => true], 'organization_certificate' => $pem,
    ])->assertCreated()->json('data');

    expect($data['provider_type'])->toBe('incamail_ch')->and($data['jurisdiction'])->toBe('CH')->and($data['has_api_key'])->toBeTrue()
        ->and($data['compliance_flags'])->toBe(['zertes' => true, 'oel_lp' => true, 'schkg' => true, 'lp' => false])
        ->and($data['organization_certificate_subject'])->toContain('Studio Rossi AG')->and($data)->not->toHaveKey('api_key')->and($data)->not->toHaveKey('organization_certificate');

    $this->postJson(CM_API.'/accounts', ['name' => 'Bad', 'preset' => 'incamail', 'address' => 'bad@incamail.example.ch', 'organization_certificate' => 'not a certificate'])
        ->assertStatus(422)->assertJsonPath('code', 'certificate_invalid');
});

test('an update that leaves a secret out keeps it, and the address is unique inside the company', function (): void {
    $id = (string) $this->postJson(CM_API.'/accounts', cmAccountPayload())->assertCreated()->json('data.id');

    $this->putJson(CM_API.'/accounts/'.$id, ['name' => 'Renamed', 'polling_interval_minutes' => 30])->assertOk()->assertJsonPath('data.name', 'Renamed')->assertJsonPath('data.has_password', true);
    expect(CertifiedMailAccount::query()->findOrFail($id)->password)->toBe('secret-pass');

    $this->postJson(CM_API.'/accounts', cmAccountPayload())->assertUnprocessable()->assertJsonValidationErrors('address');
    $this->getJson(CM_API.'/presets')->assertOk()->assertJsonFragment(['code' => 'legalmail'])->assertJsonFragment(['code' => 'privasphere']);
});

test('mail servers must be public hosts', function (): void {
    $this->postJson(CM_API.'/accounts', cmAccountPayload(['imap_host' => '127.0.0.1']))->assertUnprocessable()->assertJsonValidationErrors('imap_host');
    $this->postJson(CM_API.'/accounts', cmAccountPayload(['api_base_url' => 'http://insecure.example.ch']))->assertUnprocessable()->assertJsonValidationErrors('api_base_url');
});

test('a mailbox of another company is invisible and cannot be changed', function (): void {
    $foreign = CertifiedMailAccount::withoutGlobalScopes()->create([
        'tenant_id' => $this->otherTenant->id, 'name' => 'Foreign', 'provider_type' => 'pec_it', 'preset' => 'custom', 'jurisdiction' => 'IT', 'address' => 'foreign@pec.example.it',
    ]);

    $this->getJson(CM_API.'/accounts')->assertOk()->assertJsonMissing(['address' => 'foreign@pec.example.it']);
    $this->getJson(CM_API.'/accounts/'.$foreign->id)->assertNotFound();
    $this->putJson(CM_API.'/accounts/'.$foreign->id, ['name' => 'Hijacked'])->assertNotFound();
    $this->deleteJson(CM_API.'/accounts/'.$foreign->id)->assertNotFound();
});

test('the connection test reports the outcome and records the state of the mailbox', function (): void {
    $account = cmAccount($this);
    app()->instance(ImapSessionFactory::class, new CmFakeImapFactory);

    // The IMAP session is reachable; the SMTP host of the preset is a real name, so the test stops at the SMTP step only when no host is set.
    $account->forceFill(['smtp_host' => null])->save();
    $this->postJson(CM_API.'/accounts/'.$account->id.'/test-connection')->assertOk()->assertJsonPath('data.ok', true);
    expect($account->refresh()->connection_status)->toBe(ConnectionStatus::Ok);

    $failing = new CmFakeConnector(failTest: true);
    app()->instance(ConnectorRegistry::class, new CmFakeRegistry($failing));
    $this->postJson(CM_API.'/accounts/'.$account->id.'/test-connection')->assertOk()->assertJsonPath('data.ok', false)->assertJsonPath('data.message', __('certified_mail.errors.connection_refused'));
    expect($account->refresh()->connection_status)->toBe(ConnectionStatus::Failed)->and($account->last_error)->toBe('connection_refused');
});

test('a mailbox is removed and no longer listed', function (): void {
    $account = cmAccount($this);

    $this->deleteJson(CM_API.'/accounts/'.$account->id)->assertOk();

    expect(CertifiedMailAccount::query()->count())->toBe(0);
    $this->getJson(CM_API.'/accounts')->assertOk()->assertJsonCount(0, 'data');
});

test('only finance and operations roles reach the certified mail', function (): void {
    $this->getJson(CM_API.'/accounts')->assertOk();

    $member = treasuryActor($this, 'member');
    $this->getJson(CM_API.'/accounts')->assertForbidden();
    $this->postJson(CM_API.'/accounts', cmAccountPayload())->assertForbidden();

    $readonly = treasuryActor($this, 'accountant_readonly');
    $this->getJson(CM_API.'/accounts')->assertOk();
    $this->postJson(CM_API.'/accounts', cmAccountPayload())->assertForbidden();
    expect($member->id)->not->toBe($readonly->id);
});
