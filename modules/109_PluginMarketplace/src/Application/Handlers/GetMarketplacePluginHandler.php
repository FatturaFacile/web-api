<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Modules\PluginMarketplace\Application\Queries\CatalogPluginView;
use Modules\PluginMarketplace\Application\Queries\GetMarketplacePluginQuery;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;

/**
 * GetMarketplacePluginQuery: one catalog plugin with the installation state of the active company.
 */
final class GetMarketplacePluginHandler
{
    public function __construct(
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly TenantInstalledPluginRepository $installed,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function handle(GetMarketplacePluginQuery $query): CatalogPluginView
    {
        $manifest = $this->catalog->findByPluginId($query->pluginId)
            ?? throw PluginDomainException::because('plugin_not_found', ['plugin_id' => $query->pluginId], 404);
        $row = $this->installed->findByPluginId($query->pluginId);

        return new CatalogPluginView(
            $manifest,
            $row,
            $row !== null && SemVer::parse($manifest->version)->isGreaterThan(SemVer::parse($row->installed_version)),
        );
    }
}
