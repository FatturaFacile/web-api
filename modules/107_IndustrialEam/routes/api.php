<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\IndustrialEam\Http\Controllers\AssetController;
use Modules\IndustrialEam\Http\Controllers\CockpitController;
use Modules\IndustrialEam\Http\Controllers\PlanController;
use Modules\IndustrialEam\Http\Controllers\SafetyRegisterController;
use Modules\IndustrialEam\Http\Controllers\SpareController;
use Modules\IndustrialEam\Http\Controllers\WorkOrderController;

/*
|--------------------------------------------------------------------------
| Industrial EAM / CMMS: asset hierarchy, preventive plans, breakdown dispatch, work orders with LOTO, MRO spares, KPIs and the safety register (Mod 149 / Issue #395)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/eam')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:industrial_eam'])
    ->group(function (): void {
        Route::get('dashboard', [CockpitController::class, 'dashboard'])->name('eam.dashboard');
        Route::get('schedule-calendar', [CockpitController::class, 'calendar'])->name('eam.calendar');
        Route::get('dictionary', [CockpitController::class, 'dictionary'])->name('eam.dictionary');
        Route::get('catalogs', [CockpitController::class, 'catalogs'])->name('eam.catalogs');

        Route::get('lookups/work-centers', [CockpitController::class, 'workCenters'])->name('eam.lookups.work-centers');
        Route::get('lookups/warehouses', [CockpitController::class, 'warehouses'])->name('eam.lookups.warehouses');
        Route::get('lookups/suppliers', [CockpitController::class, 'suppliers'])->name('eam.lookups.suppliers');
        Route::get('lookups/items', [CockpitController::class, 'items'])->name('eam.lookups.items');
        Route::get('lookups/users', [CockpitController::class, 'users'])->name('eam.lookups.users');

        Route::get('assets', [AssetController::class, 'index'])->name('eam.assets.index');
        Route::get('assets/tree', [AssetController::class, 'tree'])->name('eam.assets.tree');
        Route::get('assets/by-qr/{tag}', [AssetController::class, 'byQr'])->where('tag', '.+')->name('eam.assets.by-qr');
        Route::post('assets', [AssetController::class, 'store'])->name('eam.assets.store');
        Route::get('assets/{id}', [AssetController::class, 'show'])->whereUuid('id')->name('eam.assets.show');
        Route::put('assets/{id}', [AssetController::class, 'update'])->whereUuid('id')->name('eam.assets.update');
        Route::delete('assets/{id}', [AssetController::class, 'destroy'])->whereUuid('id')->name('eam.assets.destroy');
        Route::post('assets/{id}/counters', [AssetController::class, 'counters'])->whereUuid('id')->name('eam.assets.counters');
        Route::get('assets/{id}/kpis', [AssetController::class, 'kpis'])->whereUuid('id')->name('eam.assets.kpis');

        Route::get('preventive-plans', [PlanController::class, 'index'])->name('eam.plans.index');
        Route::post('preventive-plans', [PlanController::class, 'store'])->name('eam.plans.store');
        Route::post('preventive-plans/evaluate', [PlanController::class, 'evaluate'])->name('eam.plans.evaluate');
        Route::get('preventive-plans/{id}', [PlanController::class, 'show'])->whereUuid('id')->name('eam.plans.show');
        Route::put('preventive-plans/{id}', [PlanController::class, 'update'])->whereUuid('id')->name('eam.plans.update');
        Route::delete('preventive-plans/{id}', [PlanController::class, 'destroy'])->whereUuid('id')->name('eam.plans.destroy');

        Route::get('work-orders', [WorkOrderController::class, 'index'])->name('eam.work-orders.index');
        Route::post('work-orders', [WorkOrderController::class, 'store'])->name('eam.work-orders.store');
        Route::post('work-orders/breakdown', [WorkOrderController::class, 'breakdown'])->name('eam.work-orders.breakdown');
        Route::get('work-orders/{id}', [WorkOrderController::class, 'show'])->whereUuid('id')->name('eam.work-orders.show');
        Route::put('work-orders/{id}', [WorkOrderController::class, 'update'])->whereUuid('id')->name('eam.work-orders.update');
        Route::post('work-orders/{id}/assign', [WorkOrderController::class, 'assign'])->whereUuid('id')->name('eam.work-orders.assign');
        Route::post('work-orders/{id}/sign-loto', [WorkOrderController::class, 'signLoto'])->whereUuid('id')->name('eam.work-orders.sign-loto');
        Route::post('work-orders/{id}/start', [WorkOrderController::class, 'start'])->whereUuid('id')->name('eam.work-orders.start');
        Route::post('work-orders/{id}/pending-parts', [WorkOrderController::class, 'pendingParts'])->whereUuid('id')->name('eam.work-orders.pending-parts');
        Route::post('work-orders/{id}/consume-parts', [WorkOrderController::class, 'consumeParts'])->whereUuid('id')->name('eam.work-orders.consume-parts');
        Route::post('work-orders/{id}/complete', [WorkOrderController::class, 'complete'])->whereUuid('id')->name('eam.work-orders.complete');
        Route::post('work-orders/{id}/verify-close', [WorkOrderController::class, 'verifyClose'])->whereUuid('id')->name('eam.work-orders.verify-close');
        Route::post('work-orders/{id}/cancel', [WorkOrderController::class, 'cancel'])->whereUuid('id')->name('eam.work-orders.cancel');

        Route::get('mro-spares', [SpareController::class, 'index'])->name('eam.spares.index');
        Route::get('mro-spares/alerts', [SpareController::class, 'alerts'])->name('eam.spares.alerts');
        Route::post('mro-spares', [SpareController::class, 'store'])->name('eam.spares.store');
        Route::put('mro-spares/{id}', [SpareController::class, 'update'])->whereUuid('id')->name('eam.spares.update');
        Route::delete('mro-spares/{id}', [SpareController::class, 'destroy'])->whereUuid('id')->name('eam.spares.destroy');

        Route::get('safety-register', [SafetyRegisterController::class, 'index'])->name('eam.register.index');
        Route::get('safety-register/due', [SafetyRegisterController::class, 'due'])->name('eam.register.due');
        Route::get('safety-register/export', [SafetyRegisterController::class, 'export'])->name('eam.register.export');
        Route::post('safety-register/inspections', [SafetyRegisterController::class, 'inspection'])->name('eam.register.inspection');
        Route::get('safety-register/schedules', [SafetyRegisterController::class, 'schedules'])->name('eam.schedules.index');
        Route::post('safety-register/schedules', [SafetyRegisterController::class, 'storeSchedule'])->name('eam.schedules.store');
        Route::put('safety-register/schedules/{id}', [SafetyRegisterController::class, 'updateSchedule'])->whereUuid('id')->name('eam.schedules.update');
        Route::delete('safety-register/schedules/{id}', [SafetyRegisterController::class, 'destroySchedule'])->whereUuid('id')->name('eam.schedules.destroy');
    });
