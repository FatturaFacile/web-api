<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\StrategicFinancialPlanning\Models\CovenantThreshold;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;
use Modules\StrategicFinancialPlanning\Models\FinancialScenario;
use Modules\StrategicFinancialPlanning\Models\PlanCapexItem;
use Modules\StrategicFinancialPlanning\Models\PlanDebtFacility;
use Modules\StrategicFinancialPlanning\Models\PlanHeadcountLine;
use Modules\StrategicFinancialPlanning\Models\ProjectedStatementMonthly;
use Modules\StrategicFinancialPlanning\Models\ScenarioAssumption;
use Modules\StrategicFinancialPlanning\Models\SolvencyAssessment;
use Modules\StrategicFinancialPlanning\Policies\FinancialPlanningPolicy;

/**
 * Mod 228 — multi-year strategic financial planning (Issue #474): three statement model with an iterative circular interest solver,
 * scenarios and CFO drivers, tornado and Monte Carlo analyses, DSCR / PFN covenants and the Art. 2086 c.c. / Art. 725 CO early warnings,
 * with Excel (live formulas) and PDF board pack exports.
 */
final class StrategicFinancialPlanningServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            FinancialPlan::class, FinancialScenario::class, ScenarioAssumption::class, PlanHeadcountLine::class, PlanCapexItem::class, PlanDebtFacility::class,
            CovenantThreshold::class, ProjectedStatementMonthly::class, SolvencyAssessment::class,
        ] as $model) {
            Gate::policy($model, FinancialPlanningPolicy::class);
        }
    }
}
