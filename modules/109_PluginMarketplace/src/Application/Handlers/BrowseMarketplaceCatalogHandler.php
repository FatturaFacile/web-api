<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\PluginMarketplace\Application\Queries\BrowseMarketplaceCatalogQuery;
use Modules\PluginMarketplace\Application\Queries\CatalogPluginView;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

/**
 * BrowseMarketplaceCatalogQuery: a page of catalog plugins decorated with the installation state of the active company.
 */
final class BrowseMarketplaceCatalogHandler
{
    public function __construct(
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly TenantInstalledPluginRepository $installed,
    ) {}

    /**
     * @return LengthAwarePaginator<int, CatalogPluginView>
     */
    public function handle(BrowseMarketplaceCatalogQuery $query): LengthAwarePaginator
    {
        $page = $this->catalog->paginate(
            ['category' => $query->category, 'search' => $query->search, 'verified' => $query->verified, 'installed' => $query->installed],
            $query->perPage,
            $query->page,
        );
        $installed = $this->installed->all()->keyBy('plugin_id');

        $views = collect($page->items())->map(static function (MarketplacePluginManifest $manifest) use ($installed): CatalogPluginView {
            $row = $installed->get($manifest->plugin_id);

            return new CatalogPluginView(
                $manifest,
                $row,
                $row !== null && SemVer::parse($manifest->version)->isGreaterThan(SemVer::parse($row->installed_version)),
            );
        });

        return new LengthAwarePaginator($views->values(), $page->total(), $page->perPage(), $page->currentPage());
    }
}
