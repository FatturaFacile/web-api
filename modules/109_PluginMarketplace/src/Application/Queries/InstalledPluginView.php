<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Queries;

use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * An installed plugin with its catalog manifest (null if withdrawn from the catalog), masked settings and update flag.
 */
final readonly class InstalledPluginView
{
    /**
     * @param  array<string, mixed>  $maskedSettings
     */
    public function __construct(
        public TenantInstalledPlugin $installed,
        public ?MarketplacePluginManifest $manifest,
        public array $maskedSettings,
        public bool $updateAvailable,
    ) {}
}
