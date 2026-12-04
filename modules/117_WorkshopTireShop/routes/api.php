<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\WorkshopTireShop\Http\Controllers\BookingController;
use Modules\WorkshopTireShop\Http\Controllers\CampaignController;
use Modules\WorkshopTireShop\Http\Controllers\DictionaryController;
use Modules\WorkshopTireShop\Http\Controllers\PlannerController;
use Modules\WorkshopTireShop\Http\Controllers\TariffController;
use Modules\WorkshopTireShop\Http\Controllers\TireDepositController;
use Modules\WorkshopTireShop\Http\Controllers\VehicleController;
use Modules\WorkshopTireShop\Http\Controllers\WorkOrderController;

/*
|--------------------------------------------------------------------------
| Workshop and tire shop vertical (Mod 124 / Issue #370)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/workshop-tire-shop')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:workshop_tire_shop'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('workshop-tire-shop.dictionary');
        Route::get('dashboard', [DictionaryController::class, 'dashboard'])->name('workshop-tire-shop.dashboard');
        Route::post('setup/provision', [DictionaryController::class, 'provision'])->name('workshop-tire-shop.provision');
        Route::get('regulatory/preview', [DictionaryController::class, 'regulatoryPreview'])->name('workshop-tire-shop.regulatory.preview');

        Route::get('vehicles', [VehicleController::class, 'index'])->name('workshop-tire-shop.vehicles.index');
        Route::post('vehicles', [VehicleController::class, 'store'])->name('workshop-tire-shop.vehicles.store');
        Route::get('vehicles/lookup', [VehicleController::class, 'lookup'])->name('workshop-tire-shop.vehicles.lookup');
        Route::get('vehicles/{id}', [VehicleController::class, 'show'])->whereUuid('id')->name('workshop-tire-shop.vehicles.show');
        Route::put('vehicles/{id}', [VehicleController::class, 'update'])->whereUuid('id')->name('workshop-tire-shop.vehicles.update');
        Route::delete('vehicles/{id}', [VehicleController::class, 'destroy'])->whereUuid('id')->name('workshop-tire-shop.vehicles.destroy');
        Route::get('vehicles/{id}/overview', [VehicleController::class, 'overview'])->whereUuid('id')->name('workshop-tire-shop.vehicles.overview');
        Route::get('vehicles/{id}/service-history', [VehicleController::class, 'history'])->whereUuid('id')->name('workshop-tire-shop.service-history.index');
        Route::post('vehicles/{id}/service-history', [VehicleController::class, 'addHistory'])->whereUuid('id')->name('workshop-tire-shop.service-history.store');

        Route::get('tire-deposits', [TireDepositController::class, 'index'])->name('workshop-tire-shop.deposits.index');
        Route::post('tire-deposits', [TireDepositController::class, 'checkIn'])->name('workshop-tire-shop.deposits.check-in');
        Route::get('tire-deposits/picking-queue', [TireDepositController::class, 'pickingQueue'])->name('workshop-tire-shop.deposits.picking-queue');
        Route::get('tire-deposits/warehouse-map', [TireDepositController::class, 'warehouseMap'])->name('workshop-tire-shop.deposits.warehouse-map');
        Route::get('tire-deposits/{id}', [TireDepositController::class, 'show'])->whereUuid('id')->name('workshop-tire-shop.deposits.show');
        Route::get('tire-deposits/{id}/labels', [TireDepositController::class, 'labels'])->whereUuid('id')->name('workshop-tire-shop.deposits.labels');
        Route::get('tire-deposits/{id}/receipt', [TireDepositController::class, 'receipt'])->whereUuid('id')->name('workshop-tire-shop.deposits.receipt');
        Route::post('tire-deposits/{id}/request-picking', [TireDepositController::class, 'requestPicking'])->whereUuid('id')->name('workshop-tire-shop.deposits.request-picking');
        Route::post('tire-deposits/{id}/prepare', [TireDepositController::class, 'prepare'])->whereUuid('id')->name('workshop-tire-shop.deposits.prepare');
        Route::post('tire-deposits/{id}/check-out', [TireDepositController::class, 'checkOut'])->whereUuid('id')->name('workshop-tire-shop.deposits.check-out');
        Route::post('tire-deposits/{id}/return-to-rack', [TireDepositController::class, 'returnToRack'])->whereUuid('id')->name('workshop-tire-shop.deposits.return-to-rack');
        Route::post('tire-deposits/{id}/dispose', [TireDepositController::class, 'dispose'])->whereUuid('id')->name('workshop-tire-shop.deposits.dispose');

        Route::get('storage-tariffs', [TariffController::class, 'index'])->name('workshop-tire-shop.storage-tariffs.index');
        Route::post('storage-tariffs', [TariffController::class, 'store'])->name('workshop-tire-shop.storage-tariffs.store');
        Route::put('storage-tariffs/{id}', [TariffController::class, 'update'])->whereUuid('id')->name('workshop-tire-shop.storage-tariffs.update');
        Route::get('tariffs/pfu', [TariffController::class, 'pfu'])->name('workshop-tire-shop.tariffs.pfu');
        Route::get('tariffs/ch-disposal', [TariffController::class, 'chDisposal'])->name('workshop-tire-shop.tariffs.ch-disposal');

        Route::get('work-orders', [WorkOrderController::class, 'index'])->name('workshop-tire-shop.work-orders.index');
        Route::post('work-orders', [WorkOrderController::class, 'store'])->name('workshop-tire-shop.work-orders.store');
        Route::get('work-orders/{id}', [WorkOrderController::class, 'show'])->whereUuid('id')->name('workshop-tire-shop.work-orders.show');
        Route::put('work-orders/{id}', [WorkOrderController::class, 'update'])->whereUuid('id')->name('workshop-tire-shop.work-orders.update');
        Route::post('work-orders/{id}/transition', [WorkOrderController::class, 'transition'])->whereUuid('id')->name('workshop-tire-shop.work-orders.transition');
        Route::post('work-orders/{id}/invoice-preview', [WorkOrderController::class, 'invoicePreview'])->whereUuid('id')->name('workshop-tire-shop.work-orders.invoice-preview');
        Route::post('work-orders/{id}/invoice', [WorkOrderController::class, 'invoice'])->whereUuid('id')->name('workshop-tire-shop.work-orders.invoice');

        Route::get('planner', [PlannerController::class, 'planner'])->name('workshop-tire-shop.planner');
        Route::get('bays', [PlannerController::class, 'bays'])->name('workshop-tire-shop.bays.index');
        Route::post('bays', [PlannerController::class, 'store'])->name('workshop-tire-shop.bays.store');
        Route::put('bays/{id}', [PlannerController::class, 'update'])->whereUuid('id')->name('workshop-tire-shop.bays.update');

        Route::get('booking/slots', [BookingController::class, 'slots'])->name('workshop-tire-shop.booking.slots');
        Route::post('booking', [BookingController::class, 'book'])->name('workshop-tire-shop.booking.store');

        Route::get('campaigns/settings', [CampaignController::class, 'settings'])->name('workshop-tire-shop.campaigns.settings');
        Route::put('campaigns/settings', [CampaignController::class, 'updateSettings'])->name('workshop-tire-shop.campaigns.settings.update');
        Route::get('campaigns/runs', [CampaignController::class, 'runs'])->name('workshop-tire-shop.campaigns.runs');
        Route::post('campaigns/run', [CampaignController::class, 'run'])->name('workshop-tire-shop.campaigns.run');
        Route::get('campaigns/runs/{id}/dispatches', [CampaignController::class, 'dispatches'])->whereUuid('id')->name('workshop-tire-shop.campaigns.dispatches');
    });
