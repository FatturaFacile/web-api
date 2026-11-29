<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\CuttingOptimizer\Http\Controllers\DemandController;
use Modules\CuttingOptimizer\Http\Controllers\DictionaryController;
use Modules\CuttingOptimizer\Http\Controllers\ExecutionController;
use Modules\CuttingOptimizer\Http\Controllers\ExportController;
use Modules\CuttingOptimizer\Http\Controllers\JobController;
use Modules\CuttingOptimizer\Http\Controllers\StockController;

/*
|--------------------------------------------------------------------------
| 1D / 2D cutting stock and nesting optimizer (Mod 359 / Issue #605)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:cutting'])
    ->group(function (): void {
        Route::prefix('manufacturing')->group(function (): void {
            Route::get('cutting-dictionary', [DictionaryController::class, 'dictionary'])->name('cutting.dictionary');

            Route::get('cutting-jobs', [JobController::class, 'index'])->name('cutting.jobs.index');
            Route::post('cutting-jobs', [JobController::class, 'store'])->name('cutting.jobs.store');
            Route::get('cutting-jobs/{id}', [JobController::class, 'show'])->whereUuid('id')->name('cutting.jobs.show');
            Route::put('cutting-jobs/{id}', [JobController::class, 'update'])->whereUuid('id')->name('cutting.jobs.update');
            Route::delete('cutting-jobs/{id}', [JobController::class, 'destroy'])->whereUuid('id')->name('cutting.jobs.destroy');
            Route::post('cutting-jobs/{id}/cancel', [JobController::class, 'cancel'])->whereUuid('id')->name('cutting.jobs.cancel');

            Route::get('cutting-jobs/{id}/demand-items', [DemandController::class, 'index'])->whereUuid('id')->name('cutting.demand.index');
            Route::post('cutting-jobs/{id}/demand-items', [DemandController::class, 'store'])->whereUuid('id')->name('cutting.demand.store');
            Route::post('cutting-jobs/{id}/demand-items/import', [DemandController::class, 'import'])->whereUuid('id')->name('cutting.demand.import');
            Route::put('cutting-jobs/{id}/demand-items/{itemId}', [DemandController::class, 'update'])->whereUuid(['id', 'itemId'])->name('cutting.demand.update');
            Route::delete('cutting-jobs/{id}/demand-items/{itemId}', [DemandController::class, 'destroy'])->whereUuid(['id', 'itemId'])->name('cutting.demand.destroy');

            Route::post('cutting-jobs/{id}/solve', [ExecutionController::class, 'solve'])->whereUuid('id')->name('cutting.jobs.solve');
            Route::get('cutting-jobs/{id}/patterns', [ExecutionController::class, 'patterns'])->whereUuid('id')->name('cutting.patterns.index');
            Route::post('cutting-jobs/{id}/patterns/{patternId}/confirm', [ExecutionController::class, 'confirmPattern'])->whereUuid(['id', 'patternId'])->name('cutting.patterns.confirm');
            Route::post('cutting-jobs/{id}/patterns/{patternId}/steps/{stepNumber}/confirm', [ExecutionController::class, 'confirmStep'])
                ->whereUuid(['id', 'patternId'])->whereNumber('stepNumber')->name('cutting.patterns.steps.confirm');

            Route::get('cutting-jobs/{id}/export/csv', [ExportController::class, 'csv'])->whereUuid('id')->name('cutting.export.csv');
            Route::get('cutting-jobs/{id}/export/xml', [ExportController::class, 'xml'])->whereUuid('id')->name('cutting.export.xml');
            Route::get('cutting-jobs/{id}/export/dxf', [ExportController::class, 'dxf'])->whereUuid('id')->name('cutting.export.dxf');
            Route::get('cutting-jobs/{id}/export/gcode', [ExportController::class, 'gcode'])->whereUuid('id')->name('cutting.export.gcode');
            Route::get('cutting-jobs/{id}/labels/pdf', [ExportController::class, 'labels'])->whereUuid('id')->name('cutting.labels.pdf');

            Route::get('cutting-stock-profiles', [StockController::class, 'profiles'])->name('cutting.profiles.index');
            Route::post('cutting-stock-profiles', [StockController::class, 'storeProfile'])->name('cutting.profiles.store');
            Route::get('cutting-stock-profiles/{id}', [StockController::class, 'showProfile'])->whereUuid('id')->name('cutting.profiles.show');
            Route::put('cutting-stock-profiles/{id}', [StockController::class, 'updateProfile'])->whereUuid('id')->name('cutting.profiles.update');
            Route::delete('cutting-stock-profiles/{id}', [StockController::class, 'destroyProfile'])->whereUuid('id')->name('cutting.profiles.destroy');
        });

        Route::prefix('wms')->group(function (): void {
            Route::get('reusable-remnants', [StockController::class, 'remnants'])->name('cutting.remnants.index');
            Route::post('reusable-remnants', [StockController::class, 'storeRemnant'])->name('cutting.remnants.store');
            Route::get('reusable-remnants/{id}', [StockController::class, 'showRemnant'])->whereUuid('id')->name('cutting.remnants.show');
            Route::put('reusable-remnants/{id}', [StockController::class, 'updateRemnant'])->whereUuid('id')->name('cutting.remnants.update');
            Route::put('reusable-remnants/{id}/defect-zones', [StockController::class, 'defectZones'])->whereUuid('id')->name('cutting.remnants.defects');
            Route::delete('reusable-remnants/{id}', [StockController::class, 'destroyRemnant'])->whereUuid('id')->name('cutting.remnants.destroy');
        });
    });
