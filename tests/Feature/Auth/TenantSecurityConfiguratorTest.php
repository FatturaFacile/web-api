<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\TenantSecurityPolicy;
use App\Models\User;
use App\Services\Auth\Security\TenantSecurityPolicies;
use Enterprise\AuditLedger\Models\AuditLedgerEntry;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

uses(RefreshDatabase::class);

// Mod 114 (#360): conditional access, absolute session lifetime, allowed second factor methods, grace period, posture
// score and the compliance report, on top of the policy of #251.
beforeEach(function (): void {
    config(['auth.token_mode.enabled' => true]);
    $this->password = Str::password(16).chr(random_int(65, 90)).chr(random_int(97, 122)).random_int(0, 9);
    $this->tenant = Tenant::factory()->create();
    $this->admin = configuratorMember($this->tenant, 'admin', 'laura.verdi@example.com', $this->password);
    $this->member = configuratorMember($this->tenant, 'member', 'marco.neri@example.com', $this->password);
});

function configuratorMember(Tenant $tenant, string $role, string $email, string $password): User
{
    $user = User::create([
        'name' => Str::before($email, '@'),
        'email' => $email,
        'password' => Hash::make($password),
        'locale' => 'it',
        'is_active' => true,
        'email_verified_at' => now(),
    ]);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

/**
 * @param  array<string, mixed>  $attributes
 */
function configuratorPolicy(Tenant $tenant, array $attributes): TenantSecurityPolicy
{
    return TenantSecurityPolicy::factory()->create(['tenant_id' => $tenant->id, ...$attributes]);
}

function asClient(string $ip): array
{
    return ['REMOTE_ADDR' => $ip];
}

test('the policy carries the conditional access lists, the absolute timeout, the methods and the grace period', function (): void {
    Sanctum::actingAs($this->admin);

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->putJson('/api/v1/settings/security/policy', [
        'session' => ['absolute_timeout_hours' => 12],
        'two_factor' => ['allowed_methods' => ['totp', 'webauthn'], 'grace_period_hours' => 72],
        'conditional_access' => ['allowed_countries' => ['ch', 'IT'], 'allowed_ips' => ['127.0.0.0/8', '2001:db8::/32']],
    ])->assertOk()
        ->assertJsonPath('data.session.absolute_timeout_hours', 12)
        ->assertJsonPath('data.two_factor.allowed_methods', ['totp', 'webauthn'])
        ->assertJsonPath('data.two_factor.grace_period_hours', 72)
        ->assertJsonPath('data.conditional_access.allowed_countries', ['CH', 'IT'])
        ->assertJsonPath('data.conditional_access.allowed_ips', ['127.0.0.0/8', '2001:db8::/32']);

    $row = TenantSecurityPolicy::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->firstOrFail();
    expect($row->allowed_countries_iso)->toBe(['CH', 'IT'])->and($row->mfa_grace_period_hours)->toBe(72);
});

test('an invalid network, country or method is refused', function (): void {
    Sanctum::actingAs($this->admin);

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->putJson('/api/v1/settings/security/policy', [
        'conditional_access' => ['allowed_countries' => ['ZZ'], 'allowed_ips' => ['203.0.113.0/40', 'not-an-ip']],
        'two_factor' => ['allowed_methods' => ['carrier_pigeon'], 'grace_period_hours' => 9999],
        'session' => ['absolute_timeout_hours' => 0],
    ])->assertUnprocessable()->assertJsonValidationErrors([
        'conditional_access.allowed_countries.0',
        'conditional_access.allowed_ips.0',
        'conditional_access.allowed_ips.1',
        'two_factor.allowed_methods.0',
        'two_factor.grace_period_hours',
        'session.absolute_timeout_hours',
    ]);
});

test('a rule that would deny the saving administrator is refused', function (): void {
    Sanctum::actingAs($this->admin);

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->putJson('/api/v1/settings/security/policy', [
        'conditional_access' => ['allowed_ips' => ['198.51.100.0/24']],
    ])->assertStatus(409)->assertJsonPath('type', 'urn:fatturafacile:problem:conditional-access-denied');
    expect(TenantSecurityPolicy::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->exists())->toBeFalse();

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->putJson('/api/v1/settings/security/policy', [
        'conditional_access' => ['allowed_ips' => ['127.0.0.1']],
    ])->assertOk();
});

test('a request from an address outside the allow list is refused and audited', function (): void {
    configuratorPolicy($this->tenant, ['allowed_ip_cidrs' => ['203.0.113.0/24']]);
    Sanctum::actingAs($this->member);

    $this->withServerVariables(asClient('203.0.113.50'))->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/tenant')->assertOk();

    $this->withServerVariables(asClient('198.51.100.7'))->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/tenant')
        ->assertForbidden()
        ->assertJsonPath('type', 'urn:fatturafacile:problem:conditional-access-denied')
        ->assertJsonPath('code', 'conditional_access_denied')
        ->assertJsonPath('reason', 'ip_not_allowed');
    expect(AuditLedgerEntry::query()->where('action', 'CONDITIONAL_ACCESS_DENIED')->where('tenant_id', $this->tenant->id)->count())->toBe(1);
});

test('an IPv6 network of the allow list matches IPv6 clients', function (): void {
    configuratorPolicy($this->tenant, ['allowed_ip_cidrs' => ['2001:db8:10::/48']]);
    Sanctum::actingAs($this->member);

    $this->withServerVariables(asClient('2001:db8:10::25'))->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/tenant')->assertOk();
    $this->withServerVariables(asClient('2001:db8:11::25'))->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/tenant')->assertForbidden();
});

test('a sign-in from a disallowed address is refused before any access is opened', function (): void {
    configuratorPolicy($this->tenant, ['allowed_ip_cidrs' => ['203.0.113.0/24']]);

    $this->withServerVariables(asClient('198.51.100.7'))->postJson('/api/v1/auth/login', ['email' => $this->member->email, 'password' => $this->password, 'token_mode' => true])
        ->assertForbidden()->assertJsonPath('code', 'conditional_access_denied');
    expect(DB::table('personal_access_tokens')->count())->toBe(0);

    $this->withServerVariables(asClient('203.0.113.9'))->postJson('/api/v1/auth/login', ['email' => $this->member->email, 'password' => $this->password, 'token_mode' => true])
        ->assertOk();
});

test('the country comes from the edge header, only when trusted, and private addresses are never judged by country', function (): void {
    configuratorPolicy($this->tenant, ['allowed_countries_iso' => ['CH', 'IT']]);
    Sanctum::actingAs($this->member);
    $request = fn (string $ip, array $headers = []) => $this->withServerVariables(asClient($ip))->withHeaders($headers + ['X-Tenant-Id' => $this->tenant->id])->getJson('/api/v1/settings/tenant');

    config(['conditional_access.trust_country_headers' => true]);

    $request('198.51.100.7', ['CF-IPCountry' => 'CH'])->assertOk();
    $request('198.51.100.7', ['CF-IPCountry' => 'it'])->assertOk();
    $request('198.51.100.7', ['CF-IPCountry' => 'DE'])->assertForbidden()->assertJsonPath('reason', 'country_not_allowed');
    $request('198.51.100.7')->assertForbidden()->assertJsonPath('reason', 'country_not_allowed');
    $request('10.1.2.3')->assertOk();

    config(['conditional_access.unknown_country' => 'allow']);
    $request('198.51.100.7')->assertOk();

    // A header nobody vouches for is ignored: the country is unknown, so the request is refused again.
    config(['conditional_access.unknown_country' => 'deny', 'conditional_access.trust_country_headers' => false]);
    $request('198.51.100.7', ['CF-IPCountry' => 'CH'])->assertForbidden();
});

test('both lists must pass when both are set', function (): void {
    configuratorPolicy($this->tenant, ['allowed_countries_iso' => ['CH'], 'allowed_ip_cidrs' => ['203.0.113.0/24']]);
    config(['conditional_access.trust_country_headers' => true]);
    Sanctum::actingAs($this->member);
    $request = fn (string $ip, string $country) => $this->withServerVariables(asClient($ip))->withHeaders(['CF-IPCountry' => $country, 'X-Tenant-Id' => $this->tenant->id])->getJson('/api/v1/settings/tenant');

    $request('203.0.113.4', 'CH')->assertOk();
    $request('203.0.113.4', 'DE')->assertForbidden();
    $request('198.51.100.4', 'CH')->assertForbidden();
});

test('a conditional access rule of one tenant does not touch another', function (): void {
    configuratorPolicy($this->tenant, ['allowed_ip_cidrs' => ['203.0.113.0/24']]);
    $other = Tenant::factory()->create();
    $outsider = configuratorMember($other, 'member', 'olivia.rossi@example.com', $this->password);

    Sanctum::actingAs($outsider);
    $this->withServerVariables(asClient('198.51.100.7'))->withHeader('X-Tenant-Id', $other->id)->getJson('/api/v1/settings/tenant')->assertOk();
});

test('an access older than the absolute lifetime is revoked however active it is', function (): void {
    configuratorPolicy($this->tenant, ['session_absolute_timeout_hours' => 8]);
    $token = $this->postJson('/api/v1/auth/login', ['email' => $this->member->email, 'password' => $this->password, 'token_mode' => true])->assertOk()->json('data.token');
    $get = fn () => $this->withToken($token)->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/auth/profile');

    $this->travel(5)->hours();
    $get()->assertOk();

    $this->travel(4)->hours();
    $get()->assertUnauthorized()->assertJsonPath('type', 'urn:fatturafacile:problem:session-expired');
    expect(DB::table('personal_access_tokens')->count())->toBe(0)
        ->and(AuditLedgerEntry::query()->where('action', 'SESSION_ABSOLUTE_EXPIRED')->count())->toBe(1)
        ->and(AuditLedgerEntry::query()->where('action', 'SESSION_IDLE_EXPIRED')->count())->toBe(0);
});

test('without an absolute timeout a long, active access stays open', function (): void {
    $token = $this->postJson('/api/v1/auth/login', ['email' => $this->member->email, 'password' => $this->password, 'token_mode' => true])->assertOk()->json('data.token');

    $this->travel(11)->hours();
    $this->withToken($token)->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/auth/profile')->assertOk();
});

test('a member who must use two factors may finish the setup during the grace period', function (): void {
    configuratorPolicy($this->tenant, ['two_factor_roles' => ['member'], 'mfa_grace_period_hours' => 48]);
    Sanctum::actingAs($this->member);
    $get = fn () => $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/tenant');

    $get()->assertOk();

    $this->travel(47)->hours();
    $get()->assertOk();

    $this->travel(2)->hours();
    $get()->assertForbidden()->assertJsonPath('type', 'urn:fatturafacile:problem:two-factor-setup-required');
});

test('without a grace period the requirement applies at once', function (): void {
    configuratorPolicy($this->tenant, ['two_factor_roles' => ['member'], 'mfa_grace_period_hours' => 0]);
    Sanctum::actingAs($this->member);

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/tenant')->assertForbidden()->assertJsonPath('code', 'mfa_required');
});

test('the allowed methods filter what the tenant accepts, and the recovery code is never restricted', function (): void {
    $policies = app(TenantSecurityPolicies::class);

    expect($policies->methodAllowed($this->tenant, 'totp'))->toBeTrue();

    configuratorPolicy($this->tenant, ['allowed_mfa_methods' => ['webauthn']]);

    expect($policies->methodAllowed($this->tenant, 'webauthn'))->toBeTrue()
        ->and($policies->methodAllowed($this->tenant, 'totp'))->toBeFalse()
        ->and($policies->methodAllowed($this->tenant, 'sms'))->toBeFalse()
        ->and($policies->methodAllowed($this->tenant, 'recovery_code'))->toBeTrue()
        ->and($policies->methodAllowed($this->tenant, 'trusted_device'))->toBeTrue();
});

test('the posture score rises as the policy is tightened, and the recommendations name the settings to change', function (): void {
    Sanctum::actingAs($this->admin);
    $read = fn () => $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/posture');

    $before = $read()->assertOk();
    $baseline = $before->json('data.score');
    $keys = array_column($before->json('data.recommendations'), 'key');

    expect($baseline)->toBeGreaterThanOrEqual(0)->toBeLessThan(60)
        ->and($keys)->toContain('mfa_enforcement', 'breached_passwords', 'conditional_access')
        ->and(array_sum(array_column($before->json('data.categories'), 'max')))->toBe(100)
        ->and($before->json('data.mfa_adoption.total'))->toBe(2)
        ->and($before->json('data.mfa_adoption.enrolled'))->toBe(0)
        ->and($before->json('data.recommendations.0.translation_key'))->toStartWith('security.posture.recommendation.');

    $points = array_column($before->json('data.recommendations'), 'points');
    $sorted = $points;
    rsort($sorted);
    expect($points)->toBe($sorted);

    configuratorPolicy($this->tenant, [
        'password_min_length' => 14,
        'password_history_count' => 10,
        'password_check_breached' => true,
        'session_idle_timeout_minutes' => 30,
        'session_absolute_timeout_hours' => 12,
        'lockout_max_attempts' => 5,
        'allowed_ip_cidrs' => ['203.0.113.0/24'],
        'allowed_countries_iso' => ['CH'],
        'two_factor_roles' => ['admin', 'accountant'],
    ]);

    $after = $read()->assertOk();

    expect($after->json('data.score'))->toBeGreaterThan($baseline)
        ->and(array_column($after->json('data.recommendations'), 'key'))->not->toContain('breached_passwords', 'conditional_access', 'session_controls');
});

test('the score is the same for the same state and stays within 0 to 100', function (): void {
    configuratorPolicy($this->tenant, ['two_factor_roles' => ['admin']]);
    Sanctum::actingAs($this->admin);

    $first = $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/posture')->assertOk()->json('data');
    $second = $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/posture')->json('data');

    expect($first)->toBe($second)->and($first['score'])->toBeBetween(0, 100)->and($first['grade'])->toBeIn(['A', 'B', 'C', 'D', 'E']);
});

test('the posture score and the report are reserved to administrators', function (): void {
    Sanctum::actingAs($this->member);

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/posture')->assertForbidden();
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/mfa-report')->assertForbidden();
});

test('the compliance report lists the members without a second factor with their status', function (): void {
    configuratorPolicy($this->tenant, ['two_factor_roles' => ['member'], 'mfa_grace_period_hours' => 0]);
    $newcomer = configuratorMember($this->tenant, 'member', 'sara.bianchi@example.com', $this->password);
    $newcomer->tenants()->updateExistingPivot($this->tenant->id, ['created_at' => now()->subDays(10)]);
    Sanctum::actingAs($this->admin);
    $get = fn (string $query = '') => $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/mfa-report'.$query);

    $all = $get()->assertOk()->assertJsonPath('meta.total', 3);
    $byEmail = collect($all->json('data'))->keyBy('email');

    expect($byEmail['marco.neri@example.com']['status'])->toBe('non_compliant')
        ->and($byEmail['marco.neri@example.com']['mfa_required'])->toBeTrue()
        ->and($byEmail['marco.neri@example.com']['methods'])->toBe([])
        ->and($byEmail['laura.verdi@example.com']['status'])->toBe('not_required')
        ->and($byEmail['laura.verdi@example.com']['role'])->toBe('admin');

    $get('?status=non_compliant')->assertOk()->assertJsonPath('meta.total', 2);
    $get('?status=compliant')->assertOk()->assertJsonPath('meta.total', 0);
    $get('?role=admin')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.email', 'laura.verdi@example.com');
    $get('?search=SARA')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.email', 'sara.bianchi@example.com');
    $get('?status=bogus')->assertUnprocessable()->assertJsonValidationErrors('status');
});

test('a member inside the grace period is reported as in grace with its end', function (): void {
    configuratorPolicy($this->tenant, ['two_factor_roles' => ['member'], 'mfa_grace_period_hours' => 72]);
    Sanctum::actingAs($this->admin);

    $row = $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/mfa-report?status=grace')
        ->assertOk()->assertJsonPath('meta.total', 1)->json('data.0');

    expect($row['email'])->toBe('marco.neri@example.com')
        ->and($row['status'])->toBe('grace')
        ->and($row['grace_ends_at'])->not->toBeNull();
});

test('the report of one tenant never lists the members of another', function (): void {
    $other = Tenant::factory()->create();
    configuratorMember($other, 'member', 'olivia.rossi@example.com', $this->password);
    Sanctum::actingAs($this->admin);

    $emails = array_column($this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/settings/security/mfa-report')->assertOk()->json('data'), 'email');

    expect($emails)->not->toContain('olivia.rossi@example.com');
});
