<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PluginMarketplace\Domain\Services\PluginConfigSchemaValidator;
use Modules\PluginMarketplace\Domain\Services\PluginManifestValidator;
use Modules\PluginMarketplace\Domain\Services\PluginSignatureVerifier;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

test('the sample catalog lists verified plugins before community ones', function (): void {
    plgSetUp($this);

    $data = $this->getJson(PLG_API.'/catalog')->assertOk()->assertJsonPath('meta.total', 5)->json('data');

    expect(array_column($data, 'plugin_id'))->toBe([
        'ch.fatturafacile.postfinance-ebill',
        'it.fatturafacile.sdi-connector',
        'ch.fatturafacile.swisspost-logistics',
        'ch.fatturafacile.swissdec-payroll',
        'community.fatturafacile.revenue-widgets',
    ]);
    expect(array_column($data, 'is_verified'))->toBe([true, true, true, true, false]);
});

test('every seeded manifest is valid, signed and compatible', function (): void {
    plgSetUp($this);

    $validator = new PluginManifestValidator(new PluginConfigSchemaValidator);
    $verifier = new PluginSignatureVerifier;

    foreach (MarketplacePluginManifest::query()->get() as $manifest) {
        expect($validator->errors($manifest->toManifestArray()))->toBe([], $manifest->plugin_id)
            ->and($verifier->isValid($manifest->toManifestArray()))->toBeTrue($manifest->plugin_id);
    }
});

test('the catalog can be filtered by category, verification and search term', function (): void {
    plgSetUp($this);

    $this->getJson(PLG_API.'/catalog?category=payroll')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.plugin_id', 'ch.fatturafacile.swissdec-payroll');
    $this->getJson(PLG_API.'/catalog?verified=false')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.plugin_id', 'community.fatturafacile.revenue-widgets');
    $this->getJson(PLG_API.'/catalog?verified=true')->assertOk()->assertJsonPath('meta.total', 4);
    $this->getJson(PLG_API.'/catalog?search=POSTFINANCE')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(PLG_API.'/catalog?search=sistema+di+interscambio')->assertOk()->assertJsonPath('data.0.plugin_id', 'it.fatturafacile.sdi-connector');
    $this->getJson(PLG_API.'/catalog?search=100%25')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(PLG_API.'/catalog?category=logistics&verified=false')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the catalog is paginated', function (): void {
    plgSetUp($this);

    $first = $this->getJson(PLG_API.'/catalog?per_page=2&page=1')->assertOk()->assertJsonPath('meta.per_page', 2)->assertJsonPath('meta.last_page', 3)->json('data');
    $last = $this->getJson(PLG_API.'/catalog?per_page=2&page=3')->assertOk()->json('data');

    expect($first)->toHaveCount(2)->and($last)->toHaveCount(1);
});

test('the installed filter and the installation state follow the company', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);

    $this->getJson(PLG_API.'/catalog?installed=true')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.plugin_id', PLG_TEST_PLUGIN_ID)
        ->assertJsonPath('data.0.installed.installed_version', '1.0.0')->assertJsonPath('data.0.update_available', false);
    $this->getJson(PLG_API.'/catalog?installed=false')->assertOk()->assertJsonPath('meta.total', 5);

    plgPublish(['version' => '1.1.0']);

    $this->getJson(PLG_API.'/catalog/'.PLG_TEST_PLUGIN_ID)->assertOk()->assertJsonPath('data.update_available', true)->assertJsonPath('data.version', '1.1.0');
});

test('a plugin detail carries scopes with their risk, hosts, extension points, hooks, slots and the README', function (): void {
    plgSetUp($this);

    $data = $this->getJson(PLG_API.'/catalog/ch.fatturafacile.postfinance-ebill')->assertOk()->json('data');

    expect($data['required_permissions'])->toContain(['scope' => 'ReadInvoices', 'risk' => 'low'], ['scope' => 'ReadBankTransactions', 'risk' => 'medium'])
        ->and($data['allowed_outbound_domains'])->toBe(['ebill.postfinance.ch', 'api.postfinance.ch'])
        ->and($data['extension_points'])->toBe(['bank_connector'])
        ->and($data['hooks'])->toBe(['invoice.issued'])
        ->and($data['has_migrations'])->toBeTrue()
        ->and($data['locales'])->toBe(['it-CH', 'it-IT', 'de-CH', 'fr-CH', 'en'])
        ->and($data['readme'])->toContain('PostFinance eBill')
        ->and($data['i18n_prefix'])->toBe('PLG.ch_fatturafacile_postfinance-ebill.')
        ->and($data['signing_key_fingerprint'])->toHaveLength(16)
        ->and($data['config_schema']['properties']['api_key']['x-secret'])->toBeTrue();

    $this->getJson(PLG_API.'/catalog/ch.unknown.plugin-x')->assertNotFound()->assertJsonPath('code', 'plugin_not_found');
});

test('the catalog is for owners and administrators only', function (): void {
    plgSetUp($this, 'accountant');

    $this->getJson(PLG_API.'/catalog')->assertForbidden();
    $this->getJson(PLG_API.'/installed')->assertForbidden();
    $this->getJson(PLG_API.'/executions')->assertForbidden();
});

test('a visitor without a session is refused', function (): void {
    $this->getJson(PLG_API.'/catalog')->assertUnauthorized();
});

test('messages come from the seeded dictionary', function (): void {
    plgSetUp($this);

    expect($this->getJson(PLG_API.'/catalog')->json('message'))->toBe('List loaded.');
});
