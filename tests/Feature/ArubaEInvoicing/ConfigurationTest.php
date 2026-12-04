<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

require_once __DIR__.'/ArubaSupport.php';

uses(RefreshDatabase::class);

test('an empty company sees the reference recipient code, the callback URLs and the tiers before saving anything', function (): void {
    arubaSetUp($this);

    $this->getJson(ARUBA_SETTINGS)
        ->assertOk()
        ->assertJsonPath('data.id', null)
        ->assertJsonPath('data.environment', 'demo')
        ->assertJsonPath('data.reference_recipient_code', 'KRRH6B9')
        ->assertJsonPath('data.webhook_urls.createInvoice', url('/api/webhooks/aruba/createInvoice'))
        ->assertJsonPath('data.webhook_urls.createNotification', url('/api/webhooks/aruba/createNotification'))
        ->assertJsonPath('data.webhook_urls.updateInvoiceStatus', url('/api/webhooks/aruba/updateInvoiceStatus'))
        ->assertJsonPath('data.webhook_urls.updateUsage', url('/api/webhooks/aruba/updateUsage'))
        ->assertJsonPath('data.tiers.0.hourly', 60)
        ->assertJsonPath('data.tiers.6.annual', 5_000_000);
});

test('saving stores the credentials encrypted, never returns them and generates the webhook key', function (): void {
    arubaSetUp($this);

    $response = $this->putJson(ARUBA_SETTINGS, ['environment' => 'production', 'username' => 'rossi-prod', 'password' => 'super-secret', 'tier' => 2, 'sender_vat_code' => '00811720580'])
        ->assertOk()
        ->assertJsonPath('data.environment', 'production')
        ->assertJsonPath('data.has_credentials', true)
        ->assertJsonPath('data.tier', 2)
        ->assertJsonPath('data.hourly_quota.limit', 3000)
        ->assertJsonPath('data.annual_limit', 500000)
        ->assertJsonPath('data.codice_destinatario', 'KRRH6B9')
        ->assertJsonMissingPath('data.password')
        ->assertJsonMissingPath('data.username');

    expect($response->json('data.webhook_secret'))->toBeString()->toHaveLength(48);

    $stored = DB::table('aruba_configurations')->first();
    expect($stored->username)->not->toBe('rossi-prod')
        ->and($stored->password)->not->toBe('super-secret')
        ->and($stored->webhook_secret)->not->toBe($response->json('data.webhook_secret'))
        ->and($stored->webhook_secret_hash)->toBe(ArubaConfiguration::hashSecret((string) $response->json('data.webhook_secret')));
    expect(ArubaConfiguration::query()->first()->password)->toBe('super-secret');
});

test('the first save needs both credentials, a later save may leave them blank to keep the stored ones', function (): void {
    arubaSetUp($this);

    $this->putJson(ARUBA_SETTINGS, ['environment' => 'demo'])->assertUnprocessable()->assertJsonValidationErrors('username');

    $this->putJson(ARUBA_SETTINGS, ['environment' => 'demo', 'username' => 'u', 'password' => 'p'])->assertOk();
    $this->putJson(ARUBA_SETTINGS, ['environment' => 'demo', 'username' => '', 'password' => '', 'auto_sign' => false])->assertOk()->assertJsonPath('data.auto_sign', false);

    expect(ArubaConfiguration::query()->first())->password->toBe('p')->username->toBe('u');
});

test('changing the environment or the password drops the cached tokens', function (): void {
    arubaSetUp($this);
    arubaConfiguration($this);

    $this->putJson(ARUBA_SETTINGS, ['environment' => 'production'])->assertOk();

    $configuration = ArubaConfiguration::query()->first();
    expect($configuration->access_token)->toBeNull()->and($configuration->refresh_token)->toBeNull();
});

test('activating the channel makes Aruba the SDI channel of the company', function (): void {
    arubaSetUp($this);

    $this->putJson(ARUBA_SETTINGS, ['environment' => 'demo', 'username' => 'u', 'password' => 'p', 'activate_channel' => true])->assertOk();

    expect($this->tenant->refresh()->sdi_channel)->toBe('aruba')->and($this->tenant->sdi_environment)->toBe('sandbox');
});

test('the connection test signs in, reads the account and stores the answer; the second test reuses the token', function (): void {
    arubaSetUp($this);
    arubaConfiguration($this, ['access_token' => null, 'refresh_token' => null, 'access_token_expires_at' => null, 'refresh_token_expires_at' => null]);
    arubaFake();

    $this->postJson(ARUBA_SETTINGS.'/test-connection')
        ->assertOk()
        ->assertJsonPath('data.ok', true)
        ->assertJsonPath('data.configuration.token_valid', true)
        ->assertJsonPath('data.configuration.user_info.userDescription', 'Rossi Srl')
        ->assertJsonPath('data.configuration.used_space_kb', 512)
        ->assertJsonPath('data.configuration.max_space_kb', 1024);

    $this->postJson(ARUBA_SETTINGS.'/test-connection')->assertOk()->assertJsonPath('data.ok', true);

    Http::assertSentCount(3); // one sign-in, two account reads
    Http::assertSent(fn ($request): bool => $request->url() === ARUBA_DEMO_AUTH.'/auth/signin' && $request['grant_type'] === 'password' && $request['username'] === 'rossi-demo');
});

test('a refused password is reported without failing the request', function (): void {
    arubaSetUp($this);
    arubaConfiguration($this, ['access_token' => null, 'access_token_expires_at' => null, 'refresh_token' => null, 'refresh_token_expires_at' => null]);
    Http::fake([ARUBA_DEMO_AUTH.'/auth/signin' => Http::response(['error' => 'invalid_grant', 'error_description' => 'The user name or password is incorrect.'], 400)]);

    $this->postJson(ARUBA_SETTINGS.'/test-connection')
        ->assertOk()
        ->assertJsonPath('data.ok', false)
        ->assertJsonPath('data.error', 'The user name or password is incorrect.')
        ->assertJsonPath('data.configuration.last_error', 'The user name or password is incorrect.');
});

test('rotating the webhook key replaces it at once and the old one no longer authenticates the callbacks', function (): void {
    arubaSetUp($this);
    arubaConfiguration($this);

    $new = $this->postJson(ARUBA_SETTINGS.'/webhook-secret/rotate')->assertOk()->json('data.webhook_secret');

    expect($new)->not->toBe('webhook-key-123');

    $payload = ['username' => 'rossi-demo', 'maxSpaceKB' => 100, 'usedSpaceKB' => 10];
    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateUsage', $payload)->assertUnauthorized();
    $this->withHeader('Authorization', $new)->postJson('/api/webhooks/aruba/updateUsage', $payload)->assertStatus(202);
});

test('a company never reads the Aruba settings of another one', function (): void {
    arubaSetUp($this);
    arubaConfiguration($this);
    $owner = $this->actor;

    arubaAsOtherTenant($this);
    $this->getJson(ARUBA_SETTINGS)->assertOk()->assertJsonPath('data.id', null)->assertJsonPath('data.has_credentials', false);

    arubaBackToTenant($this, $owner);
    $this->getJson(ARUBA_SETTINGS)->assertOk()->assertJsonPath('data.has_credentials', true);
});

test('only managers reach the settings', function (): void {
    arubaSetUp($this, 'member');

    $this->getJson(ARUBA_SETTINGS)->assertForbidden();
    $this->putJson(ARUBA_SETTINGS, ['environment' => 'demo', 'username' => 'u', 'password' => 'p'])->assertForbidden();
});
