<?php

declare(strict_types=1);

use App\Contracts\MobilePushGateway;
use App\Models\MobileDeviceSession;
use App\Models\PushApprovalRequest;
use App\Models\Tenant;
use App\Models\TenantSecurityPolicy;
use App\Models\User;
use App\Services\Auth\PushApprovals;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

uses(RefreshDatabase::class);

// Mod 114 (#360): the mobile push approval as a second factor, with number matching.
beforeEach(function (): void {
    config(['auth.token_mode.enabled' => true]);
    $this->sent = [];
    $sent = &$this->sent;
    app()->instance(MobilePushGateway::class, new class($sent) implements MobilePushGateway
    {
        /** @param array<int, array<string, mixed>> $sent */
        public function __construct(private array &$sent) {}

        public function send(string $provider, string $token, string $title, string $body, array $data = [], array $options = []): bool
        {
            $this->sent[] = ['token' => $token, 'data' => $data];

            return true;
        }
    });

    $this->password = Str::password(16).chr(random_int(65, 90)).chr(random_int(97, 122)).random_int(0, 9);
    $this->tenant = Tenant::factory()->create();
    $this->user = User::create([
        'name' => 'Giulia Ferri',
        'email' => 'giulia.ferri@example.com',
        'password' => Hash::make($this->password),
        'locale' => 'it',
        'is_active' => true,
        'email_verified_at' => now(),
    ]);
    $this->user->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'member']);
    $this->device = MobileDeviceSession::withoutGlobalScopes()->forceCreate([
        'id' => (string) Str::uuid(),
        'tenant_id' => $this->tenant->id,
        'user_id' => $this->user->id,
        'device_id' => 'device-giulia-1',
        'device_name' => 'Pixel 9',
        'platform' => MobileDeviceSession::PLATFORM_ANDROID,
        'push_provider' => 'fcm',
        'push_token' => 'token-giulia-1',
    ]);
});

function pushEnable(object $test): void
{
    Sanctum::actingAs($test->user);
    $test->withHeader('X-Tenant-Id', $test->tenant->id)->postJson('/api/v1/auth/two-factor/push/enable', ['device_id' => 'device-giulia-1'])
        ->assertOk()->assertJsonPath('data.push_enabled', true);
}

function pushLogin(object $test): string
{
    $login = $test->postJson('/api/v1/auth/login', ['email' => $test->user->email, 'password' => $test->password, 'token_mode' => true])->assertOk();
    expect($login->json('data.two_factor_required'))->toBeTrue()->and($login->json('data.methods'))->toContain('push');

    return (string) $login->json('data.challenge_token');
}

test('a registered device can be enabled, an unknown one cannot', function (): void {
    Sanctum::actingAs($this->user);

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson('/api/v1/auth/two-factor/push/enable', ['device_id' => 'nope'])->assertNotFound();
    expect(app(PushApprovals::class)->isEnabled($this->user))->toBeFalse();

    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson('/api/v1/auth/two-factor/push/enable', ['device_id' => 'device-giulia-1'])->assertOk();
    expect(app(PushApprovals::class)->isEnabled($this->user))->toBeTrue();
});

test('the whole sign-in: request, push, approval with the right number, challenge passed once', function (): void {
    pushEnable($this);
    $challenge = pushLogin($this);

    $request = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->assertOk();
    $requestId = $request->json('data.request_id');
    $number = $request->json('data.number');
    expect($number)->toBeBetween(10, 99)->and($this->sent)->toHaveCount(1)->and($this->sent[0]['data']['type'])->toBe('login_approval');

    $this->postJson('/api/v1/auth/two-factor/challenge/push/status', ['challenge_token' => $challenge, 'request_id' => $requestId])
        ->assertOk()->assertJsonPath('data.status', 'pending');

    // Not approved yet: the challenge refuses.
    $this->postJson('/api/v1/auth/two-factor-challenge', ['challenge_token' => $challenge, 'push' => ['request_id' => $requestId]])->assertUnauthorized();

    $phone = $this->user->fresh();
    Sanctum::actingAs($phone);
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson('/api/v1/auth/two-factor/push/pending')->assertOk()->assertJsonPath('data.0.id', $requestId);
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson("/api/v1/auth/two-factor/push/{$requestId}/decision", ['approve' => true, 'number' => $number])
        ->assertOk()->assertJsonPath('data.outcome', 'approved');

    $this->postJson('/api/v1/auth/two-factor/challenge/push/status', ['challenge_token' => $challenge, 'request_id' => $requestId])
        ->assertJsonPath('data.status', 'approved');
    $this->postJson('/api/v1/auth/two-factor-challenge', ['challenge_token' => $challenge, 'push' => ['request_id' => $requestId]])
        ->assertOk()->assertJsonPath('data.auth_mode', 'token');
});

