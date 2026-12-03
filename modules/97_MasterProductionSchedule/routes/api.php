<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController;

// mps_planning: every member reads horizons, the matrix and the RCCP summary; production planners (and admins) import the demand,
// recalculate and edit cells outside the frozen zone. mps_release: releasing the plan to MRP and the management override of a
// frozen cell commit materials and capacity, so they are limited to the roles that do so.
Route::prefix('api/v1/mps')->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])->group(function (): void {
    Route::middleware('module.access:mps_planning')->group(function (): void {
        Route::get('horizons', [MpsController::class, 'horizons'])->name('mps.horizons.index');
        Route::post('horizons', [MpsController::class, 'storeHorizon'])->name('mps.horizons.store');
        Route::put('horizons/{id}', [MpsController::class, 'updateHorizon'])->whereUuid('id')->name('mps.horizons.update');
        Route::get('horizons/{id}/matrix', [MpsController::class, 'matrix'])->whereUuid('id')->name('mps.horizons.matrix');
        Route::get('horizons/{id}/rccp', [MpsController::class, 'rccp'])->whereUuid('id')->name('mps.horizons.rccp');
        Route::get('horizons/{id}/release-validation', [MpsController::class, 'releaseValidation'])->whereUuid('id')->name('mps.horizons.release-validation');
        Route::post('horizons/{id}/import', [MpsController::class, 'import'])->whereUuid('id')->name('mps.horizons.import');
        Route::post('horizons/{id}/recalculate', [MpsController::class, 'recalculate'])->whereUuid('id')->name('mps.horizons.recalculate');
        Route::post('horizons/{id}/schedules', [MpsController::class, 'storeSchedule'])->whereUuid('id')->name('mps.schedules.store');
        Route::put('schedules/{id}', [MpsController::class, 'updateSchedule'])->whereUuid('id')->name('mps.schedules.update');
        Route::delete('schedules/{id}', [MpsController::class, 'destroySchedule'])->whereUuid('id')->name('mps.schedules.destroy');
        Route::patch('buckets/{id}', [MpsController::class, 'updateCell'])->whereUuid('id')->name('mps.buckets.update');
    });

    Route::middleware('module.access:mps_release')->group(function (): void {
        Route::post('horizons/{id}/release', [MpsController::class, 'release'])->whereUuid('id')->name('mps.horizons.release');
        Route::patch('buckets/{id}/override', [MpsController::class, 'overrideCell'])->whereUuid('id')->name('mps.buckets.override');
    });
});
