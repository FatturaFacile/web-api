<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\StrategicFinancialPlanning\Http\Controllers\ExportController;
use Modules\StrategicFinancialPlanning\Http\Controllers\MetaController;
use Modules\StrategicFinancialPlanning\Http\Controllers\PlanController;
use Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController;
use Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController;
use Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController;

/*
|--------------------------------------------------------------------------
| Strategic financial planning: three statement model, scenarios, stress tests, DSCR / Art. 725 CO / Art. 2086 c.c. (Mod 228 / Issue #474)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/financial-plans')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:strategic_financial_planning'])
    ->group(function (): void {
        Route::get('meta', [MetaController::class, 'show'])->name('sfp.meta');

        Route::get('/', [PlanController::class, 'index'])->name('sfp.plans.index');
        Route::post('/', [PlanController::class, 'store'])->name('sfp.plans.store');
        Route::get('{id}', [PlanController::class, 'show'])->whereUuid('id')->name('sfp.plans.show');
        Route::put('{id}', [PlanController::class, 'update'])->whereUuid('id')->name('sfp.plans.update');
        Route::delete('{id}', [PlanController::class, 'destroy'])->whereUuid('id')->name('sfp.plans.destroy');
        Route::put('{id}/opening', [PlanController::class, 'opening'])->whereUuid('id')->name('sfp.plans.opening');

        Route::put('{id}/headcount', [PlanItemController::class, 'headcount'])->whereUuid('id')->name('sfp.plans.headcount');
        Route::put('{id}/capex', [PlanItemController::class, 'capex'])->whereUuid('id')->name('sfp.plans.capex');
        Route::put('{id}/debts', [PlanItemController::class, 'debts'])->whereUuid('id')->name('sfp.plans.debts');
        Route::put('{id}/covenants', [PlanItemController::class, 'covenants'])->whereUuid('id')->name('sfp.plans.covenants');

        Route::get('{id}/scenarios', [ScenarioController::class, 'index'])->whereUuid('id')->name('sfp.scenarios.index');
        Route::post('{id}/scenarios', [ScenarioController::class, 'store'])->whereUuid('id')->name('sfp.scenarios.store');
        Route::put('{id}/scenarios/{scenarioId}', [ScenarioController::class, 'update'])->whereUuid(['id', 'scenarioId'])->name('sfp.scenarios.update');
        Route::delete('{id}/scenarios/{scenarioId}', [ScenarioController::class, 'destroy'])->whereUuid(['id', 'scenarioId'])->name('sfp.scenarios.destroy');

        Route::get('{id}/scenarios/{scenarioId}/results', [SimulationController::class, 'results'])->whereUuid(['id', 'scenarioId'])->name('sfp.results');
        Route::get('{id}/compare', [SimulationController::class, 'compare'])->whereUuid('id')->name('sfp.compare');

        Route::get('{id}/scenarios/{scenarioId}/export/excel', [ExportController::class, 'excel'])->whereUuid(['id', 'scenarioId'])->name('sfp.export.excel');
        Route::get('{id}/scenarios/{scenarioId}/export/pdf', [ExportController::class, 'pdf'])->whereUuid(['id', 'scenarioId'])->name('sfp.export.pdf');
    });

// A recalculation and a Monte Carlo run save nothing (a recalculation that asks to be saved is checked for write access by the controller):
// the roles that may read the plans may run them.
Route::prefix('api/v1/financial-plans')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:strategic_financial_planning,read'])
    ->group(function (): void {
        Route::post('{id}/scenarios/{scenarioId}/simulate', [SimulationController::class, 'simulate'])->whereUuid(['id', 'scenarioId'])->name('sfp.simulate');
        Route::post('{id}/scenarios/{scenarioId}/monte-carlo', [SimulationController::class, 'monteCarlo'])->whereUuid(['id', 'scenarioId'])->name('sfp.monte-carlo');
    });
