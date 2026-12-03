<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Modules\PluginMarketplace\Domain\Enums\PluginExtensionPoint;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * An active, circuit-healthy plugin that implements an extension point for the current company.
 */
final readonly class ResolvedExtension
{
    public function __construct(
        public PluginExtensionPoint $point,
        public string $handlerKey,
        public TenantInstalledPlugin $installed,
        public MarketplacePluginManifest $manifest,
    ) {}

    public function pluginId(): string
    {
        return $this->installed->plugin_id;
    }
}
