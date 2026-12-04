<?php

declare(strict_types=1);

use App\Contracts\Sandbox\SandboxGuard;
use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Application\Commands\PurgeExpiredSandboxesCommand;
use Modules\SandboxProvisioning\Application\Handlers\PurgeExpiredSandboxesHandler;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

require_once __DIR__.'/SandboxSupport.php';

beforeEach(function (): void {
    sandboxSetUp($this);
    $launched = sandboxLaunch($this, DemoBlueprintCatalog::CODE_CH);
    $this->environment = SandboxEnvironment::query()->findOrFail($launched['id']);
    $this->sandboxId = $this->environment->sandbox_tenant_id;
});

test('a persona switch inside the sandbox issues the session of the target persona in the same tenant, without a login', function (): void {
    sandboxActAs($this, sandboxPersonaUser($this->environment, 'CEO'), $this->sandboxId);

    $current = $this->getJson(SANDBOX_API.'/current')->assertOk();

    expect($current->json('data.is_sandbox'))->toBeTrue()
        ->and($current->json('data.active_persona'))->toBe('CEO')
        ->and($current->json('data.personas'))->toHaveCount(7)
        ->and($current->json('data.texts')['banner.reset_button'])->toBe('Reimposta Dati Demo');

    foreach (['SalesAgent' => 'sales', 'WarehouseManager' => 'warehouse', 'HRManager' => 'hr', 'ExternalAccountant' => 'external_fiduciary', 'Employee' => 'member', 'CFO' => 'accountant'] as $persona => $role) {
        sandboxActAs($this, sandboxPersonaUser($this->environment, 'CEO'), $this->sandboxId);

        $switch = $this->postJson(SANDBOX_API.'/current/persona', ['persona' => $persona, 'token_mode' => true])->assertOk();

        expect($switch->json('data.active_tenant.id'))->toBe($this->sandboxId)
            ->and($switch->json('data.active_tenant.role'))->toBe($role)
            ->and($switch->json('data.user.id'))->toBe((string) $this->environment->metadata['personas'][$persona]['user_id'])
            ->and($switch->json('data.sandbox.active_persona'))->toBe($persona)
            ->and($switch->json('data.token'))->toBeString();
    }
});

test('a persona with a narrow role can still switch back and the roles gate the ERP modules as for any user', function (): void {
    sandboxActAs($this, sandboxPersonaUser($this->environment, 'Employee'), $this->sandboxId);

    $this->postJson(SANDBOX_API.'/current/persona', ['persona' => 'CEO', 'token_mode' => true])->assertOk();
    $this->postJson(SANDBOX_API.'/environments/clone')->assertForbidden();
});

test('the persona switch is refused on a production tenant, for an unknown persona and for a user outside the sandbox', function (): void {
    treasuryActAs($this, $this->admin, $this->production);

    $this->getJson(SANDBOX_API.'/current')->assertOk()->assertJsonPath('data.is_sandbox', false);
    $this->postJson(SANDBOX_API.'/current/persona', ['persona' => 'CEO'])->assertForbidden();
    $this->postJson(SANDBOX_API.'/current/reset')->assertForbidden();
    $this->getJson(SANDBOX_API.'/current/sinkhole-logs')->assertForbidden();

    sandboxActAs($this, sandboxPersonaUser($this->environment, 'CEO'), $this->sandboxId);
    $this->postJson(SANDBOX_API.'/current/persona', ['persona' => 'Janitor'])->assertStatus(422);

    $stranger = User::create(['name' => 'Estraneo', 'email' => 'estraneo@example.test', 'password' => 'secret123', 'locale' => 'it']);
    sandboxActAs($this, $stranger, $this->sandboxId);
    $this->postJson(SANDBOX_API.'/current/persona', ['persona' => 'CEO'])->assertStatus(403);

    expect(DB::table('tenant_user')->where('tenant_id', $this->production->id)->count())->toBe(1);
});

