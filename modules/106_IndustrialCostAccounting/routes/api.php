<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\IndustrialCostAccounting\Http\Controllers\AbcController;
use Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController;
use Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController;
use Modules\IndustrialCostAccounting\Http\Controllers\DriverController;
use Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController;

/*
|--------------------------------------------------------------------------
| Advanced industrial cost accounting (Mod 148 / Issue #394)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/industrial-accounting')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:industrial_costing'])
    ->group(function (): void {
        Route::get('cost-centers', [CostCenterController::class, 'index'])->name('industrial.cost-centers.index');
        Route::post('cost-centers', [CostCenterController::class, 'store'])->name('industrial.cost-centers.store');
        Route::put('cost-centers/{id}', [CostCenterController::class, 'update'])->whereUuid('id')->name('industrial.cost-centers.update');
        Route::delete('cost-centers/{id}', [CostCenterController::class, 'destroy'])->whereUuid('id')->name('industrial.cost-centers.destroy');

        Route::get('drivers', [DriverController::class, 'index'])->name('industrial.drivers.index');
        Route::post('drivers', [DriverController::class, 'store'])->name('industrial.drivers.store');
        Route::put('drivers/{id}', [DriverController::class, 'update'])->whereUuid('id')->name('industrial.drivers.update');
        Route::get('driver-matrix', [DriverController::class, 'matrix'])->name('industrial.driver-matrix.show');
        Route::put('driver-matrix', [DriverController::class, 'saveMatrix'])->name('industrial.driver-matrix.save');
        Route::post('driver-matrix/sync', [DriverController::class, 'sync'])->name('industrial.driver-matrix.sync');

        Route::get('allocation-runs', [AllocationRunController::class, 'index'])->name('industrial.runs.index');
        Route::post('allocation-runs/simulate', [AllocationRunController::class, 'simulate'])->name('industrial.runs.simulate');
        Route::post('allocation-runs/close', [AllocationRunController::class, 'close'])->name('industrial.runs.close');
        Route::get('allocation-runs/{id}', [AllocationRunController::class, 'show'])->whereUuid('id')->name('industrial.runs.show');
        Route::get('allocation-runs/{id}/matrix', [AllocationRunController::class, 'matrix'])->whereUuid('id')->name('industrial.runs.matrix');
        Route::get('allocation-runs/{id}/journal', [AllocationRunController::class, 'journal'])->whereUuid('id')->name('industrial.runs.journal');
        Route::get('cost-flows', [AllocationRunController::class, 'sankey'])->name('industrial.cost-flows');
        Route::get('variances', [AllocationRunController::class, 'variances'])->name('industrial.variances');

        Route::get('abc/pools', [AbcController::class, 'pools'])->name('industrial.abc.pools.index');
        Route::post('abc/pools', [AbcController::class, 'storePool'])->name('industrial.abc.pools.store');
        Route::put('abc/pools/{id}', [AbcController::class, 'updatePool'])->whereUuid('id')->name('industrial.abc.pools.update');
        Route::delete('abc/pools/{id}', [AbcController::class, 'destroyPool'])->whereUuid('id')->name('industrial.abc.pools.destroy');
        Route::post('abc/calculations/compute', [AbcController::class, 'compute'])->name('industrial.abc.compute');
        Route::get('abc/calculations', [AbcController::class, 'calculations'])->name('industrial.abc.calculations');
        Route::get('abc/contribution-margin', [AbcController::class, 'contributionMargin'])->name('industrial.abc.contribution-margin');

        Route::get('wip-valuations', [WipValuationController::class, 'index'])->name('industrial.wip.index');
        Route::post('wip-valuations/generate', [WipValuationController::class, 'generate'])->name('industrial.wip.generate');
        Route::get('wip-valuations/export', [WipValuationController::class, 'export'])->name('industrial.wip.export');
    });
