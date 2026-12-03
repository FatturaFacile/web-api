<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\CorporateInsurance\Application\Services\InsuranceDictionary;
use Modules\CorporateInsurance\Console\PostInsuranceDeferralsCommand;
use Modules\CorporateInsurance\Domain\Services\CancellationAlertCalculator;
use Modules\CorporateInsurance\Domain\Services\GeographicZoneResolver;
use Modules\CorporateInsurance\Domain\Services\PolicyTaxCalculator;
use Modules\CorporateInsurance\Models\ClaimCost;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\CoveredAsset;
use Modules\CorporateInsurance\Models\DeferralSchedule;
use Modules\CorporateInsurance\Models\PremiumAdjustment;
use Modules\CorporateInsurance\Policies\InsurancePolicy;

/**
 * Mod 225 — corporate insurance and claims (Issue #471): policy register with IT / CH fiscal terms, insured assets (fixed assets, fleet, sites) with the
 * gap detection, premium competence plan (risconti attivi), year-end premium adjustment from certified ledger / payroll / inventory data and the claim
 * dossiers with deductible calculation and indemnity reconciliation.
 */
final class CorporateInsuranceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(PolicyTaxCalculator::class, static fn (): PolicyTaxCalculator => new PolicyTaxCalculator((array) config('corporate_insurance.tax_rates')));
        $this->app->singleton(GeographicZoneResolver::class, static fn (): GeographicZoneResolver => new GeographicZoneResolver(
            (array) config('corporate_insurance.eu_countries'),
            (array) config('corporate_insurance.north_america_countries'),
        ));
        $this->app->singleton(CancellationAlertCalculator::class);
        // One dictionary per request: the catalogues ask for the label of every enumeration value.
        $this->app->singleton(InsuranceDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CorporatePolicy::class, CoveredAsset::class, DeferralSchedule::class, PremiumAdjustment::class, CorporateClaim::class, ClaimCost::class] as $model) {
            Gate::policy($model, InsurancePolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([PostInsuranceDeferralsCommand::class]);
        }
    }
}
