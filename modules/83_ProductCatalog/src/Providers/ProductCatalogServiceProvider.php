<?php

declare(strict_types=1);

namespace Modules\ProductCatalog\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Inventory\Contracts\KitExplosionResolver;
use Modules\ProductCatalog\Policies\CatalogPolicy;
use Modules\ProductCatalog\Services\InventoryKitExplosionAdapter;

/**
 * Mod 052 — product catalog: variants, kits, multi-unit packaging, CH / IT customs and tax classification, bulk import / export
 * (Issue #248).
 */
final class ProductCatalogServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // The warehouse flows (reservation, pick lists, waves) explode phantom kits through the catalog.
        $this->app->singleton(KitExplosionResolver::class, InventoryKitExplosionAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Gate::define(CatalogPolicy::ABILITY, [CatalogPolicy::class, 'access']);
    }
}
