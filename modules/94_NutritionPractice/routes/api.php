<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\NutritionPractice\Http\Controllers\BillingController;
use Modules\NutritionPractice\Http\Controllers\DiaryController;
use Modules\NutritionPractice\Http\Controllers\DictionaryController;
use Modules\NutritionPractice\Http\Controllers\MealPlanController;
use Modules\NutritionPractice\Http\Controllers\MeasurementController;
use Modules\NutritionPractice\Http\Controllers\PackageController;
use Modules\NutritionPractice\Http\Controllers\PatientAppController;
use Modules\NutritionPractice\Http\Controllers\RecordController;

/*
|--------------------------------------------------------------------------
| Nutrition practice vertical (Mod 270 / Issue #516)
|--------------------------------------------------------------------------
*/

// Practitioner portal: finance and operations roles (module "nutrition").
Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:nutrition'])
    ->group(function (): void {
        Route::get('verticals/nutrition/dictionary', [DictionaryController::class, 'dictionary'])->name('nutrition.dictionary');

        Route::prefix('nutrition')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('nutrition.dictionary.alias');
            Route::get('dashboard', [DictionaryController::class, 'dashboard'])->name('nutrition.dashboard');

            Route::get('records', [RecordController::class, 'index'])->name('nutrition.records.index');
            Route::post('records', [RecordController::class, 'store'])->name('nutrition.records.store');
            Route::get('records/{id}', [RecordController::class, 'show'])->whereUuid('id')->name('nutrition.records.show');
            Route::put('records/{id}', [RecordController::class, 'update'])->whereUuid('id')->name('nutrition.records.update');
            Route::post('records/{id}/archive', [RecordController::class, 'archive'])->whereUuid('id')->name('nutrition.records.archive');
            Route::get('records/{id}/report', [MeasurementController::class, 'report'])->whereUuid('id')->name('nutrition.records.report');

            Route::get('records/{id}/packages', [PackageController::class, 'index'])->whereUuid('id')->name('nutrition.packages.index');
            Route::post('records/{id}/packages', [PackageController::class, 'store'])->whereUuid('id')->name('nutrition.packages.store');
            Route::put('packages/{id}', [PackageController::class, 'update'])->whereUuid('id')->name('nutrition.packages.update');
            Route::post('packages/{id}/cancel', [PackageController::class, 'cancel'])->whereUuid('id')->name('nutrition.packages.cancel');
            Route::post('packages/{id}/schedule-next', [PackageController::class, 'scheduleNext'])->whereUuid('id')->name('nutrition.packages.schedule-next');
            Route::post('packages/{id}/remind', [PackageController::class, 'remind'])->whereUuid('id')->name('nutrition.packages.remind');

            Route::get('records/{id}/measurements', [MeasurementController::class, 'index'])->whereUuid('id')->name('nutrition.measurements.index');
            Route::post('records/{id}/measurements', [MeasurementController::class, 'store'])->whereUuid('id')->name('nutrition.measurements.store');
            Route::post('records/{id}/measurements/preview', [MeasurementController::class, 'preview'])->whereUuid('id')->name('nutrition.measurements.preview');
            Route::get('records/{id}/measurements/trend', [MeasurementController::class, 'trend'])->whereUuid('id')->name('nutrition.measurements.trend');
            Route::get('records/{id}/measurements/compare', [MeasurementController::class, 'compare'])->whereUuid('id')->name('nutrition.measurements.compare');
            Route::get('measurements/{id}', [MeasurementController::class, 'show'])->whereUuid('id')->name('nutrition.measurements.show');
            Route::delete('measurements/{id}', [MeasurementController::class, 'destroy'])->whereUuid('id')->name('nutrition.measurements.destroy');

            Route::get('foods', [MealPlanController::class, 'foods'])->name('nutrition.foods.index');
            Route::post('substitutions/preview', [MealPlanController::class, 'substitutionPreview'])->name('nutrition.substitutions.preview');
            Route::get('records/{id}/meal-plans', [MealPlanController::class, 'index'])->whereUuid('id')->name('nutrition.meal-plans.index');
            Route::post('records/{id}/meal-plans', [MealPlanController::class, 'store'])->whereUuid('id')->name('nutrition.meal-plans.store');
            Route::get('meal-plans/{id}', [MealPlanController::class, 'show'])->whereUuid('id')->name('nutrition.meal-plans.show');
            Route::put('meal-plans/{id}', [MealPlanController::class, 'update'])->whereUuid('id')->name('nutrition.meal-plans.update');
            Route::get('meal-plans/{id}/totals', [MealPlanController::class, 'totals'])->whereUuid('id')->name('nutrition.meal-plans.totals');
            Route::post('meal-plans/{id}/publish', [MealPlanController::class, 'publish'])->whereUuid('id')->name('nutrition.meal-plans.publish');
            Route::post('meal-plans/{id}/archive', [MealPlanController::class, 'archive'])->whereUuid('id')->name('nutrition.meal-plans.archive');
            Route::get('meal-plans/{id}/shopping-list', [MealPlanController::class, 'shoppingList'])->whereUuid('id')->name('nutrition.shopping-list.show');
            Route::post('meal-plans/{id}/shopping-list', [MealPlanController::class, 'regenerateShoppingList'])->whereUuid('id')->name('nutrition.shopping-list.regenerate');

            Route::get('records/{id}/diary', [DiaryController::class, 'index'])->whereUuid('id')->name('nutrition.diary.index');
            Route::get('records/{id}/diary/summary', [DiaryController::class, 'summary'])->whereUuid('id')->name('nutrition.diary.summary');
            Route::post('diary/{id}/review', [DiaryController::class, 'review'])->whereUuid('id')->name('nutrition.diary.review');
            Route::get('diary/{id}/photos/{index}', [DiaryController::class, 'photo'])->whereUuid('id')->whereNumber('index')->name('nutrition.diary.photo');

            Route::get('billing/profile', [BillingController::class, 'profile'])->name('nutrition.billing.profile');
            Route::put('billing/profile', [BillingController::class, 'updateProfile'])->name('nutrition.billing.profile.update');
            Route::get('records/{id}/billing/documents', [BillingController::class, 'documents'])->whereUuid('id')->name('nutrition.billing.documents');
            Route::post('records/{id}/billing/preview', [BillingController::class, 'preview'])->whereUuid('id')->name('nutrition.billing.preview');
            Route::post('records/{id}/billing/invoice', [BillingController::class, 'invoice'])->whereUuid('id')->name('nutrition.billing.invoice');
            Route::post('billing/documents/{id}/transmission', [BillingController::class, 'transmission'])->whereUuid('id')->name('nutrition.billing.transmission');
            Route::get('billing/documents/{id}/xml', [BillingController::class, 'xml'])->whereUuid('id')->name('nutrition.billing.xml');
        });
    });

// Patient app (mobile sync): a patient reaches the own record only, enforced by NutritionPolicy::patientApp (module "nutrition_patient").
Route::prefix('api/v1/nutrition/patient-app')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:nutrition_patient'])
    ->group(function (): void {
        Route::get('records/{id}/meal-plan', [PatientAppController::class, 'mealPlan'])->whereUuid('id')->name('nutrition.patient-app.meal-plan');
        Route::get('records/{id}/diary', [PatientAppController::class, 'diary'])->whereUuid('id')->name('nutrition.patient-app.diary');
        Route::post('records/{id}/diary', [PatientAppController::class, 'logMeal'])->whereUuid('id')->name('nutrition.patient-app.log-meal');
        Route::put('meal-plans/{id}/shopping-list/check', [PatientAppController::class, 'checkShoppingItem'])->whereUuid('id')->name('nutrition.patient-app.shopping-list.check');
        Route::get('diary/{id}/photos/{index}', [PatientAppController::class, 'photo'])->whereUuid('id')->whereNumber('index')->name('nutrition.patient-app.photo');
    });
