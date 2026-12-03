<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\FiduciaryPortal\Models\FiduciaryAccessGrant;
use Modules\FiduciaryPortal\Models\FiduciaryAuditLog;
use Modules\FiduciaryPortal\Services\FiduciaryAuditChainVerifier;
use Modules\FiduciaryPortal\Services\FiduciaryAuditService;

uses(RefreshDatabase::class);

const FP = '/api/v1/fiduciary-portal';

function fpMember(Tenant $tenant, string $role, ?string $email = null): User
{
    $user = User::factory()->create($email === null ? [] : ['email' => $email]);
    $tenant->users()->attach($user->id, ['id' => (string) Str::uuid7(), 'role' => $role]);

    return $user;
}

function fpAs(User $user, Tenant $tenant): void
{
    Sanctum::actingAs($user);
    test()->withHeader('X-Tenant-Id', $tenant->id);
}

/**
 * Owner invites an accountant and the accountant (not a member yet) accepts. Returns the accountant.
 *
 * @param  array<string, mixed>  $overrides
 */
function fpInviteAndAccept(Tenant $tenant, User $owner, array $overrides = [], string $role = 'external_fiduciary'): User
{
    $email = 'accountant-'.Str::random(6).'@example.test';
    fpAs($owner, $tenant);
    $token = test()->postJson(FP.'/access-grants', $overrides + [
        'invitee_email' => $email, 'role' => $role, 'access_level' => 'read', 'expires_at' => now()->addDays(30)->toDateTimeString(),
    ])->assertCreated()->json('data.invitation_token');

    $accountant = User::factory()->create(['email' => $email]);
    Sanctum::actingAs($accountant);
    test()->postJson(FP.'/access-grants/accept', ['token' => $token])->assertOk()->assertJsonPath('data.status', 'active');

    return $accountant;
}

