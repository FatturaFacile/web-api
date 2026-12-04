<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\DangerousGoods\Http\Controllers\DeliveryNoteAdrController;
use Modules\DangerousGoods\Http\Controllers\EquipmentController;
use Modules\DangerousGoods\Http\Controllers\ProductProfileController;
use Modules\DangerousGoods\Http\Controllers\SdsDeliveryController;
use Modules\DangerousGoods\Http\Controllers\SdsRevisionController;
use Modules\DangerousGoods\Http\Controllers\UnCatalogController;

/*
|--------------------------------------------------------------------------
| Dangerous goods (Mod 236 / Issue #482)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:dangerous_goods'])
    ->group(function (): void {
        Route::get('adr/un-catalog', [UnCatalogController::class, 'index'])->name('adr.un-catalog.index');
        Route::post('adr/un-catalog', [UnCatalogController::class, 'store'])->name('adr.un-catalog.store');
        Route::get('adr/un-catalog/{id}', [UnCatalogController::class, 'show'])->whereUuid('id')->name('adr.un-catalog.show');
        Route::put('adr/un-catalog/{id}', [UnCatalogController::class, 'update'])->whereUuid('id')->name('adr.un-catalog.update');
        Route::delete('adr/un-catalog/{id}', [UnCatalogController::class, 'destroy'])->whereUuid('id')->name('adr.un-catalog.destroy');
        Route::get('adr/mixed-loading-rules', [UnCatalogController::class, 'rules'])->name('adr.mixed-loading-rules.index');

        Route::get('adr/drivers', [EquipmentController::class, 'drivers'])->name('adr.drivers.index');
        Route::post('adr/drivers', [EquipmentController::class, 'storeDriver'])->name('adr.drivers.store');
        Route::put('adr/drivers/{id}', [EquipmentController::class, 'updateDriver'])->whereUuid('id')->name('adr.drivers.update');
        Route::delete('adr/drivers/{id}', [EquipmentController::class, 'destroyDriver'])->whereUuid('id')->name('adr.drivers.destroy');
        Route::get('adr/vehicles', [EquipmentController::class, 'vehicles'])->name('adr.vehicles.index');
        Route::post('adr/vehicles', [EquipmentController::class, 'storeVehicle'])->name('adr.vehicles.store');
        Route::put('adr/vehicles/{id}', [EquipmentController::class, 'updateVehicle'])->whereUuid('id')->name('adr.vehicles.update');
        Route::delete('adr/vehicles/{id}', [EquipmentController::class, 'destroyVehicle'])->whereUuid('id')->name('adr.vehicles.destroy');

        Route::post('adr/calculate-simulation', [DeliveryNoteAdrController::class, 'simulate'])->name('adr.simulate');
        Route::get('ddt/{id}/adr-summary', [DeliveryNoteAdrController::class, 'summary'])->whereUuid('id')->name('adr.ddt.summary');
        Route::put('ddt/{id}/adr-assignment', [DeliveryNoteAdrController::class, 'assign'])->whereUuid('id')->name('adr.ddt.assignment');
        Route::get('ddt/{id}/adr-instructions-pdf', [DeliveryNoteAdrController::class, 'instructions'])->whereUuid('id')->name('adr.ddt.instructions');

        Route::get('products/{id}/dangerous-profile', [ProductProfileController::class, 'show'])->whereUuid('id')->name('adr.profile.show');
        Route::put('products/{id}/dangerous-profile', [ProductProfileController::class, 'update'])->whereUuid('id')->name('adr.profile.update');

        Route::get('products/{id}/sds-revisions', [SdsRevisionController::class, 'index'])->whereUuid('id')->name('adr.sds.index');
        Route::post('products/{id}/sds-revisions', [SdsRevisionController::class, 'store'])->whereUuid('id')->name('adr.sds.store');
        Route::get('sds-revisions/{id}/audience', [SdsRevisionController::class, 'audience'])->whereUuid('id')->name('adr.sds.audience');
        Route::post('sds-revisions/{id}/publish', [SdsRevisionController::class, 'publish'])->whereUuid('id')->name('adr.sds.publish');

        Route::get('sds-deliveries', [SdsDeliveryController::class, 'index'])->name('adr.deliveries.index');
        Route::get('sds-deliveries/export', [SdsDeliveryController::class, 'export'])->name('adr.deliveries.export');
        Route::post('sds-deliveries/manual-send', [SdsDeliveryController::class, 'manualSend'])->name('adr.deliveries.manual-send');
    });
