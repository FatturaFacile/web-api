<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Repositories;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

/**
 * Read access to the signed catalog of plugin manifests.
 */
interface MarketplaceCatalogRepository
{
    public function findByPluginId(string $pluginId): ?MarketplacePluginManifest;

    /**
     * @param  array{category?: string|null, search?: string|null, verified?: bool|null, installed?: bool|null}  $filters
     * @return LengthAwarePaginator<int, MarketplacePluginManifest>
     */
    public function paginate(array $filters, int $perPage, int $page): LengthAwarePaginator;
}
