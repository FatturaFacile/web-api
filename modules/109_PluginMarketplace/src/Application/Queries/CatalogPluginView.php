<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Queries;

use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * A catalog plugin seen by a company: its manifest and, when installed, the installed row with the update flag.
 */
final readonly class CatalogPluginView
{
    public function __construct(
        public MarketplacePluginManifest $manifest,
        public ?TenantInstalledPlugin $installed,
        public bool $updateAvailable,
    ) {}
}
