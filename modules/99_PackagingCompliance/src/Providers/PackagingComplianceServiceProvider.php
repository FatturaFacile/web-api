<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Providers;

use App\Contracts\DocumentEnvironmentalLineContributor;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PackagingCompliance\Application\Services\InvoiceEnvironmentalLineContributor;
use Modules\PackagingCompliance\Application\Services\PackagingDictionary;
use Modules\PackagingCompliance\Application\Services\RtiDepositRegimeAdapter;
use Modules\PackagingCompliance\Console\ReconcileUnreturnedContainersCommand;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use Modules\PackagingCompliance\Models\EnvironmentalDeclaration;
use Modules\PackagingCompliance\Models\PackagingTariff;
use Modules\PackagingCompliance\Models\PartnerEnvironmentalProfile;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;
use Modules\PackagingCompliance\Policies\PackagingCompliancePolicy;
use Modules\ReturnableTransportItems\Contracts\DepositVatRegimeResolver;

/**
 * Mod 151 — packaging, returnable containers (EPAL, deposits art. 15 DPR 633/72 / art. 18 LIVA) and environmental contributions (CONAI in Italy, SWICO / SENS /
 * INOBAT / VetroSwiss in Switzerland) with their periodic declarations (Issue #397).
 */
final class PackagingComplianceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(PackagingDictionary::class);
        $this->app->bind(DocumentEnvironmentalLineContributor::class, InvoiceEnvironmentalLineContributor::class);
        $this->app->bind(DepositVatRegimeResolver::class, RtiDepositRegimeAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'packaging-compliance');

        foreach ([
            PackagingTariff::class, ProductPackagingSpec::class, PartnerEnvironmentalProfile::class, ReturnableContainerType::class, ReturnablePackagingLedgerEntry::class,
            EnvironmentalContributionEntry::class, EnvironmentalDeclaration::class,
        ] as $model) {
            Gate::policy($model, PackagingCompliancePolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([ReconcileUnreturnedContainersCommand::class]);
        }
    }
}
