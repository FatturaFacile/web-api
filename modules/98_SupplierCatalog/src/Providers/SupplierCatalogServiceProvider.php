<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\SupplierCatalog\Models\CatalogImport;
use Modules\SupplierCatalog\Models\DiscountMatrix;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;
use Modules\SupplierCatalog\Models\PriceDiffItem;
use Modules\SupplierCatalog\Models\PriceDiffReport;
use Modules\SupplierCatalog\Policies\SupplierCatalogPolicy;

/**
 * Mod 205 — universal supplier price list importer (BMEcat, METEL, ELDAS, DATANORM, CSV/XLSX), virtual ETIM catalogue, multi-supplier
 * price comparison with best-buy order split, just-in-time product promotion and price diff margin protection (Issue #451).
 */
final class SupplierCatalogServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CatalogImport::class, ExternalCatalogItem::class, DiscountMatrix::class, PriceDiffReport::class, PriceDiffItem::class] as $model) {
            Gate::policy($model, SupplierCatalogPolicy::class);
        }
    }
}