test('the reset restores the clean seed state in place: edits and deletions are undone and the people, the session and the sink-hole log stay', function (): void {
    $contacts = fn () => DB::table('contacts')->where('tenant_id', $this->sandboxId);

    sandboxActAs($this, sandboxPersonaUser($this->environment, 'CEO'), $this->sandboxId);

    $before = $contacts()->pluck('id')->sort()->values()->all();
    $contacts()->limit(2)->delete();
    $contacts()->update(['company_name' => 'MODIFICATA']);
    treasuryInTenant(Tenant::query()->findOrFail($this->sandboxId), fn () => Contact::create(['tenant_id' => $this->sandboxId, 'type' => 'customer', 'company_name' => 'Nuovo']));
    app(SandboxGuard::class)->capture('email', 'x@y.example', 'Prima del reset', []);

    $response = $this->postJson(SANDBOX_API.'/current/reset')->assertOk()->assertJsonPath('data.status', 'ready');

    expect($response->json('data.sinkhole.intercepted_count'))->toBe(1)
        ->and($contacts()->count())->toBe(6)
        ->and($contacts()->pluck('id')->sort()->values()->all())->toBe($before)
        ->and($contacts()->where('company_name', 'MODIFICATA')->count())->toBe(0)
        ->and(DB::table('tenant_user')->where('tenant_id', $this->sandboxId)->count())->toBe(7);

    // Still signed in: the same user keeps working without a login.
    $this->getJson(SANDBOX_API.'/current')->assertOk()->assertJsonPath('data.active_persona', 'CEO');
});

test('an environment that is not ready or has expired cannot be reset, and an expired one cannot be entered', function (): void {
    $this->environment->forceFill(['expires_at' => now()->subMinute()])->save();

    sandboxActAs($this, sandboxPersonaUser($this->environment, 'CEO'), $this->sandboxId);

    $this->postJson(SANDBOX_API.'/current/reset')->assertStatus(409);
    $this->postJson(SANDBOX_API.'/current/persona', ['persona' => 'CFO', 'token_mode' => true])->assertStatus(409);

    expect($this->environment->refresh()->canReset())->toBeFalse();
});

test('the purge removes the expired environments with their data, tenants and persona users, keeps the live ones and never touches production', function (): void {
    $live = sandboxLaunch($this, DemoBlueprintCatalog::CODE_IT);
    $this->environment->forceFill(['expires_at' => now()->subMinute()])->save();
    $personaIds = array_column($this->environment->metadata['personas'], 'user_id');

    expect(app(PurgeExpiredSandboxesHandler::class)->handle(new PurgeExpiredSandboxesCommand))->toBe(1);

    $environment = $this->environment->refresh();

    expect($environment->status)->toBe(EnvironmentStatus::ExpiredPurged)
        ->and($environment->purged_at)->not->toBeNull()
        ->and($environment->access_token_hash)->toBeNull()
        ->and(DB::table('contacts')->where('tenant_id', $this->sandboxId)->count())->toBe(0)
        ->and(DB::table('tenant_user')->where('tenant_id', $this->sandboxId)->count())->toBe(0)
        ->and(User::query()->whereIn('id', $personaIds)->count())->toBe(0)
        ->and(Tenant::query()->whereKey($this->sandboxId)->exists())->toBeFalse()
        ->and(SandboxEnvironment::query()->findOrFail($live['id'])->status)->toBe(EnvironmentStatus::Ready)
        ->and(Tenant::query()->whereKey($this->production->id)->exists())->toBeTrue()
        ->and(DB::table('tenant_user')->where('tenant_id', $this->production->id)->where('user_id', $this->admin->id)->exists())->toBeTrue();

    // Idempotent: a second run finds nothing to do.
    expect(app(PurgeExpiredSandboxesHandler::class)->handle(new PurgeExpiredSandboxesCommand))->toBe(0);
});

test('the purge command and the build command are scheduled and the command line runs the purge', function (): void {
    $expressions = collect(app(Schedule::class)->events())->mapWithKeys(fn ($event): array => [$event->command => $event->expression]);
    $purge = $expressions->first(fn ($expression, $command) => str_contains((string) $command, 'sandbox:purge-expired'));
    $build = $expressions->first(fn ($expression, $command) => str_contains((string) $command, 'sandbox:build-snapshots'));

    expect($purge)->toBe('0 * * * *')->and($build)->not->toBeNull();

    $this->environment->forceFill(['expires_at' => now()->subHour()])->save();
    $this->artisan('sandbox:purge-expired')->assertSuccessful();

    expect($this->environment->refresh()->status)->toBe(EnvironmentStatus::ExpiredPurged);
});

test('a production tenant is never the target of a reset or a purge: the guard of the aggregate refuses it', function (): void {
    $environment = new SandboxEnvironment(['sandbox_tenant_id' => $this->production->id, 'source_production_tenant_id' => $this->production->id]);

    expect(fn () => $environment->validateNotProduction())->toThrow(SandboxException::class);
    expect(app(TenantContext::class)->getTenantId())->not->toBeNull();
});
