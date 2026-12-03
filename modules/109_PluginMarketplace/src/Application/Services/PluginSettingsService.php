<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Services\PluginConfigSchemaValidator;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

/**
 * Validates the settings of a plugin against its configuration JSON schema and prepares them for the encrypted column; masks the secrets for the client.
 */
final class PluginSettingsService
{
    public function __construct(private readonly PluginConfigSchemaValidator $schemas) {}

    /**
     * Incoming values merged over the stored ones (a secret sent back as the mask keeps its stored value), completed with the schema defaults and validated.
     *
     * @param  array<string, mixed>  $incoming
     * @param  array<string, mixed>  $stored
     * @return array<string, mixed>
     *
     * @throws PluginDomainException settings_not_supported, settings_invalid
     */
    public function prepare(MarketplacePluginManifest $manifest, array $incoming, array $stored = []): array
    {
        $schema = $manifest->config_schema_json;

        if ($schema === null) {
            if ($incoming !== []) {
                throw PluginDomainException::because('settings_not_supported', ['plugin_id' => $manifest->plugin_id]);
            }

            return [];
        }

        $values = $this->schemas->applyDefaults($schema, $this->schemas->mergeSecrets($schema, $incoming, $stored));
        $errors = $this->schemas->validate($schema, $values);

        if ($errors !== []) {
            throw PluginDomainException::because('settings_invalid', ['count' => count($errors), 'errors' => $errors]);
        }

        return $values;
    }

    /**
     * @param  array<string, mixed>|null  $stored
     * @return array<string, mixed>
     */
    public function masked(MarketplacePluginManifest $manifest, ?array $stored): array
    {
        $schema = $manifest->config_schema_json;

        return $schema === null ? [] : $this->schemas->mask($schema, $stored ?? []);
    }
}
