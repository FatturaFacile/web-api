<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\NutritionPractice\Application\Services\NutritionDictionary;
use Modules\NutritionPractice\Console\SendFollowUpRemindersCommand;
use Modules\NutritionPractice\Models\BiaMeasurement;
use Modules\NutritionPractice\Models\BillingDocument;
use Modules\NutritionPractice\Models\BillingProfile;
use Modules\NutritionPractice\Models\CarePackage;
use Modules\NutritionPractice\Models\FoodDiaryEntry;
use Modules\NutritionPractice\Models\FoodReference;
use Modules\NutritionPractice\Models\MealPlan;
use Modules\NutritionPractice\Models\MealPlanItem;
use Modules\NutritionPractice\Models\NutritionRecord;
use Modules\NutritionPractice\Models\ShoppingList;
use Modules\NutritionPractice\Policies\NutritionPolicy;

/**
 * Mod 270 — nutrition practice (biologist nutritionists, dietitians, medical dietologists; Italy and Switzerland): patient records, anthropometry and BIA
 * with the clinical engine, weekly meal plans with isocaloric substitutions and shopping list, patient food diary and app sync, care packages with
 * automated follow-up reminders, and healthcare billing (ENPAB / ENPAM, art. 10 n. 18, stamp duty, Sistema TS, tariff 590) (Issue #516).
 */
final class NutritionPracticeServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // One dictionary per request: the resources ask for the label of every food of a page.
        $this->app->singleton(NutritionDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'nutrition');

        foreach ([
            NutritionRecord::class, CarePackage::class, BiaMeasurement::class, MealPlan::class, MealPlanItem::class, ShoppingList::class, FoodDiaryEntry::class,
            FoodReference::class, BillingProfile::class, BillingDocument::class,
        ] as $model) {
            Gate::policy($model, NutritionPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([SendFollowUpRemindersCommand::class]);
        }
    }
}
