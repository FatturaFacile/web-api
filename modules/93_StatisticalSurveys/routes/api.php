<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\StatisticalSurveys\Http\Controllers\CatalogController;
use Modules\StatisticalSurveys\Http\Controllers\MappingRuleController;
use Modules\StatisticalSurveys\Http\Controllers\ObligationController;
use Modules\StatisticalSurveys\Http\Controllers\RunController;

/*
|--------------------------------------------------------------------------
| Official statistical surveys UST/BFS and ISTAT (Mod 360 / Issue #606)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/statistical-surveys')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:statistical_surveys'])
    ->group(function (): void {
        Route::get('catalog', [CatalogController::class, 'catalog'])->name('statsurveys.catalog');
        Route::get('dashboard', [CatalogController::class, 'dashboard'])->name('statsurveys.dashboard');

        Route::get('obligations', [ObligationController::class, 'index'])->name('statsurveys.obligations.index');
        Route::post('obligations', [ObligationController::class, 'store'])->name('statsurveys.obligations.store');
        Route::post('obligations/seed-calendar', [ObligationController::class, 'seedCalendar'])->name('statsurveys.obligations.seed-calendar');
        Route::get('obligations/{id}', [ObligationController::class, 'show'])->whereUuid('id')->name('statsurveys.obligations.show');
        Route::put('obligations/{id}', [ObligationController::class, 'update'])->whereUuid('id')->name('statsurveys.obligations.update');
        Route::delete('obligations/{id}', [ObligationController::class, 'destroy'])->whereUuid('id')->name('statsurveys.obligations.destroy');
        Route::post('obligations/{id}/compile', [ObligationController::class, 'compile'])->whereUuid('id')->name('statsurveys.obligations.compile');
        Route::get('obligations/{id}/runs', [ObligationController::class, 'runs'])->whereUuid('id')->name('statsurveys.obligations.runs');

        Route::get('runs/{runId}', [RunController::class, 'show'])->whereUuid('runId')->name('statsurveys.runs.show');
        Route::get('runs/{runId}/fields/{fieldId}/drilldown', [RunController::class, 'drilldown'])->whereUuid(['runId', 'fieldId'])->name('statsurveys.runs.drilldown');
        Route::patch('runs/{runId}/fields/{fieldId}', [RunController::class, 'override'])->whereUuid(['runId', 'fieldId'])->name('statsurveys.runs.override');
        Route::get('runs/{runId}/export', [RunController::class, 'export'])->whereUuid('runId')->name('statsurveys.runs.export');
        Route::post('runs/{runId}/submit-receipt', [RunController::class, 'submitReceipt'])->whereUuid('runId')->name('statsurveys.runs.submit-receipt');

        Route::get('mapping-rules', [MappingRuleController::class, 'index'])->name('statsurveys.mapping-rules.index');
        Route::post('mapping-rules', [MappingRuleController::class, 'store'])->name('statsurveys.mapping-rules.store');
        Route::put('mapping-rules/{id}', [MappingRuleController::class, 'update'])->whereUuid('id')->name('statsurveys.mapping-rules.update');
        Route::delete('mapping-rules/{id}', [MappingRuleController::class, 'destroy'])->whereUuid('id')->name('statsurveys.mapping-rules.destroy');
    });
