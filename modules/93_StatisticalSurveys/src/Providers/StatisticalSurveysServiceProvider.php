<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\Services\SurveyPlausibilityValidatorService;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\FieldValue;
use Modules\StatisticalSurveys\Models\MappingRule;
use Modules\StatisticalSurveys\Models\Obligation;
use Modules\StatisticalSurveys\Policies\StatisticalSurveysPolicy;

/**
 * Mod 360 — official statistical surveys UST/BFS (LSE/RSS, BESTA, WS, HESTA) and ISTAT (SCI/PMI, VELA, FOI, DETT): obligations calendar, extraction from the
 * ledgers, payroll, assets, sales and hospitality, plausibility cross checks, audited overrides, drill-down, official file export and receipts (Issue #606).
 */
final class StatisticalSurveysServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(SurveyPlausibilityValidatorService::class, static fn (): SurveyPlausibilityValidatorService => new SurveyPlausibilityValidatorService(new SurveyCatalog, (array) config('statistical_surveys.bounds')));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([Obligation::class, MappingRule::class, DeclarationRun::class, FieldValue::class] as $model) {
            Gate::policy($model, StatisticalSurveysPolicy::class);
        }
    }
}
