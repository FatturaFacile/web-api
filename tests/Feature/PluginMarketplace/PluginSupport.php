<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\PluginMarketplaceCatalogSeeder;
use Database\Seeders\PluginMarketplaceDictionarySeeder;
use Illuminate\Testing\TestResponse;
use Modules\PluginMarketplace\Application\Services\PluginHandlerRegistry;
use Modules\PluginMarketplace\Domain\Contracts\IDashboardWidgetPlugin;
use Modules\PluginMarketplace\Domain\Contracts\PluginHookHandler;
use Modules\PluginMarketplace\Domain\Contracts\PluginRuntimeContext;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

require_once __DIR__.'/../Treasury/TreasurySupport.php';
require_once __DIR__.'/../../Unit/PluginMarketplace/PluginManifestFixture.php';

const PLG_API = '/api/v1/plugins';

/**
 * Builders of the plugin framework tests (Mod 106): two companies, an administrator signed in, the dictionary and the sample catalog, signed manifests of the
 * tests published into the catalog, installations driven through the API and handlers bound to the sandbox. The clock stands on Monday 1 March 2027.
 */
function plgSetUp(object $test, string $role = 'admin'): void
{
    $test->travelTo('2027-03-01 09:00:00');
    $test->tenant = Tenant::create(['name' => 'Officina '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Officina Meccanica Srl', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Altra Officina', 'legal_name' => 'Altra Officina Sagl', 'country' => 'CH', 'default_currency' => 'CHF']);
    (new PluginMarketplaceDictionarySeeder)->run();
    (new PluginMarketplaceCatalogSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * Publishes a signed manifest of the tests into the global catalog (a new version of a plugin replaces the row of its plugin id).
 *
 * @param  array<string, mixed>  $overrides  plugin.json fields
 */
function plgPublish(array $overrides = [], string $signingSeed = 'plugin-framework-tests', bool $verified = true, ?callable $tamper = null): MarketplacePluginManifest
{
    $manifest = plgSignedManifest(plgValidManifest($overrides), $signingSeed);

    if ($tamper !== null) {
        $manifest = $tamper($manifest);
    }

    $context = app(TenantContext::class);

    return $context->runWithoutTenant(fn (): MarketplacePluginManifest => $context->runAsGlobal(fn (): MarketplacePluginManifest => MarketplacePluginManifest::query()->updateOrCreate(
        ['plugin_id' => $manifest['plugin_id']],
        [
            'name' => $manifest['name'],
            'description' => $manifest['description'],
            'version' => $manifest['version'],
            'author' => $manifest['author'],
            'license' => $manifest['license'],
            'min_core_version' => $manifest['min_core_version'],
            'max_core_version' => $manifest['max_core_version'],
            'required_permissions' => $manifest['required_permissions'],
            'allowed_outbound_domains' => $manifest['allowed_outbound_domains'],
            'entry_points_json' => $manifest['entry_points'],
            'config_schema_json' => $manifest['config_schema'],
            'package_sha256' => $manifest['package_sha256'],
            'signature_public_key' => $manifest['signature_public_key'],
            'package_signature' => $manifest['package_signature'],
            'is_verified' => $verified,
            'category' => $manifest['category'],
            'readme' => 'README of '.$manifest['name'],
        ],
    )));
}

/**
 * The consent payload that matches what a manifest requests.
 *
 * @return array{accepted_permissions: list<string>, accepted_domains: list<string>}
 */
function plgConsent(string $pluginId): array
{
    $manifest = MarketplacePluginManifest::query()->where('plugin_id', $pluginId)->firstOrFail();

    return ['accepted_permissions' => $manifest->required_permissions, 'accepted_domains' => $manifest->allowed_outbound_domains];
}

/**
 * @param  array<string, mixed>  $settings
 */
function plgInstall(object $test, string $pluginId = PLG_TEST_PLUGIN_ID, array $settings = ['token' => 'tok-1234567890']): TestResponse
{
    return $test->postJson(PLG_API.'/installed', ['plugin_id' => $pluginId, 'settings' => $settings] + plgConsent($pluginId));
}

/**
 * Installs the test plugin through the API and returns the installed row.
 */
function plgInstalled(object $test, string $pluginId = PLG_TEST_PLUGIN_ID): TenantInstalledPlugin
{
    plgInstall($test, $pluginId)->assertCreated();

    return TenantInstalledPlugin::query()->where('plugin_id', $pluginId)->firstOrFail();
}

/**
 * Binds a handler to the sandbox registry for a plugin and handler key.
 */
function plgBind(string $pluginId, string $handlerKey, object $handler): void
{
    app(PluginHandlerRegistry::class)->register($pluginId, $handlerKey, static fn (): object => $handler);
}

/**
 * A hook handler that runs the closure `fn (PluginRuntimeContext $context, string $hook, array $payload)`.
 */
function plgHook(Closure $work): PluginHookHandler
{
    return new class($work) implements PluginHookHandler
    {
        public function __construct(private readonly Closure $work) {}

        public function handle(PluginRuntimeContext $context, string $hook, array $payload): void
        {
            ($this->work)($context, $hook, $payload);
        }
    };
}

/**
 * A dashboard widget plugin whose widgets come from the closure `fn (PluginRuntimeContext $context, string $slot): array`.
 */
function plgWidgets(Closure $work): IDashboardWidgetPlugin
{
    return new class($work) implements IDashboardWidgetPlugin
    {
        public function __construct(private readonly Closure $work) {}

        public function widgets(PluginRuntimeContext $context, string $slot): array
        {
            return ($this->work)($context, $slot);
        }
    };
}
