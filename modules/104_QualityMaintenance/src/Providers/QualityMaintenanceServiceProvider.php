<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\QualityMaintenance\Console\ProcessSchedulesCommand;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Models\EightDAction;
use Modules\QualityMaintenance\Models\EightDNcrLink;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\InspectionPlanItem;
use Modules\QualityMaintenance\Models\InspectionResult;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Models\PlanExtension;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Models\WorkOrderTask;
use Modules\QualityMaintenance\Models\WorkOrderTechnician;
use Modules\QualityMaintenance\Policies\QualityMaintenancePolicy;
use Modules\QualityMaintenance\Services\QmcDictionary;

/**
 * Mod 066 (issue #199): integrated QMS + CMMS. Inspection plans and inspections with automatic non-conformities, NCR details, 8D reports, instrument calibration
 * status, plant asset profiles, maintenance plan extensions, condition monitoring and the work order facade for technicians, with reliability KPIs. It builds on
 * the quality module (modules/40_Quality) and the asset module (modules/16_AssetManagement) and never duplicates them.
 */
final class QualityMaintenanceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(QmcDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([ConditionReading::class, ConditionRule::class, EightDAction::class, EightDNcrLink::class, EightDReport::class, Inspection::class, InspectionPlan::class, InspectionPlanItem::class, InspectionResult::class, NcrDetail::class, PlanExtension::class, PlantAssetProfile::class, WorkOrderDetail::class, WorkOrderTask::class, WorkOrderTechnician::class] as $model) {
            Gate::policy($model, QualityMaintenancePolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([ProcessSchedulesCommand::class]);
        }
    }
}
