<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Application\Commands\ProvisionPrePopulatedDemoTenantCommand;
use Modules\SandboxProvisioning\Application\Handlers\ProvisionPrePopulatedDemoTenantHandler;
use Modules\SandboxProvisioning\Application\Services\TenantCloner;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

require_once __DIR__.'/SandboxSupport.php';

beforeEach(function (): void {
    sandboxSetUp($this);
});

test('the public catalog serves the blueprints, the personas and the localized texts from the database in every language', function (): void {
    foreach (['it' => 'Prova la Demo Live (CH / IT)', 'en' => 'Try the Live Demo (CH / IT)', 'de' => 'Live-Demo testen (CH / IT)', 'fr' => 'Essayez la démo en direct (CH / IT)'] as $locale => $title) {
        $response = $this->getJson(DEMO_API.'/catalog?locale='.$locale)->assertOk()
            ->assertJsonPath('data.locale', $locale);

        expect($response->json('data.texts')['launcher.title'])->toBe($title)
            ->and(array_column($response->json('data.blueprints'), 'code'))->toBe([DemoBlueprintCatalog::CODE_CH, DemoBlueprintCatalog::CODE_IT, DemoBlueprintCatalog::CODE_HOLDING])
            ->and($response->json('data.blueprints.0.personas'))->toHaveCount(7)
            ->and($response->json('data.blueprints.0.title'))->not->toBe('');
    }
});

test('the catalog needs no session and the texts of the launcher come from demo_ui_contents, not from the frontend', function (): void {
    DB::table('demo_ui_contents')->where('content_key', 'launcher.title')->where('locale', 'it')->update(['text' => 'Titolo cambiato dal database']);

    auth()->forgetGuards();

    $this->getJson(DEMO_API.'/catalog?locale=it')->assertOk();

    expect($this->getJson(DEMO_API.'/catalog?locale=it')->json('data.texts')['launcher.title'])->toBe('Titolo cambiato dal database');
});

test('a one-click launch provisions the Swiss demo under fifteen seconds with seven personas and a cloned snapshot', function (): void {
    $launched = sandboxLaunch($this, DemoBlueprintCatalog::CODE_CH);

    expect($launched['access_token'])->toBeString()->not->toBe('')
        ->and($launched['status'])->toBe('ready')
        ->and($launched['badge_code'])->toBe('DEMO_CH')
        ->and($launched['provisioning_duration_ms'])->toBeLessThan(15000)
        ->and($launched['personas'])->toHaveCount(7)
        ->and($launched['sinkhole']['active'])->toBeTrue();

    $environment = SandboxEnvironment::query()->findOrFail($launched['id']);
    $template = DemoSeedBlueprint::query()->where('code', DemoBlueprintCatalog::CODE_CH)->firstOrFail();

    expect($environment->status)->toBe(EnvironmentStatus::Ready)
        ->and($environment->expires_at->diffInHours(now(), true))->toBeGreaterThan(22)
        ->and($environment->sandbox_tenant_id)->not->toBe($template->template_tenant_id)
        ->and(sandboxContactCount($environment->sandbox_tenant_id))->toBe(6)
        ->and(array_keys($environment->metadata['personas']))->toBe(DemoPersona::codes());

    $tenant = Tenant::query()->findOrFail($environment->sandbox_tenant_id);

    expect($tenant->settings['sandbox']['role'])->toBe('sandbox')
        ->and($tenant->settings['sandbox']['environment_id'])->toBe($environment->id)
        ->and($tenant->name)->toBe('Ticino Precision SA')
        ->and($tenant->default_currency)->toBe('CHF');

    // The copy shares no id with the template and every row carries the new tenant.
    $templateIds = DB::table('contacts')->where('tenant_id', $template->template_tenant_id)->pluck('id')->all();
    $cloneIds = DB::table('contacts')->where('tenant_id', $environment->sandbox_tenant_id)->pluck('id')->all();

    expect(array_intersect($templateIds, $cloneIds))->toBe([])
        ->and(sandboxContactCount((string) $template->template_tenant_id))->toBe(6);
});

test('the persona users are members of the sandbox with the roles of the persona map and an unusable password', function (): void {
    $launched = sandboxLaunch($this, DemoBlueprintCatalog::CODE_IT);
    $environment = SandboxEnvironment::query()->findOrFail($launched['id']);

    foreach (DemoPersona::cases() as $persona) {
        $userId = $environment->metadata['personas'][$persona->value]['user_id'];
        $membership = DB::table('tenant_user')->where('tenant_id', $environment->sandbox_tenant_id)->where('user_id', $userId)->first();

        expect($membership->role)->toBe($persona->role());
    }

    $email = $environment->metadata['personas']['CEO']['email'];

    expect($email)->toEndWith('@sandbox.invalid');

    $this->postJson('/api/v1/auth/login', ['email' => $email, 'password' => 'password', 'token_mode' => true])->assertStatus(401);
});

