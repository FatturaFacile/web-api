<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController;
use Modules\Wms\Http\Controllers\Enterprise\CommandCenterController;
use Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController;
use Modules\Wms\Http\Controllers\Enterprise\LoadUnitController;
use Modules\Wms\Http\Controllers\Enterprise\ManifestController;
use Modules\Wms\Http\Controllers\Enterprise\ShipmentController;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Enterprise WMS (issue 154): command center overview, warehouse map and heatmap, load units (LPN / SSCC-18) with nesting
| and directed putaway, carrier services, outbound shipments and end-of-day carrier manifests. Same access rules as the
| rest of the WMS (module.access:wms: every member reads, the roles with write access of config/permissions.php change).
*/
Route::prefix('api/v1/wms')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:wms'])
    ->name('api.v1.wms.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/enterprise/overview', [CommandCenterController::class, 'overview'])->name('enterprise.overview');
        Route::get('/warehouses/{id}/map', [CommandCenterController::class, 'map'])->name('warehouses.map');

        Route::get('/load-units', [LoadUnitController::class, 'index'])->name('load-units.index');
        Route::post('/load-units', [LoadUnitController::class, 'store'])->name('load-units.store');
        Route::get('/load-units/{id}', [LoadUnitController::class, 'show'])->name('load-units.show');
        Route::delete('/load-units/{id}', [LoadUnitController::class, 'destroy'])->name('load-units.destroy');
        Route::get('/load-units/{id}/tree', [LoadUnitController::class, 'tree'])->name('load-units.tree');
        Route::get('/load-units/{id}/label', [LoadUnitController::class, 'label'])->name('load-units.label');
        Route::get('/load-units/{id}/putaway-suggestions', [LoadUnitController::class, 'putawaySuggestions'])->name('load-units.putaway-suggestions');
        Route::post('/load-units/{id}/pack', [LoadUnitActionController::class, 'pack'])->name('load-units.pack');
        Route::post('/load-units/{id}/unpack', [LoadUnitActionController::class, 'unpack'])->name('load-units.unpack');
        Route::post('/load-units/{id}/nest', [LoadUnitActionController::class, 'nest'])->name('load-units.nest');
        Route::post('/load-units/{id}/unnest', [LoadUnitActionController::class, 'unnest'])->name('load-units.unnest');
        Route::post('/load-units/{id}/move', [LoadUnitActionController::class, 'move'])->name('load-units.move');
        Route::post('/load-units/{id}/split', [LoadUnitActionController::class, 'split'])->name('load-units.split');
        Route::post('/load-units/{id}/merge', [LoadUnitActionController::class, 'merge'])->name('load-units.merge');
        Route::post('/load-units/{id}/seal', [LoadUnitActionController::class, 'seal'])->name('load-units.seal');
        Route::post('/load-units/{id}/reopen', [LoadUnitActionController::class, 'reopen'])->name('load-units.reopen');
        Route::post('/load-units/{id}/damage', [LoadUnitActionController::class, 'damage'])->name('load-units.damage');

        Route::get('/carrier-services', [CarrierServiceController::class, 'index'])->name('carrier-services.index');
        Route::post('/carrier-services', [CarrierServiceController::class, 'store'])->name('carrier-services.store');
        Route::get('/carrier-services/{id}', [CarrierServiceController::class, 'show'])->name('carrier-services.show');
        Route::put('/carrier-services/{id}', [CarrierServiceController::class, 'update'])->name('carrier-services.update');
        Route::delete('/carrier-services/{id}', [CarrierServiceController::class, 'destroy'])->name('carrier-services.destroy');

        Route::get('/shipments', [ShipmentController::class, 'index'])->name('shipments.index');
        Route::post('/shipments', [ShipmentController::class, 'store'])->name('shipments.store');
        Route::get('/shipments/{id}', [ShipmentController::class, 'show'])->name('shipments.show');
        Route::get('/shipments/{id}/label', [ShipmentController::class, 'label'])->name('shipments.label');
        Route::post('/shipments/{id}/dispatch', [ShipmentController::class, 'dispatch'])->name('shipments.dispatch');
        Route::post('/shipments/{id}/cancel', [ShipmentController::class, 'cancel'])->name('shipments.cancel');

        Route::get('/manifests', [ManifestController::class, 'index'])->name('manifests.index');
        Route::post('/manifests/close', [ManifestController::class, 'close'])->name('manifests.close');
        Route::get('/manifests/{id}', [ManifestController::class, 'show'])->name('manifests.show');
        Route::get('/manifests/{id}/document', [ManifestController::class, 'document'])->name('manifests.document');
        Route::post('/manifests/{id}/dispatch', [ManifestController::class, 'dispatch'])->name('manifests.dispatch');
    });
