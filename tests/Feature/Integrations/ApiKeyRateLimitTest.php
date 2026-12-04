<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\Integrations\Models\ApiKey;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

/**
 * A usable API key of the tenant and its plain token.
 *
 * @return array{key: ApiKey, token: string}
 */
function apiKeyFor(Tenant $tenant): array
{
    $token = ApiKey::TokenPrefix.Str::random(48);
    $key = ApiKey::factory()->create([
        'tenant_id' => $tenant->id,
        'prefix' => substr($token, 0, 12),
        'key_hash' => hash('sha256', $token),
        'scopes' => ['reporting.read'],
        'expires_at' => null,
    ]);

    return ['key' => $key, 'token' => $token];
}

function feed(string $token): TestResponse
{
    return test()->getJson('/api/v1/reporting/feed/contacts', ['Authorization' => 'Bearer '.$token]);
}

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    $this->other = complianceTenant('Beta');
});

test('an API key is limited per minute and the response tells how many calls are left', function (): void {
    config(['api_keys.rate_limit_per_minute' => 2, 'api_keys.tenant_rate_limit_per_minute' => 100]);
    ['token' => $token] = apiKeyFor($this->tenant);

    feed($token)->assertOk()->assertHeader('X-RateLimit-Limit', '2')->assertHeader('X-RateLimit-Remaining', '1');
    feed($token)->assertOk()->assertHeader('X-RateLimit-Remaining', '0');

    $limited = feed($token)->assertStatus(429)->assertHeader('X-RateLimit-Limit', '2')->assertHeader('X-RateLimit-Remaining', '0');
    expect((int) $limited->headers->get('Retry-After'))->toBeGreaterThan(0)
        ->and($limited->json('title'))->toBe('Too Many Requests');
});

test('the keys of one tenant share the tenant limit, and other tenants are not affected', function (): void {
    config(['api_keys.rate_limit_per_minute' => 50, 'api_keys.tenant_rate_limit_per_minute' => 3]);
    ['token' => $first] = apiKeyFor($this->tenant);
    ['token' => $second] = apiKeyFor($this->tenant);
    ['token' => $foreign] = apiKeyFor($this->other);

    feed($first)->assertOk();
    feed($first)->assertOk();
    feed($second)->assertOk();

    feed($first)->assertStatus(429)->assertHeader('X-RateLimit-Limit', '3');
    feed($second)->assertStatus(429);
    feed($foreign)->assertOk();
});

test('invalid or revoked keys are rejected before they consume any quota', function (): void {
    config(['api_keys.rate_limit_per_minute' => 1]);
    ['key' => $key, 'token' => $token] = apiKeyFor($this->tenant);

    feed('ffk_'.Str::random(48))->assertUnauthorized();
    feed('ffk_'.Str::random(48))->assertUnauthorized();

    $key->forceFill(['revoked_at' => now()])->save();
    feed($token)->assertUnauthorized();
});

test('the scopes endpoint tells the developer portal which scopes exist and what limits apply', function (): void {
    config(['api_keys.rate_limit_per_minute' => 90, 'api_keys.tenant_rate_limit_per_minute' => 450]);
    actingAsMember($this->tenant);

    $this->getJson('/api/v1/integrations/api-key-scopes')->assertOk()
        ->assertJsonPath('data.scopes', ['reporting.read', 'invoices:read', 'invoices:write', 'clients:read', 'f24:read', 'templates:read'])
        ->assertJsonPath('data.rate_limit_per_minute', 90)
        ->assertJsonPath('data.tenant_rate_limit_per_minute', 450);

    actingAsMember($this->tenant, 'sales');
    $this->getJson('/api/v1/integrations/api-key-scopes')->assertForbidden();
});
