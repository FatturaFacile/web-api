<?php

declare(strict_types=1);

namespace Modules\SolarOm\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\SolarOm\Domain\Services\Iec61724Calculator;
use Modules\SolarOm\Domain\Services\ThermographyClassifier;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\ComplianceSchedule;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\Inspection;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\OmInvoice;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantNode;
use Modules\SolarOm\Models\PlantTwin;
use Modules\SolarOm\Models\WorkOrder;
use Modules\SolarOm\Policies\SolarOmPolicy;

/**
 * Mod 397 — Solar PV and BESS operations and maintenance (Issue #643).
 */
final class SolarOmServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(Iec61724Calculator::class, static fn (): Iec61724Calculator => new Iec61724Calculator((float) config('solar_om.g_stc_kw_m2'), (float) config('solar_om.t_stc_c')));
        $this->app->singleton(ThermographyClassifier::class, static fn (): ThermographyClassifier => new ThermographyClassifier(
            (float) config('solar_om.thermography.class_2_min_delta_t'),
            (float) config('solar_om.thermography.class_3_min_delta_t'),
            (float) config('solar_om.thermography.linear_degradation_pct_per_year'),
            (float) config('solar_om.thermography.end_of_warranty_pmax_pct'),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([PlantTwin::class, PlantNode::class, PlantElement::class, ModuleSerial::class, DailyMetric::class, Inspection::class, Defect::class, WorkOrder::class, Campaign::class, ComplianceSchedule::class, OmInvoice::class] as $model) {
            Gate::policy($model, SolarOmPolicy::class);
        }
    }
}
