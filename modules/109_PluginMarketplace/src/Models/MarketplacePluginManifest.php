<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * A plugin of the marketplace catalog with its signed manifest (null tenant = published for every company, read-only for them).
 *
 * @property string $plugin_id
 * @property string $name
 * @property string $description
 * @property string $version
 * @property string $author
 * @property string $license
 * @property string $min_core_version
 * @property string|null $max_core_version
 * @property list<string> $required_permissions
 * @property list<string> $allowed_outbound_domains
 * @property array<string, mixed> $entry_points_json
 * @property array<string, mixed>|null $config_schema_json
 * @property string $package_sha256
 * @property string $signature_public_key
 * @property string $package_signature
 * @property bool $is_verified
 * @property string $category
 * @property string|null $readme
 * @property CarbonInterface $updated_at
 */
final class MarketplacePluginManifest extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'plugin_marketplace_manifests';

    protected function casts(): array
    {
        return [
            'required_permissions' => 'array',
            'allowed_outbound_domains' => 'array',
            'entry_points_json' => 'array',
            'config_schema_json' => 'array',
            'is_verified' => 'boolean',
        ];
    }

    /**
     * The manifest as the validator, the canonical digest and the signature verifier read it (plugin.json shape plus the signature fields).
     *
     * @return array<string, mixed>
     */
    public function toManifestArray(): array
    {
        return [
            'plugin_id' => $this->plugin_id,
            'name' => $this->name,
            'description' => $this->description,
            'version' => $this->version,
            'author' => $this->author,
            'license' => $this->license,
            'min_core_version' => $this->min_core_version,
            'max_core_version' => $this->max_core_version,
            'category' => $this->category,
            'required_permissions' => $this->required_permissions,
            'allowed_outbound_domains' => $this->allowed_outbound_domains,
            'entry_points' => $this->entry_points_json,
            'config_schema' => $this->config_schema_json,
            'package_sha256' => $this->package_sha256,
            'signature_public_key' => $this->signature_public_key,
            'package_signature' => $this->package_signature,
        ];
    }
}
