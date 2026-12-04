<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;
use Modules\PluginMarketplace\Models\PluginAppliedMigration;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

test('installing a catalog plugin stores it enabled with a closed circuit and the consented scopes', function (): void {
    plgSetUp($this);
    plgPublish();

    $data = plgInstall($this)->assertCreated()->assertJsonPath('message', 'Plugin installed.')->json('data');

    expect($data['plugin_id'])->toBe(PLG_TEST_PLUGIN_ID)
        ->and($data['installed_version'])->toBe('1.0.0')
        ->and($data['is_enabled'])->toBeTrue()
        ->and($data['circuit_breaker_state'])->toBe('CLOSED')
        ->and($data['health'])->toBe('healthy')
        ->and($data['consecutive_failures'])->toBe(0)
        ->and($data['granted_permissions'])->toBe(['ReadInvoices', 'RenderDashboardWidgets', 'OutboundHttpDomains'])
        ->and($data['update_available'])->toBeFalse();

    $row = TenantInstalledPlugin::query()->firstOrFail();

    expect($row->tenant_id)->toBe($this->tenant->id)->and($row->installed_by_user_id)->toBe((string) $this->actor->id);
});

test('the settings are encrypted at rest and the secrets never leave the API', function (): void {
    plgSetUp($this);
    plgPublish();

    $data = plgInstall($this, PLG_TEST_PLUGIN_ID, ['token' => 'tok-1234567890'])->assertCreated()->json('data');

    expect($data['settings'])->toBe(['token' => '********', 'mode' => 'basic']);

    $raw = (string) DB::table('plugin_tenant_installed')->value('encrypted_settings_json');

    expect($raw)->not->toContain('tok-1234567890')->and($raw)->not->toContain('basic')
        ->and(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json)->toBe(['token' => 'tok-1234567890', 'mode' => 'basic']);

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonMissingPath('data.0.encrypted_settings_json')->assertJsonPath('data.0.settings.token', '********');
});

test('the declarative migration creates the plugin table once and records itself', function (): void {
    plgSetUp($this);
    plgPublish();

    $table = PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID).'notes';
    expect(Schema::hasTable($table))->toBeFalse();

    plgInstall($this)->assertCreated();

    expect(Schema::hasTable($table))->toBeTrue()
        ->and(Schema::hasColumns($table, ['id', 'tenant_id', 'invoice_id', 'note', 'created_at', 'updated_at']))->toBeTrue()
        ->and(PluginAppliedMigration::query()->where('plugin_id', PLG_TEST_PLUGIN_ID)->pluck('migration_key')->all())->toBe(['create_notes']);
});

test('the localization bundle is registered for the company in the four languages and cannot touch core texts', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstall($this)->assertCreated();

    $prefix = PluginIdentity::translationPrefix(PLG_TEST_PLUGIN_ID);
    $rows = DB::table('translations')->where('tenant_id', $this->tenant->id)->where('group', 'PLG')->get();

    expect($rows->pluck('locale')->unique()->sort()->values()->all())->toBe(['de', 'en', 'fr', 'it'])
        ->and($rows->every(fn (object $row): bool => str_starts_with($row->key, $prefix)))->toBeTrue()
        ->and($rows->where('locale', 'de')->firstWhere('key', $prefix.'widget_title')->value)->toBe('Rechnungsnotizen')
        ->and($rows->where('locale', 'fr')->firstWhere('key', $prefix.'widget_title')->value)->toBe('Notes de facture')
        ->and($rows->where('locale', 'it')->firstWhere('key', $prefix.'field_token')->value)->toBe('Token di accesso')
        ->and($rows->where('locale', 'en')->firstWhere('key', $prefix.'widget_title')->value)->toBe('Invoice notes')
        ->and(DB::table('translations')->where('tenant_id', $this->otherTenant->id)->where('group', 'PLG')->count())->toBe(0);
});