beforeEach(function (): void {
    $this->tenant = Tenant::factory()->create(['country' => 'IT', 'default_currency' => 'EUR']);
    $this->owner = fpMember($this->tenant, 'owner');
    app(TenantContext::class)->setTenant($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('audit entries form a SHA-256 hash chain per tenant that the verifier and the command check', function (): void {
    $audit = app(FiduciaryAuditService::class);
    $first = $audit->record($this->tenant->id, 'one', 'First', $this->owner, metadata: ['b' => 2, 'a' => ['x' => 1]]);
    $second = $audit->record($this->tenant->id, 'two', 'Second', $this->owner);

    $other = Tenant::factory()->create();
    $audit->record($other->id, 'other', 'Other tenant entry');

    expect($first->sequence)->toBe(1)->and($first->prev_hash)->toBeNull()->and($first->hash)->toMatch('/^[0-9a-f]{64}$/')
        ->and($second->sequence)->toBe(2)->and($second->prev_hash)->toBe($first->hash)
        ->and(FiduciaryAuditLog::withoutGlobalScopes()->where('tenant_id', $other->id)->value('sequence'))->toBe(1);

    $verifier = app(FiduciaryAuditChainVerifier::class);
    expect($verifier->verify($this->tenant->id))->toMatchArray(['ok' => true, 'checked' => 2, 'broken_at' => null]);
    expect(Artisan::call('fatturafacile:fiduciary-portal:verify-audit-chain', ['--tenant' => $this->tenant->id]))->toBe(0);

    DB::table('fiduciary_audit_logs')->where('id', $first->id)->update(['summary' => 'Forged']);
    expect($verifier->verify($this->tenant->id))->toMatchArray(['ok' => false, 'broken_at' => 1, 'reason' => 'hash_mismatch']);
    expect(Artisan::call('fatturafacile:fiduciary-portal:verify-audit-chain', ['--tenant' => $this->tenant->id]))->toBe(1);
    expect($verifier->verify($other->id)['ok'])->toBeTrue();
});

test('a removed entry breaks the chain and the log refuses model and mass updates and deletes', function (): void {
    $audit = app(FiduciaryAuditService::class);
    $entries = [$audit->record($this->tenant->id, 'one', 'One'), $audit->record($this->tenant->id, 'two', 'Two'), $audit->record($this->tenant->id, 'three', 'Three')];

    expect(fn () => $entries[0]->update(['summary' => 'x']))->toThrow(LogicException::class);
    expect(fn () => $entries[0]->delete())->toThrow(LogicException::class);
    expect(fn () => $entries[0]->forceDelete())->toThrow(LogicException::class);
    expect(fn () => FiduciaryAuditLog::query()->update(['summary' => 'x']))->toThrow(LogicException::class);
    expect(fn () => FiduciaryAuditLog::query()->delete())->toThrow(LogicException::class);
    expect(FiduciaryAuditLog::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(3);

    DB::table('fiduciary_audit_logs')->where('id', $entries[1]->id)->delete();
    expect(app(FiduciaryAuditChainVerifier::class)->verify($this->tenant->id))->toMatchArray(['ok' => false, 'broken_at' => 3, 'reason' => 'sequence_gap']);
});

test('every audit entry is mirrored on the global audit ledger even without an explicit model', function (): void {
    $calls = [];
    $ledger = Mockery::mock(AuditLedgerInterface::class);
    $ledger->shouldReceive('record')->andReturnUsing(function (string $action, $model, $before, $after, $module) use (&$calls): void {
        $calls[] = [$action, $module, $after['fiduciary_audit_hash'] ?? null];
    });
    app()->instance(AuditLedgerInterface::class, $ledger);

    $log = app(FiduciaryAuditService::class)->record($this->tenant->id, 'noted', 'No explicit model');

    expect($calls)->toHaveCount(1)->and($calls[0][0])->toBe('noted')->and($calls[0][1])->toBe('MODULE_032_FIDUCIARY_PORTAL')->and($calls[0][2])->toBe($log->hash);
});

test('an invited accountant works inside the grant and loses access when it is revoked', function (): void {
    $accountant = fpInviteAndAccept($this->tenant, $this->owner);
    expect($accountant->getRoleInTenant($this->tenant->id))->toBe('external_fiduciary');

    fpAs($accountant, $this->tenant);
    $this->getJson(FP.'/overview')->assertOk();
    // A read grant never writes, whatever the role could do.
    $this->postJson(FP.'/transcodings/seed-defaults')->assertForbidden()->assertJsonPath('reason', 'read_only_grant');

    $grantId = FiduciaryAccessGrant::withoutGlobalScopes()->where('user_id', $accountant->id)->value('id');
    fpAs($this->owner, $this->tenant);
    $this->postJson(FP."/access-grants/{$grantId}/revoke", ['reason' => 'Mandate ended'])->assertOk()->assertJsonPath('data.status', 'revoked');

    fpAs($accountant, $this->tenant);
    $this->getJson(FP.'/overview')->assertForbidden()->assertJsonPath('reason', 'no_active_grant');

    fpAs($this->owner, $this->tenant);
    $actions = FiduciaryAuditLog::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->orderBy('sequence')->pluck('action')->all();
    expect($actions)->toContain('grant_invited', 'grant_accepted', 'grant_revoked', 'access_denied')
        ->and($this->getJson(FP.'/audit-chain/verify')->assertOk()->json('data.ok'))->toBeTrue();
});

test('an invitation is bound to the invited e-mail, to its token and to its expiry', function (): void {
    fpAs($this->owner, $this->tenant);
    $created = $this->postJson(FP.'/access-grants', ['invitee_email' => 'Right@Example.test', 'role' => 'accountant_readonly', 'access_level' => 'read', 'expires_at' => now()->addDays(5)->toDateTimeString()])
        ->assertCreated()->json('data');
    expect($created['status'])->toBe('pending')->and($created)->not->toHaveKey('token_hash')
        ->and(FiduciaryAccessGrant::withoutGlobalScopes()->value('token_hash'))->toBe(hash('sha256', $created['invitation_token']));

    Sanctum::actingAs(User::factory()->create(['email' => 'wrong@example.test']));
    $this->postJson(FP.'/access-grants/accept', ['token' => $created['invitation_token']])->assertUnprocessable();
    $this->postJson(FP.'/access-grants/accept', ['token' => str_repeat('z', 48)])->assertUnprocessable();

    Sanctum::actingAs(User::factory()->create(['email' => 'right@example.test']));
    FiduciaryAccessGrant::withoutGlobalScopes()->update(['expires_at' => now()->subMinute()]);
    $this->postJson(FP.'/access-grants/accept', ['token' => $created['invitation_token']])->assertUnprocessable();
    FiduciaryAccessGrant::withoutGlobalScopes()->update(['expires_at' => now()->addDay()]);
    $this->postJson(FP.'/access-grants/accept', ['token' => $created['invitation_token']])->assertOk();
    $this->postJson(FP.'/access-grants/accept', ['token' => $created['invitation_token']])->assertUnprocessable();

    fpAs($this->owner, $this->tenant);
    $this->postJson(FP.'/access-grants', ['invitee_email' => 'x@example.test', 'role' => 'owner', 'access_level' => 'read', 'expires_at' => now()->addDay()->toDateTimeString()])->assertUnprocessable();
    $this->postJson(FP.'/access-grants', ['invitee_email' => 'x@example.test', 'role' => 'external_fiduciary', 'access_level' => 'read', 'expires_at' => now()->subDay()->toDateTimeString()])->assertUnprocessable();
});

test('the section and the period of the grant bound what the accountant can read', function (): void {
    $accountant = fpInviteAndAccept($this->tenant, $this->owner, ['scopes' => ['journals', 'overview'], 'period_from' => '2026-01-01', 'period_to' => '2026-03-31']);
    fpAs($accountant, $this->tenant);

    $this->getJson(FP.'/exports')->assertForbidden()->assertJsonPath('reason', 'section_out_of_scope');
    $this->getJson(FP.'/notes')->assertForbidden()->assertJsonPath('reason', 'section_out_of_scope');
    $this->getJson(FP.'/journals')->assertForbidden()->assertJsonPath('reason', 'period_required');
    $this->getJson(FP.'/journals?fiscal_year_id='.Str::uuid())->assertForbidden()->assertJsonPath('reason', 'period_required');
    $this->getJson(FP.'/journals?from=2025-12-01&to=2026-02-28')->assertForbidden()->assertJsonPath('reason', 'period_out_of_scope');
    $this->getJson(FP.'/journals?from=2026-02-01&to=2026-06-30')->assertForbidden()->assertJsonPath('reason', 'period_out_of_scope');
    $this->getJson(FP.'/journals?month=2026-07')->assertForbidden()->assertJsonPath('reason', 'period_out_of_scope');
    expect($this->getJson(FP.'/journals?from=2026-01-01&to=2026-03-31')->getStatusCode())->not->toBe(403);
    expect($this->getJson(FP.'/journals?month=2026-02')->getStatusCode())->not->toBe(403);
    $this->getJson(FP.'/overview')->assertOk();
});

test('an expired grant gives no access', function (): void {
    $accountant = fpInviteAndAccept($this->tenant, $this->owner);
    FiduciaryAccessGrant::withoutGlobalScopes()->update(['expires_at' => now()->subSecond()]);

    fpAs($accountant, $this->tenant);
    $this->getJson(FP.'/overview')->assertForbidden()->assertJsonPath('reason', 'no_active_grant');
});

test('accountant_readonly and external fiduciaries cannot create, list or revoke grants and need a grant to read', function (): void {
    $readonly = fpMember($this->tenant, 'accountant_readonly');
    $external = fpMember($this->tenant, 'external_fiduciary');
    $payload = ['invitee_email' => 'new@example.test', 'role' => 'external_fiduciary', 'access_level' => 'write', 'expires_at' => now()->addDay()->toDateTimeString()];

    foreach ([$readonly, $external] as $user) {
        fpAs($user, $this->tenant);
        $this->getJson(FP.'/overview')->assertForbidden()->assertJsonPath('reason', 'no_active_grant');
        $this->postJson(FP.'/access-grants', $payload)->assertForbidden();
        $this->getJson(FP.'/access-grants')->assertForbidden();
        $this->postJson(FP.'/access-grants/'.Str::uuid().'/revoke')->assertForbidden();
    }

    expect(FiduciaryAccessGrant::withoutGlobalScopes()->count())->toBe(0);

    // With a grant the read-only accountant reads but still cannot manage grants or write.
    $granted = fpInviteAndAccept($this->tenant, $this->owner, [], 'accountant_readonly');
    fpAs($granted, $this->tenant);
    $this->getJson(FP.'/overview')->assertOk();
    $this->postJson(FP.'/notes', [])->assertForbidden();
    $this->postJson(FP.'/access-grants', $payload)->assertForbidden();
    $this->getJson(FP.'/access-grants')->assertForbidden();
});

test('a grant of one client never opens another client and another client cannot see or revoke it', function (): void {
    $accountant = fpInviteAndAccept($this->tenant, $this->owner);
    $grantId = FiduciaryAccessGrant::withoutGlobalScopes()->where('user_id', $accountant->id)->value('id');

    $otherTenant = Tenant::factory()->create(['country' => 'CH', 'default_currency' => 'CHF']);
    $otherOwner = fpMember($otherTenant, 'owner');
    $notMember = $accountant;

    // The accountant is not a member of the other client at all.
    fpAs($notMember, $otherTenant);
    expect($this->getJson(FP.'/overview')->getStatusCode())->toBeIn([401, 403, 404]);

    // Member of the other client with the same role but without a grant there: refused.
    $otherTenant->users()->attach($accountant->id, ['id' => (string) Str::uuid7(), 'role' => 'external_fiduciary']);
    fpAs($accountant, $otherTenant);
    $this->getJson(FP.'/overview')->assertForbidden()->assertJsonPath('reason', 'no_active_grant');
    fpAs($accountant, $this->tenant);
    $this->getJson(FP.'/overview')->assertOk();

    // The owner of the other client does not see nor revoke the grant of the first client.
    fpAs($otherOwner, $otherTenant);
    expect($this->getJson(FP.'/access-grants')->assertOk()->json('data'))->toBe([]);
    $this->postJson(FP."/access-grants/{$grantId}/revoke")->assertNotFound();
    expect(FiduciaryAccessGrant::withoutGlobalScopes()->find($grantId)->revoked_at)->toBeNull();

    // Audit chains are independent and each verifies on its own.
    expect($this->getJson(FP.'/audit-chain/verify')->assertOk()->json('data.checked'))->toBeGreaterThanOrEqual(0);
    expect(app(FiduciaryAuditChainVerifier::class)->verify($this->tenant->id)['ok'])->toBeTrue();
});
