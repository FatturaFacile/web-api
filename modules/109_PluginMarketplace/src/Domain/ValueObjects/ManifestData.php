<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\ValueObjects;

use Modules\PluginMarketplace\Domain\Enums\PluginPermission;

/**
 * A validated plugin.json: the declared identity, scopes, outbound hosts, entry points and configuration schema.
 */
final readonly class ManifestData
{
    /**
     * @param  list<PluginPermission>  $requiredPermissions
     * @param  list<string>  $allowedOutboundDomains
     * @param  array<string, mixed>  $entryPoints
     * @param  array<string, mixed>|null  $configSchema
     */
    public function __construct(
        public string $pluginId,
        public string $name,
        public string $description,
        public string $version,
        public string $author,
        public string $license,
        public string $minCoreVersion,
        public ?string $maxCoreVersion,
        public string $category,
        public array $requiredPermissions,
        public array $allowedOutboundDomains,
        public array $entryPoints,
        public ?array $configSchema,
    ) {}

    /**
     * @return list<string>
     */
    public function permissionValues(): array
    {
        return array_map(static fn (PluginPermission $permission): string => $permission->value, $this->requiredPermissions);
    }

    /**
     * @return array<string, mixed> the plugin.json shape
     */
    public function toArray(): array
    {
        return [
            'plugin_id' => $this->pluginId,
            'name' => $this->name,
            'description' => $this->description,
            'version' => $this->version,
            'author' => $this->author,
            'license' => $this->license,
            'min_core_version' => $this->minCoreVersion,
            'max_core_version' => $this->maxCoreVersion,
            'category' => $this->category,
            'required_permissions' => $this->permissionValues(),
            'allowed_outbound_domains' => $this->allowedOutboundDomains,
            'entry_points' => $this->entryPoints,
            'config_schema' => $this->configSchema,
        ];
    }
}