test('the consent must match the requested scopes and hosts exactly', function (): void {
    plgSetUp($this);
    plgPublish();
    $consent = plgConsent(PLG_TEST_PLUGIN_ID);

    $this->postJson(PLG_API.'/installed', ['plugin_id' => PLG_TEST_PLUGIN_ID, 'settings' => ['token' => 'tok-1234567890'], 'accepted_permissions' => ['ReadInvoices'], 'accepted_domains' => $consent['accepted_domains']])
        ->assertStatus(422)->assertJsonPath('code', 'consent_permissions_mismatch');
    $this->postJson(PLG_API.'/installed', ['plugin_id' => PLG_TEST_PLUGIN_ID, 'settings' => ['token' => 'tok-1234567890'], 'accepted_permissions' => $consent['accepted_permissions'], 'accepted_domains' => []])
        ->assertStatus(422)->assertJsonPath('code', 'consent_domains_mismatch');
    $this->postJson(PLG_API.'/installed', ['plugin_id' => PLG_TEST_PLUGIN_ID, 'settings' => ['token' => 'tok-1234567890'], 'accepted_permissions' => [...$consent['accepted_permissions'], 'WriteGlEntries'], 'accepted_domains' => $consent['accepted_domains']])
        ->assertStatus(422)->assertJsonPath('code', 'consent_permissions_mismatch');

    expect(TenantInstalledPlugin::query()->count())->toBe(0);
});

test('the consent fields are required', function (): void {
    plgSetUp($this);
    plgPublish();

    $this->postJson(PLG_API.'/installed', ['plugin_id' => PLG_TEST_PLUGIN_ID])->assertStatus(422)->assertJsonValidationErrors(['accepted_permissions', 'accepted_domains']);
    $this->postJson(PLG_API.'/installed', [])->assertStatus(422)->assertJsonValidationErrors(['plugin_id']);
});

test('a plugin that is not in the catalog cannot be installed', function (): void {
    plgSetUp($this);

    $this->postJson(PLG_API.'/installed', ['plugin_id' => 'com.example.unknown-plugin', 'accepted_permissions' => [], 'accepted_domains' => []])
        ->assertNotFound()->assertJsonPath('code', 'plugin_not_found');
});

test('a tampered manifest is refused and nothing is installed', function (): void {
    plgSetUp($this);
    $manifest = plgPublish();

    // The registry row is changed after it was signed: one more scope and one more host.
    DB::table('plugin_marketplace_manifests')->where('id', $manifest->id)->update([
        'required_permissions' => json_encode([...$manifest->required_permissions, 'WriteGlEntries']),
        'allowed_outbound_domains' => json_encode([...$manifest->allowed_outbound_domains, 'evil.example.net']),
    ]);

    $this->postJson(PLG_API.'/installed', ['plugin_id' => PLG_TEST_PLUGIN_ID, 'settings' => ['token' => 'tok-1234567890'], 'accepted_permissions' => [...$manifest->required_permissions, 'WriteGlEntries'], 'accepted_domains' => [...$manifest->allowed_outbound_domains, 'evil.example.net']])
        ->assertStatus(422)->assertJsonPath('code', 'package_checksum_mismatch');

    expect(TenantInstalledPlugin::query()->count())->toBe(0)
        ->and(Schema::hasTable(PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID).'notes'))->toBeFalse();
});

test('an unsigned package is refused', function (): void {
    plgSetUp($this);
    plgPublish(tamper: fn (array $manifest): array => [...$manifest, 'package_signature' => '']);

    plgInstall($this)->assertStatus(422)->assertJsonPath('code', 'package_unsigned');
});

test('a package whose signature belongs to another key is refused', function (): void {
    plgSetUp($this);
    plgPublish(tamper: function (array $manifest): array {
        $other = plgSignedManifest(plgValidManifest(), 'another-publisher');

        return [...$manifest, 'package_signature' => $other['package_signature']];
    });

    plgInstall($this)->assertStatus(422)->assertJsonPath('code', 'package_signature_invalid');
});

