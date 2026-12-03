<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;
use Modules\PluginMarketplace\Models\PluginAppliedMigration;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

/**
 * Version 1.1.0 of the test plugin: one more declarative migration (a column of the notes table and a second table), one more setting and a new text.
 *
 * @return array<string, mixed>
 */
function plgVersion11(): array
{
    $manifest = plgValidManifest(['version' => '1.1.0']);
    $prefix = PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID);
    $manifest['entry_points']['migrations'][] = [
        'key' => 'add_priority_and_tags',
        'version' => '1.1.0',
        'operations' => [
            ['op' => 'add_column', 'table' => $prefix.'notes', 'column' => ['name' => 'priority', 'type' => 'integer']],
            ['op' => 'create_table', 'table' => $prefix.'tags', 'columns' => [['name' => 'label', 'type' => 'string', 'length' => 60]]],
        ],
    ];
    $manifest['entry_points']['localization']['en']['widget_title'] = 'Invoice notes (v1.1)';
    $manifest['config_schema']['properties']['limit'] = ['type' => 'integer', 'minimum' => 1, 'maximum' => 100, 'default' => 20];

    return $manifest;
}

test('an upgrade runs only the newer migrations, keeps the encrypted settings and refreshes the texts', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $prefix = PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID);

    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['token' => 'tok-1234567890', 'mode' => 'advanced']])->assertOk();
    plgPublish(plgVersion11());

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonPath('data.0.update_available', true)->assertJsonPath('data.0.catalog_version', '1.1.0');

    $data = $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertOk()->assertJsonPath('message', 'Plugin upgraded.')->json('data');

    expect($data['installed_version'])->toBe('1.1.0')
        ->and($data['update_available'])->toBeFalse()
        ->and($data['settings'])->toBe(['token' => '********', 'mode' => 'advanced', 'limit' => 20])
        ->and(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json)->toBe(['token' => 'tok-1234567890', 'mode' => 'advanced', 'limit' => 20])
        ->and(Schema::hasColumn($prefix.'notes', 'priority'))->toBeTrue()
        ->and(Schema::hasTable($prefix.'tags'))->toBeTrue()
        ->and(PluginAppliedMigration::query()->orderBy('migration_key')->pluck('migration_key')->all())->toBe(['add_priority_and_tags', 'create_notes'])
        ->and(DB::table('translations')->where('tenant_id', $this->tenant->id)->where('locale', 'en')->where('key', PluginIdentity::translationPrefix(PLG_TEST_PLUGIN_ID).'widget_title')->value('value'))->toBe('Invoice notes (v1.1)');
});

test('an upgrade can add values for the new settings', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    plgPublish(plgVersion11());

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID) + ['settings' => ['limit' => 50]])->assertOk()->assertJsonPath('data.settings.limit', 50);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'upgrade_not_newer');
});

test('an upgrade closes a tripped circuit breaker', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $installed->forceFill(['circuit_breaker_state' => CircuitState::Open, 'consecutive_failures' => 5, 'circuit_opened_at' => now()])->save();
    plgPublish(plgVersion11());

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertOk()
        ->assertJsonPath('data.circuit_breaker_state', 'CLOSED')->assertJsonPath('data.consecutive_failures', 0);
});

test('the same or an older version is not an upgrade', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'upgrade_not_newer');

    $older = plgValidManifest(['version' => '0.9.0']);
    $older['entry_points']['migrations'][0]['version'] = '0.9.0';
    plgPublish($older);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'upgrade_not_newer');
});

test('a new major version needs the acceptance of the breaking change', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    plgPublish(['version' => '2.0.0']);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'upgrade_breaking_not_accepted');
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID) + ['accept_breaking' => true])->assertOk()->assertJsonPath('data.installed_version', '2.0.0');
});

test('an upgrade needs a new consent when the plugin asks for more', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $old = plgConsent(PLG_TEST_PLUGIN_ID);

    $wider = plgValidManifest(['version' => '1.2.0', 'required_permissions' => ['ReadInvoices', 'ReadGlEntries', 'RenderDashboardWidgets', 'OutboundHttpDomains'], 'allowed_outbound_domains' => ['api.example.com', 'cdn.example.com']]);
    plgPublish($wider);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', $old)->assertStatus(422)->assertJsonPath('code', 'consent_permissions_mismatch');
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', ['accepted_permissions' => $wider['required_permissions'], 'accepted_domains' => ['api.example.com']])->assertStatus(422)->assertJsonPath('code', 'consent_domains_mismatch');
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', ['accepted_permissions' => $wider['required_permissions'], 'accepted_domains' => $wider['allowed_outbound_domains']])
        ->assertOk()->assertJsonPath('data.granted_permissions', $wider['required_permissions'])->assertJsonPath('data.allowed_outbound_domains', $wider['allowed_outbound_domains']);
});

test('an upgrade to a tampered or incompatible version is refused and the installed version stays', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    plgPublish(['version' => '1.1.0'], tamper: fn (array $manifest): array => [...$manifest, 'package_signature' => '']);
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'package_unsigned');

    plgPublish(['version' => '1.2.0', 'min_core_version' => '50.0.0']);
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'core_version_incompatible');

    expect(TenantInstalledPlugin::query()->firstOrFail()->installed_version)->toBe('1.0.0');
});

test('an upgrade whose new schema rejects the stored settings is refused', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    $next = plgValidManifest(['version' => '1.1.0']);
    $next['config_schema']['required'][] = 'region';
    $next['config_schema']['properties']['region'] = ['type' => 'string', 'enum' => ['ch', 'it']];
    plgPublish($next);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID))->assertStatus(422)->assertJsonPath('code', 'settings_invalid');
    $this->postJson(PLG_API.'/installed/'.$installed->id.'/upgrade', plgConsent(PLG_TEST_PLUGIN_ID) + ['settings' => ['region' => 'ch']])->assertOk()->assertJsonPath('data.settings.region', 'ch');
});