test('the access token opens the status and the session of the environment, and nothing else does', function (): void {
    $launched = sandboxLaunch($this);
    $id = $launched['id'];
    $token = $launched['access_token'];

    $this->getJson(DEMO_API.'/environments/'.$id)->assertForbidden();
    $this->withHeader('X-Demo-Access-Token', 'wrong-token')->getJson(DEMO_API.'/environments/'.$id)->assertForbidden();
    $this->withHeader('X-Demo-Access-Token', $token)->getJson(DEMO_API.'/environments/'.$id)->assertOk()->assertJsonPath('data.status', 'ready');
    $this->withHeader('X-Demo-Access-Token', $token)->getJson(DEMO_API.'/environments/'.fake()->uuid())->assertForbidden();

    $session = $this->withHeader('X-Demo-Access-Token', $token)->postJson(DEMO_API.'/environments/'.$id.'/session', ['persona' => 'CFO', 'token_mode' => true])->assertOk();

    expect($session->json('data.token'))->toBeString()
        ->and($session->json('data.user.email'))->toStartWith('cfo.')
        ->and($session->json('data.active_tenant.role'))->toBe('accountant')
        ->and($session->json('data.sandbox.active_persona'))->toBe('CFO')
        ->and($session->json('data.sandbox.badge_code'))->toBe('DEMO_CH');
});

test('an unknown blueprint is a validation error and a failing provisioning ends failed with its partial data removed and no internals leaked', function (): void {
    $this->postJson(DEMO_API.'/environments', ['blueprint_code' => 'nope'])->assertStatus(422);

    app()->bind(TenantCloner::class, static function (): never {
        throw new RuntimeException('SQLSTATE secret internals');
    });

    $launched = sandboxLaunch($this, DemoBlueprintCatalog::CODE_IT);
    $environment = SandboxEnvironment::query()->findOrFail($launched['id']);

    expect($launched['status'])->toBe('failed')
        ->and(json_encode($launched))->not->toContain('SQLSTATE')
        ->and($environment->failure_reason)->toContain('SQLSTATE')
        ->and(Tenant::query()->whereKey($environment->sandbox_tenant_id)->exists())->toBeFalse()
        ->and(DB::table('users')->where('email', 'like', '%@sandbox.invalid')->whereIn('id', array_column((array) $environment->metadata['personas'], 'user_id'))->exists())->toBeFalse();

    $this->withHeader('X-Demo-Access-Token', $launched['access_token'])->postJson(DEMO_API.'/environments/'.$environment->id.'/session', ['token_mode' => true])->assertStatus(403);
});

test('the two-country holding provisions both companies, links them and shares the personas', function (): void {
    $launched = sandboxLaunch($this, DemoBlueprintCatalog::CODE_HOLDING);
    $environment = SandboxEnvironment::query()->findOrFail($launched['id']);

    expect($launched['badge_code'])->toBe('HOLDING_CH_IT')
        ->and($launched['status'])->toBe('ready')
        ->and($launched['linked_tenants'])->toHaveCount(2)
        ->and(array_column($launched['linked_tenants'], 'country'))->toBe(['CH', 'IT'])
        ->and(array_column($launched['linked_tenants'], 'role'))->toBe(['parent', 'subsidiary'])
        ->and($this->linked)->toBe([$environment->tenantIds()[0], $environment->tenantIds()[1]])
        ->and($environment->metadata['group_links'])->toBe(['ownership_percent' => 100, 'intercompany_invoices' => 3]);

    foreach ($environment->tenantIds() as $tenantId) {
        expect(sandboxContactCount($tenantId))->toBe(6)
            ->and(DB::table('tenant_user')->where('tenant_id', $tenantId)->count())->toBe(7)
            ->and(Tenant::query()->findOrFail($tenantId)->settings['sandbox']['environment_id'])->toBe($environment->id);
    }

    expect(Tenant::query()->findOrFail($environment->tenantIds()[0])->default_currency)->toBe('CHF')
        ->and(Tenant::query()->findOrFail($environment->tenantIds()[1])->default_currency)->toBe('EUR');
});

test('the provisioning handler leaves an environment that is not provisioning untouched and the launch is throttled per address', function (): void {
    $launched = sandboxLaunch($this);
    $environment = SandboxEnvironment::query()->findOrFail($launched['id']);
    $tenants = Tenant::query()->count();

    app(ProvisionPrePopulatedDemoTenantHandler::class)->handle(new ProvisionPrePopulatedDemoTenantCommand($environment->id));

    expect(Tenant::query()->count())->toBe($tenants);

    config(['sandbox_demo.launch_per_hour' => 2]);

    $this->postJson(DEMO_API.'/environments', ['blueprint_code' => DemoBlueprintCatalog::CODE_CH])->assertStatus(202);
    $this->postJson(DEMO_API.'/environments', ['blueprint_code' => DemoBlueprintCatalog::CODE_CH])->assertStatus(429);
});
