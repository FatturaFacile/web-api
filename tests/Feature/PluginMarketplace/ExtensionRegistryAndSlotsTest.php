<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PluginMarketplace\Application\Services\PluginExtensionRegistry;
use Modules\PluginMarketplace\Application\Services\PluginRuntime;
use Modules\PluginMarketplace\Domain\Contracts\IBankConnectorPlugin;
use Modules\PluginMarketplace\Domain\Contracts\IDashboardWidgetPlugin;
use Modules\PluginMarketplace\Domain\Contracts\PluginRuntimeContext;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Domain\Enums\PluginExtensionPoint;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

test('the registry resolves the enabled, healthy plugins that declared the extension point', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    plgInstall($this, 'ch.fatturafacile.postfinance-ebill', ['biller_id' => '41101000000012345', 'api_key' => 'pf-api-key-123456'])->assertCreated();

    $registry = app(PluginExtensionRegistry::class);

    $widgets = $registry->resolve(PluginExtensionPoint::DashboardWidget);
    $banks = $registry->resolve(PluginExtensionPoint::BankConnector);

    expect($widgets)->toHaveCount(1)->and($widgets[0]->pluginId())->toBe(PLG_TEST_PLUGIN_ID)->and($widgets[0]->handlerKey)->toBe('notes-widget')->and($widgets[0]->point)->toBe(PluginExtensionPoint::DashboardWidget)
        ->and($banks)->toHaveCount(1)->and($banks[0]->pluginId())->toBe('ch.fatturafacile.postfinance-ebill')
        ->and($registry->resolve(PluginExtensionPoint::FiscalRegime))->toBe([])
        ->and($registry->resolve(PluginExtensionPoint::PayrollExport))->toBe([]);

    $installed->forceFill(['is_enabled' => false])->save();

    expect($registry->resolve(PluginExtensionPoint::DashboardWidget))->toBe([]);
});

test('an open circuit hides the plugin from the registry until its cool-down has passed', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $installed->forceFill(['circuit_breaker_state' => CircuitState::Open, 'consecutive_failures' => 5, 'circuit_opened_at' => now()])->save();
    $registry = app(PluginExtensionRegistry::class);

    expect($registry->resolve(PluginExtensionPoint::DashboardWidget))->toBe([]);

    $this->travel(301)->seconds();

    expect($registry->resolve(PluginExtensionPoint::DashboardWidget))->toHaveCount(1);

    $installed->forceFill(['circuit_breaker_state' => CircuitState::HalfOpen])->save();

    expect($registry->resolve(PluginExtensionPoint::DashboardWidget))->toHaveCount(1);
});

test('invokeAll calls each resolved plugin through the sandbox with a typed handler', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(fn (PluginRuntimeContext $context, string $slot): array => [['id' => 'notes', 'type' => 'kpi', 'title_key' => 'widget_title', 'value' => $context->settings()['mode'].':'.$slot]]));

    $results = app(PluginExtensionRegistry::class)->invokeAll(
        PluginExtensionPoint::DashboardWidget,
        fn (IDashboardWidgetPlugin $plugin, PluginRuntime $runtime): array => $plugin->widgets($runtime, 'dashboard.widgets'),
    );

    expect($results)->toHaveCount(1)->and($results[0]->success)->toBeTrue()->and($results[0]->value[0]['value'])->toBe('basic:dashboard.widgets');

    $audit = PluginExecutionAudit::query()->firstOrFail();

    expect($audit->extension_point)->toBe('dashboard_widget')->and($audit->hook_event_name)->toBe('extension.dashboard_widget');
});

test('a handler that does not implement the contract of the point is a failure of that plugin', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', new class implements IBankConnectorPlugin
    {
        public function bankCode(): string
        {
            return 'x';
        }

        public function fetchStatement(PluginRuntimeContext $context, array $account, string $from, string $to): array
        {
            return [];
        }
    });

    $results = app(PluginExtensionRegistry::class)->invokeAll(PluginExtensionPoint::DashboardWidget, fn (object $plugin): string => 'never');

    expect($results[0]->success)->toBeFalse()->and($results[0]->error)->toContain('[contract_not_implemented]');
});

