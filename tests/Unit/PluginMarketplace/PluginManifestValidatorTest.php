<?php

declare(strict_types=1);

use Modules\PluginMarketplace\Domain\Enums\PluginPermission;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Services\PluginConfigSchemaValidator;
use Modules\PluginMarketplace\Domain\Services\PluginManifestValidator;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;

require_once __DIR__.'/PluginManifestFixture.php';

/**
 * @param  array<string, mixed>  $manifest
 * @return list<string>
 */
function plgRules(array $manifest): array
{
    return array_map(static fn (array $error): string => $error['rule'], (new PluginManifestValidator(new PluginConfigSchemaValidator))->errors($manifest));
}

test('a complete manifest is valid and normalised', function (): void {
    $validator = new PluginManifestValidator(new PluginConfigSchemaValidator);
    $data = $validator->validate(plgValidManifest(['allowed_outbound_domains' => ['https://API.Example.com']]));

    expect($data->pluginId)->toBe(PLG_TEST_PLUGIN_ID)
        ->and($data->allowedOutboundDomains)->toBe(['api.example.com'])
        ->and($data->requiredPermissions)->toContain(PluginPermission::OutboundHttpDomains)
        ->and($data->permissionValues())->toBe(['ReadInvoices', 'RenderDashboardWidgets', 'OutboundHttpDomains'])
        ->and(plgRules(plgValidManifest()))->toBe([]);
});

test('the plugin id must be a reverse-DNS name', function (): void {
    foreach (['invoice-notes', 'example.notes', 'Com.Example.Notes', 'com..example.notes', 'com.example.-notes', 'com.example.'.str_repeat('a', 120)] as $id) {
        expect(plgRules(plgValidManifest(['plugin_id' => $id])))->toContain('plugin_id_format', $id);
    }

    expect(PluginIdentity::isValidId('ch.fatturafacile.postfinance-ebill'))->toBeTrue();
});

test('versions, license and category are checked', function (): void {
    $rules = plgRules(plgValidManifest(['version' => '1.0', 'min_core_version' => 'x', 'license' => 'WTFPL', 'category' => 'games']));

    expect($rules)->toContain('semver', 'license_unknown', 'category_unknown')
        ->and(plgRules(plgValidManifest(['min_core_version' => '2.0.0', 'max_core_version' => '1.0.0'])))->toContain('core_range_inverted');
});

test('only known scopes are accepted and each once', function (): void {
    expect(plgRules(plgValidManifest(['required_permissions' => ['ReadInvoices', 'RootAccess', 'OutboundHttpDomains']])))->toContain('permission_unknown')
        ->and(plgRules(plgValidManifest(['required_permissions' => ['ReadInvoices', 'ReadInvoices', 'RenderDashboardWidgets', 'OutboundHttpDomains']])))->toContain('permission_duplicate');
});

test('outbound domains are strict HTTPS hostnames', function (): void {
    expect(plgRules(plgValidManifest(['allowed_outbound_domains' => ['*.example.com']])))->toContain('domain_wildcard')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => ['*']])))->toContain('domain_wildcard')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => ['http://api.example.com']])))->toContain('domain_not_https')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => ['10.0.0.5']])))->toContain('domain_ip_literal')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => ['api.example.com:8443']])))->toContain('domain_invalid')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => ['api.example.com/path']])))->toContain('domain_invalid')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => ['localhost']])))->toContain('domain_invalid');
});

test('the outbound scope and the host list go together', function (): void {
    expect(plgRules(plgValidManifest(['required_permissions' => ['ReadInvoices', 'RenderDashboardWidgets']])))->toContain('outbound_scope_required')
        ->and(plgRules(plgValidManifest(['allowed_outbound_domains' => []])))->toContain('outbound_domains_required');
});

test('hooks, slots and extension points need their scope and a known name', function (): void {
    $manifest = plgValidManifest();
    $manifest['required_permissions'] = ['OutboundHttpDomains'];

    expect(plgRules($manifest))->toContain('hook_permission_missing', 'slot_permission_missing', 'extension_permission_missing');

    $manifest = plgValidManifest();
    $manifest['entry_points']['hooks'] = [['event' => 'invoice.deleted', 'handler' => 'x']];
    $manifest['entry_points']['ui_slots'] = [['slot' => 'login.page', 'handler' => 'notes-widget']];
    $manifest['entry_points']['extension_points'] = [['point' => 'payment_gateway', 'handler' => 'notes-widget']];

    expect(plgRules($manifest))->toContain('hook_unknown', 'slot_unknown', 'extension_point_unknown');

    $manifest = plgValidManifest();
    $manifest['entry_points']['hooks'] = [['event' => 'invoice.issued', 'handler' => 'Bad Handler!']];

    expect(plgRules($manifest))->toContain('handler_invalid');
});

test('a manifest without any entry point is refused', function (): void {
    $manifest = plgValidManifest();
    $manifest['entry_points'] = ['localization' => $manifest['entry_points']['localization']];

    expect(plgRules($manifest))->toContain('entry_points_empty');
});

test('plugin migrations are declarative and confined to the plugin tables', function (): void {
    $manifest = plgValidManifest();
    $manifest['entry_points']['migrations'][0]['operations'] = [
        ['op' => 'create_table', 'table' => 'users', 'columns' => [['name' => 'a', 'type' => 'string']]],
        ['op' => 'drop_table', 'table' => PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID).'notes'],
        ['op' => 'add_column', 'table' => PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID).'notes', 'column' => ['name' => 'tenant_id', 'type' => 'string']],
        ['op' => 'add_column', 'table' => PluginIdentity::tablePrefix(PLG_TEST_PLUGIN_ID).'notes', 'column' => ['name' => 'blob', 'type' => 'binary']],
        ['op' => 'create_table', 'table' => PluginIdentity::tablePrefix('com.other.plugin').'notes', 'columns' => [['name' => 'a', 'type' => 'string']]],
    ];

    expect(plgRules($manifest))->toContain('migration_table_namespace', 'migration_operation_unsupported', 'migration_column_name', 'migration_column_type');

    $future = plgValidManifest();
    $future['entry_points']['migrations'][0]['version'] = '9.0.0';

    expect(plgRules($future))->toContain('migration_version');
});

test('the localization bundle accepts the regional locales and rejects the rest', function (): void {
    $manifest = plgValidManifest();
    $manifest['entry_points']['localization'] = ['es-ES' => ['a' => 'b'], 'en' => ['Bad Key' => 'x'], 'de-CH' => []];

    expect(plgRules($manifest))->toContain('localization_locale', 'localization_entry');
});

test('the configuration schema is checked with the manifest', function (): void {
    $manifest = plgValidManifest();
    $manifest['config_schema']['properties']['broken'] = ['type' => 'object'];

    expect(plgRules($manifest))->toContain('schema_type_unsupported');
});

test('validate throws one error with every violation in the context', function (): void {
    $validator = new PluginManifestValidator(new PluginConfigSchemaValidator);

    try {
        $validator->validate(plgValidManifest(['version' => 'nope', 'license' => 'WTFPL']));
        $this->fail('The invalid manifest was accepted.');
    } catch (PluginDomainException $error) {
        expect($error->errorCode())->toBe('manifest_invalid')
            ->and($error->context()['count'])->toBe(2)
            ->and(array_column($error->context()['errors'], 'path'))->toContain('version', 'license');
    }
});
