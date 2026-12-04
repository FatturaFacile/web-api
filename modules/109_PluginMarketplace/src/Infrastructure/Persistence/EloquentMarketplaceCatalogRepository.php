<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Infrastructure\Persistence;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

final class EloquentMarketplaceCatalogRepository implements MarketplaceCatalogRepository
{
    public function findByPluginId(string $pluginId): ?MarketplacePluginManifest
    {
        return MarketplacePluginManifest::query()->where('plugin_id', $pluginId)->first();
    }

    public function paginate(array $filters, int $perPage, int $page): LengthAwarePaginator
    {
        $query = MarketplacePluginManifest::query()->orderByDesc('is_verified')->orderBy('name');

        if (filled($filters['category'] ?? null)) {
            $query->where('category', $filters['category']);
        }

        if (isset($filters['verified'])) {
            $query->where('is_verified', (bool) $filters['verified']);
        }

        if (filled($filters['search'] ?? null)) {
            // LOWER() and an explicit ESCAPE keep the search identical on SQLite and PostgreSQL (no ILIKE).
            $term = '%'.mb_strtolower(str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], trim((string) $filters['search']))).'%';
            $query->where(static function ($inner) use ($term): void {
                foreach (['name', 'description', 'plugin_id', 'author'] as $column) {
                    $inner->orWhereRaw('LOWER('.$column.") LIKE ? ESCAPE '\\'", [$term]);
                }
            });
        }

        if (isset($filters['installed'])) {
            $installed = TenantInstalledPlugin::query()->select('plugin_id');
            $filters['installed'] ? $query->whereIn('plugin_id', $installed) : $query->whereNotIn('plugin_id', $installed);
        }

        return $query->paginate($perPage, ['*'], 'page', $page);
    }
}
