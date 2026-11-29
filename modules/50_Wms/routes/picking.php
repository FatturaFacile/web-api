<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Wms\Http\Controllers\Picking\PackingStationController;
use Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController;
use Modules\Wms\Http\Controllers\Picking\PickingCartController;
use Modules\Wms\Http\Controllers\Picking\PickingLookupController;
use Modules\Wms\Http\Controllers\Picking\PickingTaskController;
use Modules\Wms\Http\Controllers\Picking\PickingWaveController;
use Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Wave and batch picking optimization (Mod 056): wave rules, picking waves with serpentine routing, pick execution with
| short-pick reconciliation, picking carts, and the packing workbench. Same access rules as the rest of the WMS
| (module.access:wms: every member reads, the roles with write access of config/permissions.php change).
*/
Route::prefix('api/v1/wms')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:wms'])
    ->name('api.v1.wms.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/picking/lookups', [PickingLookupController::class, 'index'])->name('picking.lookups');

        Route::get('/picking/wave-rules', [PickingWaveRuleController::class, 'index'])->name('picking.wave-rules.index');
        Route::post('/picking/wave-rules', [PickingWaveRuleController::class, 'store'])->name('picking.wave-rules.store');
        Route::get('/picking/wave-rules/{id}', [PickingWaveRuleController::class, 'show'])->name('picking.wave-rules.show');
        Route::put('/picking/wave-rules/{id}', [PickingWaveRuleController::class, 'update'])->name('picking.wave-rules.update');
        Route::delete('/picking/wave-rules/{id}', [PickingWaveRuleController::class, 'destroy'])->name('picking.wave-rules.destroy');
        Route::post('/picking/wave-rules/{id}/preview', [PickingWaveRuleController::class, 'preview'])->name('picking.wave-rules.preview');

        Route::get('/picking/waves', [PickingWaveController::class, 'index'])->name('picking.waves.index');
        Route::post('/picking/waves', [PickingWaveController::class, 'store'])->name('picking.waves.store');
        Route::post('/picking/waves/preview', [PickingWaveController::class, 'preview'])->name('picking.waves.preview');
        Route::get('/picking/waves/{id}', [PickingWaveController::class, 'show'])->name('picking.waves.show');
        Route::put('/picking/waves/{id}', [PickingWaveController::class, 'update'])->name('picking.waves.update');
        Route::delete('/picking/waves/{id}', [PickingWaveController::class, 'destroy'])->name('picking.waves.destroy');
        Route::post('/picking/waves/{id}/release', [PickingWaveController::class, 'release'])->name('picking.waves.release');
        Route::post('/picking/waves/{id}/assign', [PickingWaveController::class, 'assign'])->name('picking.waves.assign');
        Route::post('/picking/waves/{id}/recalculate-route', [PickingWaveController::class, 'recalculateRoute'])->name('picking.waves.recalculate-route');
        Route::post('/picking/waves/{id}/cancel', [PickingWaveController::class, 'cancel'])->name('picking.waves.cancel');
        Route::get('/picking/waves/{id}/pick-list', [PickingWaveController::class, 'pickList'])->name('picking.waves.pick-list');

        Route::get('/picking/tasks', [PickingTaskController::class, 'index'])->name('picking.tasks.index');
        Route::get('/picking/tasks/{id}', [PickingTaskController::class, 'show'])->name('picking.tasks.show');
        Route::post('/picking/tasks/{id}/start', [PickingTaskController::class, 'start'])->name('picking.tasks.start');
        Route::post('/picking/tasks/{id}/confirm-batch', [PickingTaskController::class, 'confirmBatch'])->name('picking.tasks.confirm-batch');
        Route::post('/picking/task-lines/{id}/scan', [PickingTaskController::class, 'scan'])->name('picking.task-lines.scan');
        Route::post('/picking/task-lines/{id}/confirm', [PickingTaskController::class, 'confirm'])->name('picking.task-lines.confirm');
        Route::post('/picking/task-lines/{id}/short/preview', [PickingTaskController::class, 'shortPreview'])->name('picking.task-lines.short.preview');
        Route::post('/picking/task-lines/{id}/short', [PickingTaskController::class, 'short'])->name('picking.task-lines.short');
        Route::post('/picking/task-lines/{id}/skip', [PickingTaskController::class, 'skip'])->name('picking.task-lines.skip');

        Route::get('/picking/carts', [PickingCartController::class, 'index'])->name('picking.carts.index');
        Route::post('/picking/carts', [PickingCartController::class, 'store'])->name('picking.carts.store');
        Route::get('/picking/carts/{id}', [PickingCartController::class, 'show'])->name('picking.carts.show');
        Route::put('/picking/carts/{id}', [PickingCartController::class, 'update'])->name('picking.carts.update');
        Route::delete('/picking/carts/{id}', [PickingCartController::class, 'destroy'])->name('picking.carts.destroy');

        Route::get('/packing/stations', [PackingStationController::class, 'index'])->name('packing.stations.index');
        Route::post('/packing/stations', [PackingStationController::class, 'store'])->name('packing.stations.store');
        Route::get('/packing/stations/{id}', [PackingStationController::class, 'show'])->name('packing.stations.show');
        Route::put('/packing/stations/{id}', [PackingStationController::class, 'update'])->name('packing.stations.update');
        Route::delete('/packing/stations/{id}', [PackingStationController::class, 'destroy'])->name('packing.stations.destroy');
        Route::get('/packing/stations/{id}/scale', [PackingStationController::class, 'scale'])->name('packing.stations.scale');
        Route::post('/packing/stations/{id}/scale-reading', [PackingStationController::class, 'pushScale'])->name('packing.stations.scale-reading');

        Route::post('/packing/scan', [PackingWorkbenchController::class, 'scan'])->name('packing.scan');
        Route::post('/packing/ventilation', [PackingWorkbenchController::class, 'ventilation'])->name('packing.ventilation');
        Route::get('/packing/sessions', [PackingWorkbenchController::class, 'index'])->name('packing.sessions.index');
        Route::get('/packing/sessions/{id}', [PackingWorkbenchController::class, 'show'])->name('packing.sessions.show');
        Route::post('/packing/sessions/{id}/parcels', [PackingWorkbenchController::class, 'addParcel'])->name('packing.sessions.parcels.store');
        Route::post('/packing/sessions/{id}/close', [PackingWorkbenchController::class, 'close'])->name('packing.sessions.close');
        Route::post('/packing/sessions/{id}/cancel', [PackingWorkbenchController::class, 'cancel'])->name('packing.sessions.cancel');
        Route::get('/packing/sessions/{id}/packing-list', [PackingWorkbenchController::class, 'packingList'])->name('packing.sessions.packing-list');
        Route::put('/packing/parcels/{id}', [PackingWorkbenchController::class, 'updateParcel'])->name('packing.parcels.update');
        Route::post('/packing/parcels/{id}/weight', [PackingWorkbenchController::class, 'recordWeight'])->name('packing.parcels.weight');
        Route::post('/packing/parcels/{id}/close', [PackingWorkbenchController::class, 'closeParcel'])->name('packing.parcels.close');
        Route::delete('/packing/parcels/{id}', [PackingWorkbenchController::class, 'deleteParcel'])->name('packing.parcels.destroy');
        Route::get('/packing/parcels/{id}/label', [PackingWorkbenchController::class, 'label'])->name('packing.parcels.label');
    });
