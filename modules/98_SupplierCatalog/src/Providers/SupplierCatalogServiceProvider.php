<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Providers;

use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\SupplierCatalog\Console\AlertExpiringOriginDocumentsCommand;
use Modules\SupplierCatalog\Contracts\PreferentialOriginPolicy;
use Modules\SupplierCatalog\Infrastructure\FreeTradeAgreementOriginPolicy;
use Modules\SupplierCatalog\Models\CatalogImport;
use Modules\SupplierCatalog\Models\DiscountMatrix;
use Modules\SupplierCatalog\Models\EtimCategoryMapping;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;
use Modules\SupplierCatalog\Models\PriceDiffItem;
use Modules\SupplierCatalog\Models\PriceDiffReport;
use Modules\SupplierCatalog\Models\SupplierOriginDocument;
use Modules\SupplierCatalog\Models\SupplierOriginStatus;
use Modules\SupplierCatalog\Policies\SupplierCatalogPolicy;

/**
 * Mod 205 — universal supplier price list importer (BMEcat, METEL, ELDAS, DATANORM, CSV/XLSX), virtual ETIM catalogue, multi-supplier
 * price comparison with best-buy order split (lowest cost, fastest, single supplier, lowest landed cost with the preferential origin),
 * ETIM class to category mapping, proofs of origin with expiry alerts, just-in-time product promotion and price diff margin protection
 * (Issue #451).
 */
final class SupplierCatalogServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(PreferentialOriginPolicy::class, FreeTradeAgreementOriginPolicy::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CatalogImport::class, ExternalCatalogItem::class, DiscountMatrix::class, PriceDiffReport::class, PriceDiffItem::class, EtimCategoryMapping::class, SupplierOriginStatus::class, SupplierOriginDocument::class] as $model) {
            Gate::policy($model, SupplierCatalogPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([AlertExpiringOriginDocumentsCommand::class]);
        }

        $this->callAfterResolving(Schedule::class, function (Schedule $schedule): void {
            $schedule->command('supplier-catalog:alert-expiring-origin-documents')->dailyAt('05:10')->withoutOverlapping()->onOneServer();
        });
    }
}
