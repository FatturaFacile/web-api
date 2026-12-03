<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\PluginMarketplace\Application\Services\PluginExtensionRegistry;
use Modules\PluginMarketplace\Application\Services\PluginHookDispatcher;
use Modules\PluginMarketplace\Domain\Contracts\PluginRuntimeContext;
use Modules\PluginMarketplace\Domain\Enums\PluginExtensionPoint;
use Modules\PluginMarketplace\Domain\Enums\PluginHook;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

/**
 * Company A installs the test plugin; the session then switches to an administrator of company B.
 */
function plgAsOtherCompany(object $test): void
{
    $other = treasuryActor($test, 'admin', $test->otherTenant);
    treasuryActAs($test, $other, $test->otherTenant);
}

test('the plugins installed by one company are invisible to another', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    plgAsOtherCompany($this);

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(PLG_API.'/installed/'.$installed->id)->assertNotFound()->assertJsonPath('code', 'not_installed');
    $this->getJson(PLG_API.'/catalog?installed=true')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(PLG_API.'/catalog/'.PLG_TEST_PLUGIN_ID)->assertOk()->assertJsonPath('data.installed', null);
});

test('another company cannot configure, toggle, reset or upgrade a plugin it does not own', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $before = TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json;

    plgAsOtherCompany($this);

    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['token' => 'hijacked-token-1']])->assertNotFound();
    $this->patchJson(PLG_API.'/installed/'.$installed->id.'/status', ['enabled' => false])->assertNotFound();
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/circuit-breaker/reset')->assertNotFound();
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertNotFound();

    $row = DB::table('plugin_tenant_installed')->where('id', $installed->id)->first();
    app(TenantContext::class)->setTenant($this->tenant);

    expect((bool) $row->is_enabled)->toBeTrue()
        ->and(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json)->toBe($before);
});

test('each company installs its own copy with its own settings and its own translations', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);

    plgAsOtherCompany($this);
    plgInstall($this, PLG_TEST_PLUGIN_ID, ['token' => 'company-b-token-1'])->assertCreated();

    $rows = DB::table('plugin_tenant_installed')->orderBy('created_at')->get();

    expect($rows)->toHaveCount(2)->and($rows->pluck('tenant_id')->unique()->all())->toHaveCount(2);

    $prefix = PluginIdentity::translationPrefix(PLG_TEST_PLUGIN_ID);

    foreach ([$this->tenant->id, $this->otherTenant->id] as $tenantId) {
        expect(DB::table('translations')->where('tenant_id', $tenantId)->where('group', 'PLG')->where('key', $prefix.'widget_title')->count())->toBe(4);
    }

    // Disabling it for company B leaves company A running.
    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonCount(1, 'data');
    $idB = $this->getJson(PLG_API.'/installed')->json('data.0.id');
    $this->patchJson(PLG_API.'/installed/'.$idB.'/status', ['enabled' => false])->assertOk();

    treasuryActAs($this, $this->actor, $this->tenant);

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonPath('data.0.is_enabled', true)->assertJsonPath('data.0.settings.token', '********');
    expect(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json['token'])->toBe('tok-1234567890');
});

test('hooks and extension points run only the plugins of the active company', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);

    $calls = [];
    plgBind(PLG_TEST_PLUGIN_ID, 'invoice-hook', plgHook(function (PluginRuntimeContext $context) use (&$calls): void {
        $calls[] = $context->tenantId();
    }));
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(fn (): array => []));

    plgAsOtherCompany($this);

    expect(app(PluginHookDispatcher::class)->dispatch(PluginHook::InvoiceIssued, []))->toBe([])
        ->and(app(PluginExtensionRegistry::class)->resolve(PluginExtensionPoint::DashboardWidget))->toBe([])
        ->and($calls)->toBe([]);

    treasuryActAs($this, $this->actor, $this->tenant);

    expect(app(PluginHookDispatcher::class)->dispatch(PluginHook::InvoiceIssued, []))->toHaveCount(1)
        ->and($calls)->toBe([$this->tenant->id])
        ->and(app(PluginExtensionRegistry::class)->resolve(PluginExtensionPoint::DashboardWidget))->toHaveCount(1);
});

test('the execution audit of one company is not readable by another', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'invoice-hook', plgHook(function (): void {
        throw new RuntimeException('private failure of company A');
    }));
    app(PluginHookDispatcher::class)->dispatch(PluginHook::InvoiceIssued, []);

    $this->getJson(PLG_API.'/executions')->assertOk()->assertJsonPath('meta.total', 1);

    plgAsOtherCompany($this);

    $response = $this->getJson(PLG_API.'/executions')->assertOk()->assertJsonPath('meta.total', 0);

    expect($response->getContent())->not->toContain('private failure')
        ->and(PluginExecutionAudit::query()->count())->toBe(0);
});

test('the slot widgets of one company never show the plugins of another', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(fn (): array => [['id' => 'w', 'type' => 'kpi', 'title_key' => 'widget_title', 'value' => 3]]));

    $this->getJson(PLG_API.'/slots/dashboard.widgets')->assertOk()->assertJsonCount(1, 'data.plugins');

    plgAsOtherCompany($this);

    $this->getJson(PLG_API.'/slots/dashboard.widgets')->assertOk()->assertJsonCount(0, 'data.plugins');
});