test('an exception of an extension point is isolated and counted', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(function (): array {
        throw new LogicException('widget crashed');
    }));

    $results = app(PluginExtensionRegistry::class)->invokeAll(PluginExtensionPoint::DashboardWidget, fn (IDashboardWidgetPlugin $plugin, PluginRuntime $runtime): array => $plugin->widgets($runtime, 'dashboard.widgets'));

    expect($results[0]->success)->toBeFalse()->and($results[0]->error)->toContain('LogicException: widget crashed')
        ->and(TenantInstalledPlugin::query()->whereKey($installed->id)->firstOrFail()->consecutive_failures)->toBe(1);
});

test('every extension point is bound to its typed contract', function (): void {
    expect(array_map(fn (PluginExtensionPoint $point): string => class_basename($point->contract()), PluginExtensionPoint::cases()))->toBe([
        'IFiscalRegimePlugin', 'IBankConnectorPlugin', 'ICarrierAdapterPlugin', 'IPayrollExportPlugin', 'IPosHardwareDriverPlugin', 'IDashboardWidgetPlugin',
    ]);
});

test('a UI slot returns the sanitised declarative widgets of the installed plugins', function (): void {
    plgSetUp($this, 'member');
    plgPublish();
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(fn (): array => [
        ['id' => 'count', 'type' => 'kpi', 'title_key' => 'widget_title', 'value' => 42, 'unit' => '<b>pcs</b>', 'html' => '<script>alert(1)</script>'],
        ['id' => 'list', 'type' => 'table', 'title_key' => 'widget_title', 'columns' => [['key' => 'a', 'label_key' => 'field_mode'], ['key' => 'Bad Key', 'label_key' => 'x']], 'rows' => [['a' => 'Total <b>12</b>', 'zzz' => 'hidden']]],
        ['id' => 'note', 'type' => 'text', 'title_key' => 'widget_title', 'text_key' => 'field_token'],
        ['id' => 'evil', 'type' => 'iframe', 'title_key' => 'widget_title'],
        ['id' => 'untitled', 'type' => 'kpi', 'title_key' => 'A literal sentence'],
        'not a widget',
    ]));

    // The member role cannot install; the administrator of the same company does it in the background.
    $admin = treasuryActor($this, 'admin');
    plgInstall($this)->assertCreated();
    treasuryActAs($this, $admin);
    $member = treasuryActor($this, 'member');
    treasuryActAs($this, $member);

    $data = $this->getJson(PLG_API.'/slots/dashboard.widgets')->assertOk()->assertJsonPath('data.slot', 'dashboard.widgets')->json('data.plugins');

    expect($data)->toHaveCount(1)
        ->and($data[0]['plugin_id'])->toBe(PLG_TEST_PLUGIN_ID)->and($data[0]['available'])->toBeTrue()->and($data[0]['i18n_prefix'])->toBe('PLG.com_example_invoice-notes.')
        ->and($data[0]['widgets'])->toHaveCount(3)
        ->and($data[0]['widgets'][0])->toBe(['id' => 'count', 'type' => 'kpi', 'title_key' => 'widget_title', 'value' => '42', 'unit' => 'pcs'])
        ->and($data[0]['widgets'][1]['columns'])->toBe([['key' => 'a', 'label_key' => 'field_mode']])
        ->and($data[0]['widgets'][1]['rows'])->toBe([['a' => 'Total 12']])
        ->and($data[0]['widgets'][2])->toBe(['id' => 'note', 'type' => 'text', 'title_key' => 'widget_title', 'text_key' => 'field_token']);
});

test('a failing plugin shows as unavailable in its slot and the other plugins still render', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(function (): array {
        throw new RuntimeException('slot crash');
    }));

    $data = $this->getJson(PLG_API.'/slots/dashboard.widgets')->assertOk()->json('data.plugins');

    expect($data)->toHaveCount(1)->and($data[0]['available'])->toBeFalse()->and($data[0]['widgets'])->toBe([]);
});

test('an unknown slot answers not found and a disabled plugin renders nothing', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    plgBind(PLG_TEST_PLUGIN_ID, 'notes-widget', plgWidgets(fn (): array => [['id' => 'x', 'type' => 'kpi', 'title_key' => 'widget_title', 'value' => 1]]));

    $this->getJson(PLG_API.'/slots/login.page')->assertNotFound()->assertJsonPath('code', 'slot_unknown');

    $installed->forceFill(['is_enabled' => false])->save();

    $this->getJson(PLG_API.'/slots/dashboard.widgets')->assertOk()->assertJsonCount(0, 'data.plugins');
});
