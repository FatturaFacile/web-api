<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Wms\Http\Controllers\Enterprise\PalletBuildController;
use Modules\Wms\Http\Controllers\Picking\CartonTypeController;
use Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController;
use Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Epic 153 (Inventory and WMS): automatic cartonization of a packing session, the carton-type master and the logistic profile
| of the items it works from, and the multi-order pallet consolidation. Same access rules as the rest of the WMS
| (module.access:wms: every member reads, the roles with write access of config/permissions.php change).
*/
Route::prefix('api/v1/wms')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:wms'])
    ->name('api.v1.wms.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/packing/carton-types', [CartonTypeController::class, 'index'])->name('packing.carton-types.index');
        Route::post('/packing/carton-types', [CartonTypeController::class, 'store'])->name('packing.carton-types.store');
        Route::get('/packing/carton-types/{id}', [CartonTypeController::class, 'show'])->name('packing.carton-types.show');
        Route::put('/packing/carton-types/{id}', [CartonTypeController::class, 'update'])->name('packing.carton-types.update');
        Route::delete('/packing/carton-types/{id}', [CartonTypeController::class, 'destroy'])->name('packing.carton-types.destroy');

        Route::get('/packing/item-profiles', [ItemLogisticsProfileController::class, 'index'])->name('packing.item-profiles.index');
        Route::put('/packing/item-profiles/{id}', [ItemLogisticsProfileController::class, 'update'])->name('packing.item-profiles.update');
        Route::delete('/packing/item-profiles/{id}', [ItemLogisticsProfileController::class, 'destroy'])->name('packing.item-profiles.destroy');

        Route::post('/packing/sessions/{id}/cartonize', [PackingWorkbenchController::class, 'cartonize'])->name('packing.sessions.cartonize');

        Route::post('/pallet-builds/plan', [PalletBuildController::class, 'plan'])->name('pallet-builds.plan');
        Route::get('/pallet-builds', [PalletBuildController::class, 'index'])->name('pallet-builds.index');
        Route::post('/pallet-builds', [PalletBuildController::class, 'store'])->name('pallet-builds.store');
        Route::get('/pallet-builds/{id}', [PalletBuildController::class, 'show'])->name('pallet-builds.show');
        Route::post('/pallet-builds/{id}/dissolve', [PalletBuildController::class, 'dissolve'])->name('pallet-builds.dissolve');
    });
