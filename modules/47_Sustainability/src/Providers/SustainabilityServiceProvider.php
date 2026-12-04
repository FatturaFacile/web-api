<?php

declare(strict_types=1);

namespace Modules\Sustainability\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgDisclosureReport;
use Modules\Sustainability\Models\EsgEmissionFactor;
use Modules\Sustainability\Models\EsgEsrsDatapoint;
use Modules\Sustainability\Models\EsgEsrsDatapointValue;
use Modules\Sustainability\Models\EsgKpiDefinition;
use Modules\Sustainability\Models\EsgKpiValue;
use Modules\Sustainability\Models\EsgMaterialityAssessment;
use Modules\Sustainability\Models\EsgReductionTarget;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Models\EsgSocialGovernanceSnapshot;
use Modules\Sustainability\Models\EsgSupplierDataRequest;
use Modules\Sustainability\Policies\SustainabilityPolicy;
use Modules\Sustainability\Services\Extraction\EmployeeCommutingExtractor;
use Modules\Sustainability\Services\Extraction\FacilityMeterExtractor;
use Modules\Sustainability\Services\Extraction\FleetFuelExtractor;
use Modules\Sustainability\Services\Extraction\PurchaseSpendExtractor;
use Modules\Sustainability\Services\Extraction\ShipmentFreightExtractor;
use Modules\Sustainability\Services\Extraction\TravelExtractor;
use Modules\Sustainability\Services\PeriodEmissionsSyncService;

/**
 * Registers the routes and the policy of the Sustainability (ESG and carbon accounting) module.
 */
final class SustainabilityServiceProvider extends ServiceProvider
{
    /**
     * The emission source adapters are tagged so the automatic calculation reads whichever ERP areas the company runs.
     */
    public function register(): void
    {
        $this->app->tag([
            FleetFuelExtractor::class,
            FacilityMeterExtractor::class,
            TravelExtractor::class,
            ShipmentFreightExtractor::class,
            PurchaseSpendExtractor::class,
            EmployeeCommutingExtractor::class,
        ], 'sustainability.extractors');

        $this->app->when(PeriodEmissionsSyncService::class)->needs('$extractors')->giveTagged('sustainability.extractors');
    }

    /**
     * Bootstrap the module.
     */
    public function boot(): void
    {
        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        });

        foreach ([
            EsgEmissionFactor::class,
            EsgActivityRecord::class,
            EsgReportingPeriod::class,
            EsgReductionTarget::class,
            EsgKpiDefinition::class,
            EsgKpiValue::class,
            EsgMaterialityAssessment::class,
            EsgEsrsDatapoint::class,
            EsgEsrsDatapointValue::class,
            EsgSupplierDataRequest::class,
            EsgSocialGovernanceSnapshot::class,
            EsgDisclosureReport::class,
        ] as $model) {
            Gate::policy($model, SustainabilityPolicy::class);
        }
    }
}