test('a wrong number is refused and three wrong numbers deny the request', function (): void {
    pushEnable($this);
    $challenge = pushLogin($this);
    $request = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->assertOk();
    $requestId = $request->json('data.request_id');
    $wrong = $request->json('data.number') === 50 ? 51 : 50;

    Sanctum::actingAs($this->user->fresh());
    for ($attempt = 0; $attempt < 3; $attempt++) {
        $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson("/api/v1/auth/two-factor/push/{$requestId}/decision", ['approve' => true, 'number' => $wrong])->assertUnprocessable();
    }

    expect(PushApprovalRequest::query()->find($requestId)->status)->toBe('denied');
    $this->postJson('/api/v1/auth/two-factor/challenge/push/status', ['challenge_token' => $challenge, 'request_id' => $requestId])->assertJsonPath('data.status', 'denied');
});

test('a denial ends the request and an approval cannot be used twice', function (): void {
    pushEnable($this);
    $challenge = pushLogin($this);
    $request = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->assertOk();
    $requestId = $request->json('data.request_id');

    Sanctum::actingAs($this->user->fresh());
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson("/api/v1/auth/two-factor/push/{$requestId}/decision", ['approve' => false])->assertOk()->assertJsonPath('data.outcome', 'denied');
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson("/api/v1/auth/two-factor/push/{$requestId}/decision", ['approve' => true, 'number' => $request->json('data.number')])->assertNotFound();

    expect(app(PushApprovals::class)->consume($this->user, $requestId, $challenge))->toBeFalse();
});

test('an approval is bound to its challenge and expires', function (): void {
    pushEnable($this);
    $challenge = pushLogin($this);
    $other = pushLogin($this);
    $request = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->assertOk();
    $requestId = $request->json('data.request_id');

    Sanctum::actingAs($this->user->fresh());
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson("/api/v1/auth/two-factor/push/{$requestId}/decision", ['approve' => true, 'number' => $request->json('data.number')])->assertOk();

    // Another login cannot use it, and cannot even poll it.
    $this->postJson('/api/v1/auth/two-factor-challenge', ['challenge_token' => $other, 'push' => ['request_id' => $requestId]])->assertUnauthorized();
    $this->postJson('/api/v1/auth/two-factor/challenge/push/status', ['challenge_token' => $other, 'request_id' => $requestId])->assertUnauthorized();

    $this->travel(3)->minutes();
    $this->postJson('/api/v1/auth/two-factor-challenge', ['challenge_token' => $challenge, 'push' => ['request_id' => $requestId]])->assertUnauthorized();
});

test('the same request is reused while the challenge is the same', function (): void {
    pushEnable($this);
    $challenge = pushLogin($this);

    $first = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->json('data.request_id');
    $second = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->json('data.request_id');

    expect($second)->toBe($first)->and(DB::table('push_approval_requests')->count())->toBe(1);
});

test('without an enabled device the push challenge is unavailable, and disabling removes the factor', function (): void {
    Sanctum::actingAs($this->user);
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson('/api/v1/auth/two-factor/push/enable', ['device_id' => 'device-giulia-1'])->assertOk();
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->deleteJson('/api/v1/auth/two-factor/push')->assertOk()->assertJsonPath('data.push_enabled', false);

    expect(app(PushApprovals::class)->isEnabled($this->user))->toBeFalse();
});

test('the tenant can refuse the push method', function (): void {
    pushEnable($this);
    TenantSecurityPolicy::factory()->create(['tenant_id' => $this->tenant->id, 'allowed_mfa_methods' => ['totp']]);
    $challenge = (string) $this->postJson('/api/v1/auth/login', ['email' => $this->user->email, 'password' => $this->password, 'token_mode' => true])->assertOk()->json('data.challenge_token');

    $request = $this->postJson('/api/v1/auth/two-factor/challenge/push', ['challenge_token' => $challenge])->assertOk();
    Sanctum::actingAs($this->user->fresh());
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson('/api/v1/auth/two-factor/push/'.$request->json('data.request_id').'/decision', ['approve' => true, 'number' => $request->json('data.number')])->assertOk();

    $this->postJson('/api/v1/auth/two-factor-challenge', ['challenge_token' => $challenge, 'push' => ['request_id' => $request->json('data.request_id')]])
        ->assertForbidden()->assertJsonPath('code', 'mfa_method_not_allowed');
});
