<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\TransferPricing\Domain\Services\CostClassifier;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\BenchmarkCorridor;
use Modules\TransferPricing\Models\CountryFileDossier;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use Modules\TransferPricing\Models\InternalTransfer;
use Modules\TransferPricing\Models\ResponsibilityCenter;
use Modules\TransferPricing\Models\RunInvoice;
use Modules\TransferPricing\Policies\TransferPricingPolicy;

/**
 * Mod 226 — responsibility center accounting (cost / revenue / profit / investment centers with ROCE and ROI), OECD transfer pricing and the CH-IT
 * intercompany management fee engine (cost plus allocation with certified drivers, mirrored active / passive invoices through the intercompany
 * engine, arm's length corridor monitor with year-end adjustment) and the benefit test / country file dossier (Issue #472).
 */
final class TransferPricingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(CostClassifier::class, static fn (): CostClassifier => new CostClassifier(
            (array) config('transfer_pricing.shareholder_keywords', []),
            (array) config('transfer_pricing.pass_through_keywords', []),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'transfer-pricing');

        foreach ([
            ResponsibilityCenter::class, InternalTransfer::class, IntercompanyAgreement::class, BenchmarkCorridor::class, AllocationRun::class,
            AllocationRunLine::class, RunInvoice::class, CountryFileDossier::class,
        ] as $model) {
            Gate::policy($model, TransferPricingPolicy::class);
        }
    }
}
