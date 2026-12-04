<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Application\Services\ImmutableLedger;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Modules\SiemAccessLogs\Models\UserAccessLog;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const SIEM_API = '/api/v1/security';

/**
 * Builders of the SIEM tests (Mod 113): a company with a signed-in member of a role, a second company for the isolation checks, access records on
 * the hash chain and sessions backed by real Bearer tokens.
 */
function siemSetUp(object $test, string $role = 'owner'): void
{
    $test->tenant = Tenant::create(['name' => 'Siem '.Str::random(5), 'legal_name' => 'Siem Srl', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Other '.Str::random(5), 'legal_name' => 'Other Srl', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function siemLog(?string $tenantId, array $overrides = []): UserAccessLog
{
    return app(ImmutableLedger::class)->append(UserAccessLog::class, $tenantId, array_merge([
        'event_type' => 'LoginSuccess',
        'client_platform' => 'Web',
        'ip_address' => '203.0.113.10',
        'geo_country_code' => 'CH',
        'geo_city' => 'Zurich',
        'geo_latitude' => 47.3769,
        'geo_longitude' => 8.5417,
        'is_sysadmin_action' => false,
        'metadata' => [],
    ], $overrides));
}

/**
 * A live session of a user backed by a real Bearer token (`t:<token id>`), so that revoking it deletes the token.
 *
 * @param  array<string, mixed>  $overrides
 */
function siemSession(User $user, string $tenantId, array $overrides = []): ActiveUserSession
{
    $token = $user->createToken('siem-test');

    return ActiveUserSession::query()->create(array_merge([
        'tenant_id' => $tenantId,
        'user_id' => (string) $user->getKey(),
        'jwt_id_jti' => 't:'.$token->accessToken->getKey(),
        'refresh_token_family_id' => (string) Str::uuid7(),
        'client_platform' => 'Web',
        'ip_address' => '203.0.113.10',
        'geo_country_code' => 'CH',
        'geo_city' => 'Zurich',
        'user_agent' => 'Mozilla/5.0 (Windows NT 10.0) Chrome/130.0',
        'started_at' => now()->subHour(),
        'last_activity_at' => now()->subMinutes(5),
        'expires_at' => now()->addDay(),
    ], $overrides));
}

function siemMember(object $test, string $role = 'member'): User
{
    $user = User::create(['name' => ucfirst($role), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($test->tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    return $user;
}
