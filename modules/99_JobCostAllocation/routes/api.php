<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\JobCostAllocation\Http\Controllers\PoolController;
use Modules\JobCostAllocation\Http\Controllers\ReportController;
use Modules\JobCostAllocation\Http\Controllers\RunController;

/*
|--------------------------------------------------------------------------
| Job cost allocation and three level full costing (Mod 204 / Issue #450)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/job-cost-allocation')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:job_cost_allocation'])
    ->group(function (): void {
        Route::get('lookups', [ReportController::class, 'lookups'])->name('job-cost-allocation.lookups');
        Route::get('jobs', [ReportController::class, 'jobs'])->name('job-cost-allocation.jobs');

        Route::get('pools', [PoolController::class, 'index'])->name('job-cost-allocation.pools.index');
        Route::post('pools', [PoolController::class, 'store'])->name('job-cost-allocation.pools.store');
        Route::get('pools/{id}', [PoolController::class, 'show'])->whereUuid('id')->name('job-cost-allocation.pools.show');
        Route::put('pools/{id}', [PoolController::class, 'update'])->whereUuid('id')->name('job-cost-allocation.pools.update');
        Route::delete('pools/{id}', [PoolController::class, 'destroy'])->whereUuid('id')->name('job-cost-allocation.pools.destroy');
        Route::get('pools/{id}/driver-weights', [PoolController::class, 'weights'])->whereUuid('id')->name('job-cost-allocation.pools.weights');
        Route::put('pools/{id}/driver-weights', [PoolController::class, 'configureWeights'])->whereUuid('id')->name('job-cost-allocation.pools.weights.update');

        Route::get('runs', [RunController::class, 'index'])->name('job-cost-allocation.runs.index');
        Route::post('runs/simulate', [RunController::class, 'simulate'])->name('job-cost-allocation.runs.simulate');
        Route::get('runs/{id}', [RunController::class, 'show'])->whereUuid('id')->name('job-cost-allocation.runs.show');
        Route::get('runs/{id}/preview', [RunController::class, 'preview'])->whereUuid('id')->name('job-cost-allocation.runs.preview');
        Route::get('runs/{id}/reconciliation', [RunController::class, 'reconciliation'])->whereUuid('id')->name('job-cost-allocation.runs.reconciliation');
        Route::get('runs/{id}/postings', [RunController::class, 'postings'])->whereUuid('id')->name('job-cost-allocation.runs.postings');
        Route::post('runs/{id}/consolidate', [RunController::class, 'consolidate'])->whereUuid('id')->name('job-cost-allocation.runs.consolidate');
        Route::post('runs/{id}/reverse', [RunController::class, 'reverse'])->whereUuid('id')->name('job-cost-allocation.runs.reverse');

        Route::get('reports/three-level-margins', [ReportController::class, 'threeLevelMargins'])->name('job-cost-allocation.reports.three-level-margins');
        Route::get('reports/wip-valuation', [ReportController::class, 'wipValuation'])->name('job-cost-allocation.reports.wip-valuation');
    });
