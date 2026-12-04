<?php

declare(strict_types=1);

use Modules\PluginMarketplace\Domain\Services\PluginPackageSigner;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;

const PLG_TEST_PLUGIN_ID = 'com.example.invoice-notes';

/**
 * A valid plugin.json of the plugin framework tests: one hook, one typed extension point, one UI slot, one declarative migration, a localization bundle
 * and a configuration schema with a secret.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function plgValidManifest(array $overrides = []): array
{
    $id = (string) ($overrides['plugin_id'] ?? PLG_TEST_PLUGIN_ID);

    return array_replace([
        'plugin_id' => $id,
        'name' => 'Invoice Notes',
        'description' => 'Adds notes to issued invoices and shows a counter card on the dashboard.',
        'version' => '1.0.0',
        'author' => 'Example Developer',
        'license' => 'MIT',
        'min_core_version' => '1.0.0',
        'max_core_version' => null,
        'category' => 'productivity',
        'required_permissions' => ['ReadInvoices', 'RenderDashboardWidgets', 'OutboundHttpDomains'],
        'allowed_outbound_domains' => ['api.example.com'],
        'entry_points' => [
            'hooks' => [['event' => 'invoice.issued', 'handler' => 'invoice-hook']],
            'ui_slots' => [['slot' => 'dashboard.widgets', 'handler' => 'notes-widget']],
            'extension_points' => [['point' => 'dashboard_widget', 'handler' => 'notes-widget']],
            'migrations' => [[
                'key' => 'create_notes',
                'version' => '1.0.0',
                'operations' => [[
                    'op' => 'create_table',
                    'table' => PluginIdentity::tablePrefix($id).'notes',
                    'columns' => [
                        ['name' => 'invoice_id', 'type' => 'uuid', 'nullable' => true, 'index' => true],
                        ['name' => 'note', 'type' => 'text', 'nullable' => true],
                    ],
                ]],
            ]],
            'localization' => [
                'en' => ['widget_title' => 'Invoice notes', 'field_token' => 'Access token', 'field_mode' => 'Mode'],
                'it-CH' => ['widget_title' => 'Note sulle fatture', 'field_token' => 'Token di accesso', 'field_mode' => 'Modalità'],
                'de-CH' => ['widget_title' => 'Rechnungsnotizen', 'field_token' => 'Zugriffstoken', 'field_mode' => 'Modus'],
                'fr-CH' => ['widget_title' => 'Notes de facture', 'field_token' => 'Jeton d\'accès', 'field_mode' => 'Mode'],
                'it-IT' => ['widget_title' => 'Note sulle fatture', 'field_token' => 'Token di accesso', 'field_mode' => 'Modalità'],
            ],
        ],
        'config_schema' => [
            'type' => 'object',
            'required' => ['token'],
            'properties' => [
                'token' => ['type' => 'string', 'title' => 'field_token', 'minLength' => 8, 'x-secret' => true],
                'mode' => ['type' => 'string', 'title' => 'field_mode', 'enum' => ['basic', 'advanced'], 'default' => 'basic'],
            ],
        ],
    ], $overrides);
}

/**
 * The manifest signed with a throw-away Ed25519 key pair derived from a test seed.
 *
 * @param  array<string, mixed>  $manifest
 * @return array<string, mixed> the manifest with package_sha256, signature_public_key and package_signature
 */
function plgSignedManifest(array $manifest, string $seed = 'plugin-framework-tests'): array
{
    $signer = new PluginPackageSigner;

    return $manifest + $signer->sign($manifest, $signer->keyPair($seed)['secret']);
}
