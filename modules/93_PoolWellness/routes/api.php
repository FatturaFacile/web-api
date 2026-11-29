<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PoolWellness\Http\Controllers\AssetController;
use Modules\PoolWellness\Http\Controllers\CampaignController;
use Modules\PoolWellness\Http\Controllers\ChemistryController;
use Modules\PoolWellness\Http\Controllers\ContractController;
use Modules\PoolWellness\Http\Controllers\DashboardController;
use Modules\PoolWellness\Http\Controllers\DictionaryController;
use Modules\PoolWellness\Http\Controllers\InstallationController;
use Modules\PoolWellness\Http\Controllers\RegisterController;
use Modules\PoolWellness\Http\Controllers\VisitController;

/*
|--------------------------------------------------------------------------
| Swimming pools, wellness centers and water treatment (Mod 362 / Issue #608)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/verticals/pool-wellness')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:pool_wellness'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('pool-wellness.dictionary');
        Route::get('dashboard', [DashboardController::class, 'dashboard'])->name('pool-wellness.dashboard');
        Route::get('billing/pending-lines', [DashboardController::class, 'pendingLines'])->name('pool-wellness.billing.pending-lines');

        Route::get('installations', [InstallationController::class, 'index'])->name('pool-wellness.installations.index');
        Route::post('installations', [InstallationController::class, 'store'])->name('pool-wellness.installations.store');
        Route::get('installations/{id}', [InstallationController::class, 'show'])->whereUuid('id')->name('pool-wellness.installations.show');
        Route::put('installations/{id}', [InstallationController::class, 'update'])->whereUuid('id')->name('pool-wellness.installations.update');
        Route::delete('installations/{id}', [InstallationController::class, 'destroy'])->whereUuid('id')->name('pool-wellness.installations.destroy');
        Route::get('installations/{id}/assets', [InstallationController::class, 'assets'])->whereUuid('id')->name('pool-wellness.assets.index');
        Route::post('installations/{id}/assets', [InstallationController::class, 'storeAsset'])->whereUuid('id')->name('pool-wellness.assets.store');
        Route::put('assets/{id}', [AssetController::class, 'update'])->whereUuid('id')->name('pool-wellness.assets.update');
        Route::delete('assets/{id}', [AssetController::class, 'destroy'])->whereUuid('id')->name('pool-wellness.assets.destroy');

        Route::get('contracts', [ContractController::class, 'index'])->name('pool-wellness.contracts.index');
        Route::post('contracts', [ContractController::class, 'store'])->name('pool-wellness.contracts.store');
        Route::get('contracts/{id}', [ContractController::class, 'show'])->whereUuid('id')->name('pool-wellness.contracts.show');
        Route::put('contracts/{id}', [ContractController::class, 'update'])->whereUuid('id')->name('pool-wellness.contracts.update');
        Route::get('dosing-rules', [ContractController::class, 'rules'])->name('pool-wellness.dosing-rules.index');
        Route::post('dosing-rules', [ContractController::class, 'storeRule'])->name('pool-wellness.dosing-rules.store');
        Route::put('dosing-rules/{id}', [ContractController::class, 'updateRule'])->whereUuid('id')->name('pool-wellness.dosing-rules.update');

        Route::post('chemistry/evaluate', [ChemistryController::class, 'evaluate'])->name('pool-wellness.chemistry.evaluate');
        Route::get('chemistry/logs', [ChemistryController::class, 'index'])->name('pool-wellness.chemistry.logs.index');
        Route::post('chemistry/logs', [ChemistryController::class, 'store'])->name('pool-wellness.chemistry.logs.store');
        Route::post('chemistry/ingest', [ChemistryController::class, 'ingest'])->name('pool-wellness.chemistry.ingest');

        Route::post('campaigns/preview', [CampaignController::class, 'preview'])->name('pool-wellness.campaigns.preview');
        Route::post('campaigns', [CampaignController::class, 'store'])->name('pool-wellness.campaigns.store');
        Route::get('routes/weekly', [CampaignController::class, 'weekly'])->name('pool-wellness.routes.weekly');

        Route::get('visits', [VisitController::class, 'index'])->name('pool-wellness.visits.index');
        Route::get('visits/{id}', [VisitController::class, 'show'])->whereUuid('id')->name('pool-wellness.visits.show');
        Route::patch('visits/{id}', [VisitController::class, 'update'])->whereUuid('id')->name('pool-wellness.visits.update');
        Route::post('visits/{id}/complete', [VisitController::class, 'complete'])->whereUuid('id')->name('pool-wellness.visits.complete');
        Route::get('visits/{id}/report', [VisitController::class, 'report'])->whereUuid('id')->name('pool-wellness.visits.report');
        Route::get('visits/{id}/report/print', [VisitController::class, 'print'])->whereUuid('id')->name('pool-wellness.visits.report.print');

        Route::get('register', [RegisterController::class, 'index'])->name('pool-wellness.register.index');
        Route::post('register/entries', [RegisterController::class, 'store'])->name('pool-wellness.register.entries.store');
        Route::get('register/export', [RegisterController::class, 'export'])->name('pool-wellness.register.export');
    });
