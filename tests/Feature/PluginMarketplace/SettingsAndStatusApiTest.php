<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

test('the settings are validated against the schema and stored encrypted', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['token' => 'second-token-99', 'mode' => 'advanced']])
        ->assertOk()->assertJsonPath('message', 'Configuration saved.')->assertJsonPath('data.settings', ['token' => '********', 'mode' => 'advanced']);

    expect(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json)->toBe(['token' => 'second-token-99', 'mode' => 'advanced'])
        ->and((string) DB::table('plugin_tenant_installed')->value('encrypted_settings_json'))->not->toContain('second-token-99');
});

test('a secret sent back as the mask keeps the stored value', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['token' => '********', 'mode' => 'advanced']])->assertOk();

    expect(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json)->toBe(['token' => 'tok-1234567890', 'mode' => 'advanced']);

    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['mode' => 'basic']])->assertOk();

    expect(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json['token'])->toBe('tok-1234567890');
});

test('invalid settings are refused and the stored ones stay', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['token' => 'x', 'mode' => 'turbo']])
        ->assertStatus(422)->assertJsonPath('code', 'settings_invalid')->assertJsonPath('context.count', 2);
    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', ['settings' => ['token' => 'tok-1234567890', 'extra' => true]])->assertStatus(422);
    $this->putJson(PLG_API.'/installed/'.$installed->id.'/settings', [])->assertStatus(422)->assertJsonValidationErrors(['settings']);

    expect(TenantInstalledPlugin::query()->firstOrFail()->encrypted_settings_json['token'])->toBe('tok-1234567890');
});

test('a plugin can be disabled and enabled again', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);

    $this->patchJson(PLG_API.'/installed/'.$installed->id.'/status', ['enabled' => false])->assertOk()->assertJsonPath('data.is_enabled', false)->assertJsonPath('message', 'Plugin disabled.');
    expect(TenantInstalledPlugin::query()->firstOrFail()->is_enabled)->toBeFalse();

    $this->patchJson(PLG_API.'/installed/'.$installed->id.'/status', ['enabled' => true])->assertOk()->assertJsonPath('data.is_enabled', true)->assertJsonPath('message', 'Plugin enabled.');
    $this->patchJson(PLG_API.'/installed/'.$installed->id.'/status', [])->assertStatus(422)->assertJsonValidationErrors(['enabled']);
});

test('enabling explicitly closes a tripped circuit breaker, disabling leaves it as it is', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $installed->forceFill(['circuit_breaker_state' => CircuitState::Open, 'consecutive_failures' => 5, 'circuit_opened_at' => now()])->save();

    $this->patchJson(PLG_API.'/installed/'.$installed->id.'/status', ['enabled' => false])->assertOk()->assertJsonPath('data.circuit_breaker_state', 'OPEN');
    $this->patchJson(PLG_API.'/installed/'.$installed->id.'/status', ['enabled' => true])->assertOk()
        ->assertJsonPath('data.circuit_breaker_state', 'CLOSED')->assertJsonPath('data.consecutive_failures', 0)->assertJsonPath('data.circuit_opened_at', null);
});

test('the administrator can reset a tripped circuit breaker', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $installed->forceFill(['circuit_breaker_state' => CircuitState::Open, 'consecutive_failures' => 7, 'circuit_opened_at' => now()])->save();

    $this->getJson(PLG_API.'/installed/'.$installed->id)->assertOk()->assertJsonPath('data.health', 'tripped')->assertJsonPath('data.consecutive_failures', 7);

    $this->postJson(PLG_API.'/installed/'.$installed->id.'/circuit-breaker/reset')->assertOk()
        ->assertJsonPath('message', 'Circuit breaker reset.')->assertJsonPath('data.health', 'healthy')->assertJsonPath('data.consecutive_failures', 0);

    $row = TenantInstalledPlugin::query()->firstOrFail();

    expect($row->circuit_breaker_state)->toBe(CircuitState::Closed)->and($row->circuit_opened_at)->toBeNull()->and($row->is_enabled)->toBeTrue();
});

test('the half open state is reported as recovering', function (): void {
    plgSetUp($this);
    plgPublish();
    $installed = plgInstalled($this);
    $installed->forceFill(['circuit_breaker_state' => CircuitState::HalfOpen, 'consecutive_failures' => 5, 'circuit_opened_at' => now()->subMinutes(10)])->save();

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonPath('data.0.health', 'recovering')->assertJsonPath('data.0.circuit_breaker_state', 'HALF_OPEN');
});

test('an installed plugin withdrawn from the catalog is still listed', function (): void {
    plgSetUp($this);
    $manifest = plgPublish();
    plgInstalled($this);
    DB::table('plugin_marketplace_manifests')->where('id', $manifest->id)->update(['deleted_at' => now()]);

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonPath('data.0.plugin_id', PLG_TEST_PLUGIN_ID)->assertJsonPath('data.0.name', null)->assertJsonPath('data.0.settings', []);
});

test('unknown installations answer not found', function (): void {
    plgSetUp($this);
    $missing = '018f0000-0000-7000-8000-000000000000';

    $this->getJson(PLG_API.'/installed/'.$missing)->assertNotFound()->assertJsonPath('code', 'not_installed');
    $this->putJson(PLG_API.'/installed/'.$missing.'/settings', ['settings' => ['a' => 1]])->assertNotFound();
    $this->patchJson(PLG_API.'/installed/'.$missing.'/status', ['enabled' => true])->assertNotFound();
    $this->postJson(PLG_API.'/installed/'.$missing.'/circuit-breaker/reset')->assertNotFound();
    $this->postJson(PLG_API.'/installed/'.$missing.'/upgrade', ['accepted_permissions' => [], 'accepted_domains' => []])->assertNotFound();
});