test('a package with an invalid public key is refused', function (): void {
    plgSetUp($this);
    plgPublish(tamper: fn (array $manifest): array => [...$manifest, 'signature_public_key' => 'AAAA']);

    plgInstall($this)->assertStatus(422)->assertJsonPath('code', 'package_public_key_invalid');
});

test('a manifest that breaks the specification is refused even when signed', function (): void {
    plgSetUp($this);
    plgPublish(['allowed_outbound_domains' => ['*.example.com']]);

    $response = plgInstall($this)->assertStatus(422)->assertJsonPath('code', 'manifest_invalid');

    expect(array_column($response->json('context.errors'), 'rule'))->toContain('domain_wildcard');
});

test('a plugin made for another core version is refused', function (): void {
    plgSetUp($this);
    plgPublish(['min_core_version' => '99.0.0']);

    plgInstall($this)->assertStatus(422)->assertJsonPath('code', 'core_version_incompatible')->assertJsonPath('context.min_core_version', '99.0.0');
});

test('invalid initial settings are refused with the failing fields', function (): void {
    plgSetUp($this);
    plgPublish();

    $missing = plgInstall($this, PLG_TEST_PLUGIN_ID, [])->assertStatus(422)->assertJsonPath('code', 'settings_invalid');
    expect($missing->json('context.errors'))->toBe([['path' => 'settings.token', 'rule' => 'required']]);

    $short = plgInstall($this, PLG_TEST_PLUGIN_ID, ['token' => 'short'])->assertStatus(422);
    expect($short->json('context.errors'))->toBe([['path' => 'settings.token', 'rule' => 'min_length']]);

    plgInstall($this, PLG_TEST_PLUGIN_ID, ['token' => 'tok-1234567890', 'mode' => 'turbo'])->assertStatus(422);
    plgInstall($this, PLG_TEST_PLUGIN_ID, ['token' => 'tok-1234567890', 'unknown' => 1])->assertStatus(422);

    expect(TenantInstalledPlugin::query()->count())->toBe(0);
});

test('a plugin without a settings schema refuses settings', function (): void {
    plgSetUp($this);
    plgPublish(['config_schema' => null]);

    plgInstall($this, PLG_TEST_PLUGIN_ID, ['token' => 'x'])->assertStatus(422)->assertJsonPath('code', 'settings_not_supported');
    plgInstall($this, PLG_TEST_PLUGIN_ID, [])->assertCreated()->assertJsonPath('data.settings', []);
});

test('a plugin is installed once per company', function (): void {
    plgSetUp($this);
    plgPublish();

    plgInstall($this)->assertCreated();
    plgInstall($this)->assertStatus(409)->assertJsonPath('code', 'already_installed');

    expect(TenantInstalledPlugin::query()->count())->toBe(1);
});

test('the sample catalog plugins install with their own consent and settings', function (): void {
    plgSetUp($this);

    plgInstall($this, 'ch.fatturafacile.postfinance-ebill', ['biller_id' => '41101000000012345', 'api_key' => 'pf-api-key-123456'])->assertCreated()
        ->assertJsonPath('data.settings.api_key', '********')->assertJsonPath('data.settings.environment', 'test')->assertJsonPath('data.settings.send_reminders', true);
    plgInstall($this, 'ch.fatturafacile.swissdec-payroll', ['company_uid' => 'CHE-123.456.789', 'certificate_password' => 'cert-pass-1'])->assertCreated()
        ->assertJsonPath('data.settings.declaration_year', 2027);
    plgInstall($this, 'ch.fatturafacile.swissdec-payroll', ['company_uid' => 'CHE-123', 'certificate_password' => 'cert-pass-1'])->assertStatus(409);
    plgInstall($this, 'community.fatturafacile.revenue-widgets', [])->assertCreated()->assertJsonPath('data.is_verified', false);

    expect(TenantInstalledPlugin::query()->count())->toBe(3)
        ->and(Schema::hasTable(PluginIdentity::tablePrefix('ch.fatturafacile.postfinance-ebill').'ebill_submissions'))->toBeTrue();
});
