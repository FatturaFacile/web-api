<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Laravel\Sanctum\Sanctum;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Modules\OpenApiInvoice\Models\OaiSetting;

require_once __DIR__.'/OaiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    oaiSetUp($this, enable: false);
});

it('creates the settings on first read and never returns the token or the secret', function (): void {
    $response = $this->getJson('/api/v1/openapi-invoice/settings')->assertOk();

    $response->assertJsonPath('data.is_enabled', false)
        ->assertJsonPath('data.environment', 'sandbox')
        ->assertJsonPath('data.has_api_token', false)
        ->assertJsonPath('data.webhook_secret', null);
    expect($response->json('data.webhook_url'))->toContain('/api/v1/webhooks/openapi-invoice/');
    expect(OaiSetting::query()->count())->toBe(1);
});

it('stores the token encrypted, keeps it on a blank update and only reports that one exists', function (): void {
    $this->putJson('/api/v1/openapi-invoice/settings', ['is_enabled' => true, 'api_token' => 'tok_live_abcdef123456', 'environment' => 'production'])
        ->assertOk()->assertJsonPath('data.has_api_token', true)->assertJsonMissingPath('data.api_token');

    $stored = OaiSetting::query()->firstOrFail();
    expect($stored->api_token)->toBe('tok_live_abcdef123456')
        ->and(DB::table('oai_settings')->value('api_token'))->not->toContain('tok_live');

    $this->putJson('/api/v1/openapi-invoice/settings', ['api_token' => '', 'timeout_seconds' => 20])->assertOk();
    expect($stored->refresh()->api_token)->toBe('tok_live_abcdef123456')->and($stored->timeout_seconds)->toBe(20);
});

it('validates the settings payload', function (): void {
    $this->putJson('/api/v1/openapi-invoice/settings', ['environment' => 'moon', 'timeout_seconds' => 1, 'enabled_countries' => ['WW'], 'api_token' => 'short'])
        ->assertStatus(422)->assertJsonValidationErrors(['environment', 'timeout_seconds', 'enabled_countries.0', 'api_token']);
});

it('resets the connection state when the token or the environment changes', function (): void {
    $setting = oaiEnable(['connection_status' => 'connected']);

    $this->putJson('/api/v1/openapi-invoice/settings', ['environment' => 'production'])->assertOk()->assertJsonPath('data.connection_status', 'unknown');
    expect($setting->refresh()->connection_status->value)->toBe('unknown');
});

it('rotates the webhook secret, shows it once and unbinds the callbacks', function (): void {
    $setting = oaiEnable();
    $before = $setting->webhook_secret;

    $response = $this->postJson('/api/v1/openapi-invoice/settings/rotate-webhook-secret')->assertOk();
    $secret = $response->json('data.webhook_secret');

    expect($secret)->toBeString()->not->toBe($before)->and($setting->refresh()->webhook_secret)->toBe($secret);
    $this->getJson('/api/v1/openapi-invoice/settings')->assertOk()->assertJsonPath('data.webhook_secret', null);
});

it('tests the connection country by country and logs the call without the bearer token', function (): void {
    oaiEnable(['enabled_countries' => ['IT']]);
    Http::fake([OAI_SANDBOX.'/IT-configurations*' => Http::response(oaiEnvelope([['fiscal_id' => '01234567890', 'name' => 'Acme']]))]);

    $this->postJson('/api/v1/openapi-invoice/settings/test-connection')->assertOk()->assertJsonPath('data.result.status', 'connected');

    Http::assertSent(fn ($request) => $request->hasHeader('Authorization', 'Bearer tok_test_1234567890'));
    expect(OaiApiLog::query()->count())->toBeGreaterThan(0)
        ->and(json_encode(OaiApiLog::query()->get()->toArray()))->not->toContain('tok_test_1234567890');
});

it('reports a refused token as a failed connection', function (): void {
    oaiEnable(['enabled_countries' => ['IT']]);
    Http::fake(['*' => Http::response(['success' => false, 'message' => 'Unauthorized'], 401)]);

    $this->postJson('/api/v1/openapi-invoice/settings/test-connection')->assertOk()->assertJsonPath('data.result.status', 'failed');
    expect(OaiSetting::query()->firstOrFail()->connection_status->value)->toBe('failed');
});

it('serves the reference data of the screens', function (): void {
    $this->getJson('/api/v1/openapi-invoice/meta')->assertOk()->assertJsonStructure(['data' => ['countries', 'environments']]);
});

it('keeps writes for the finance roles and hides the integration from other tenants', function (): void {
    oaiEnable();
    $viewer = oaiUser($this->tenant, 'sales');
    Sanctum::actingAs($viewer);

    $this->getJson('/api/v1/openapi-invoice/settings')->assertOk();
    $this->putJson('/api/v1/openapi-invoice/settings', ['timeout_seconds' => 20])->assertForbidden();
    $this->postJson('/api/v1/openapi-invoice/settings/rotate-webhook-secret')->assertForbidden();

    $outsider = oaiUser($this->otherTenant, 'accountant');
    Sanctum::actingAs($outsider);
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/openapi-invoice/settings')->assertForbidden();
});
