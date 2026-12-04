<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Cmms\Http\Controllers\AssetController;
use Modules\Cmms\Http\Controllers\PlanController;
use Modules\Cmms\Http\Controllers\ReorderRequestController;
use Modules\Cmms\Http\Controllers\ReportController;
use Modules\Cmms\Http\Controllers\SparePartController;
use Modules\Cmms\Http\Controllers\TelemetryController;
use Modules\Cmms\Http\Controllers\WorkOrderController;

/*
|--------------------------------------------------------------------------
| CMMS: preventive, scheduled and corrective maintenance (Issue #202)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/cmms')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:cmms'])
    ->group(function (): void {
        // Asset registry, meters and bill of materials
        Route::get('assets', [AssetController::class, 'index'])->name('cmms.assets.index');
        Route::get('assets/tree', [AssetController::class, 'tree'])->name('cmms.assets.tree');
        Route::post('assets', [AssetController::class, 'store'])->name('cmms.assets.store');
        Route::get('assets/{id}', [AssetController::class, 'show'])->whereUuid('id')->name('cmms.assets.show');
        Route::put('assets/{id}', [AssetController::class, 'update'])->whereUuid('id')->name('cmms.assets.update');
        Route::delete('assets/{id}', [AssetController::class, 'destroy'])->whereUuid('id')->name('cmms.assets.destroy');
        Route::post('assets/{id}/move', [AssetController::class, 'move'])->whereUuid('id')->name('cmms.assets.move');
        Route::get('assets/{id}/summary', [AssetController::class, 'summary'])->whereUuid('id')->name('cmms.assets.summary');
        Route::get('assets/{id}/meter-readings', [AssetController::class, 'readings'])->whereUuid('id')->name('cmms.assets.readings.index');
        Route::post('assets/{id}/meter-readings', [AssetController::class, 'storeReading'])->whereUuid('id')->name('cmms.assets.readings.store');
        Route::get('assets/{id}/spare-parts', [AssetController::class, 'spareParts'])->whereUuid('id')->name('cmms.assets.spare-parts.index');
        Route::post('assets/{id}/spare-parts', [AssetController::class, 'storeSparePart'])->whereUuid('id')->name('cmms.assets.spare-parts.store');

        // IoT / MES ingestion
        Route::post('telemetry/readings', [TelemetryController::class, 'ingest'])->name('cmms.telemetry.ingest');
        Route::post('telemetry/readings/batch', [TelemetryController::class, 'batch'])->name('cmms.telemetry.batch');

        // Preventive plans
        Route::get('plans', [PlanController::class, 'index'])->name('cmms.plans.index');
        Route::get('plans/calendar', [PlanController::class, 'calendar'])->name('cmms.plans.calendar');
        Route::post('plans/evaluate', [PlanController::class, 'evaluate'])->name('cmms.plans.evaluate');
        Route::post('plans', [PlanController::class, 'store'])->name('cmms.plans.store');
        Route::get('plans/{id}', [PlanController::class, 'show'])->whereUuid('id')->name('cmms.plans.show');
        Route::put('plans/{id}', [PlanController::class, 'update'])->whereUuid('id')->name('cmms.plans.update');
        Route::delete('plans/{id}', [PlanController::class, 'destroy'])->whereUuid('id')->name('cmms.plans.destroy');
        Route::post('plans/{id}/generate', [PlanController::class, 'generate'])->whereUuid('id')->name('cmms.plans.generate');

        // Work orders
        Route::get('work-orders', [WorkOrderController::class, 'index'])->name('cmms.work-orders.index');
        Route::post('work-orders', [WorkOrderController::class, 'store'])->name('cmms.work-orders.store');
        Route::post('work-orders/breakdown', [WorkOrderController::class, 'breakdown'])->name('cmms.work-orders.breakdown');
        Route::get('work-orders/{id}', [WorkOrderController::class, 'show'])->whereUuid('id')->name('cmms.work-orders.show');
        Route::put('work-orders/{id}', [WorkOrderController::class, 'update'])->whereUuid('id')->name('cmms.work-orders.update');
        Route::delete('work-orders/{id}', [WorkOrderController::class, 'destroy'])->whereUuid('id')->name('cmms.work-orders.destroy');
        Route::post('work-orders/{id}/transition', [WorkOrderController::class, 'transition'])->whereUuid('id')->name('cmms.work-orders.transition');
        Route::post('work-orders/{id}/assign', [WorkOrderController::class, 'assign'])->whereUuid('id')->name('cmms.work-orders.assign');
        Route::post('work-orders/{id}/tasks/{taskId}/result', [WorkOrderController::class, 'taskResult'])->whereUuid(['id', 'taskId'])->name('cmms.work-orders.tasks.result');
        Route::post('work-orders/{id}/timer/start', [WorkOrderController::class, 'timerStart'])->whereUuid('id')->name('cmms.work-orders.timer.start');
        Route::post('work-orders/{id}/timer/stop', [WorkOrderController::class, 'timerStop'])->whereUuid('id')->name('cmms.work-orders.timer.stop');
        Route::post('work-orders/{id}/time-logs', [WorkOrderController::class, 'timeLog'])->whereUuid('id')->name('cmms.work-orders.time-logs.store');
        Route::post('work-orders/{id}/parts', [WorkOrderController::class, 'addPart'])->whereUuid('id')->name('cmms.work-orders.parts.store');
        Route::post('work-orders/{id}/parts/{partId}/consume', [WorkOrderController::class, 'consumePart'])->whereUuid(['id', 'partId'])->name('cmms.work-orders.parts.consume');

        // Critical spare parts and reorders
        Route::get('spare-parts', [SparePartController::class, 'index'])->name('cmms.spare-parts.index');
        Route::post('spare-parts', [SparePartController::class, 'store'])->name('cmms.spare-parts.store');
        Route::put('spare-parts/{id}', [SparePartController::class, 'update'])->whereUuid('id')->name('cmms.spare-parts.update');
        Route::delete('spare-parts/{id}', [SparePartController::class, 'destroy'])->whereUuid('id')->name('cmms.spare-parts.destroy');
        Route::get('reorder-requests', [ReorderRequestController::class, 'index'])->name('cmms.reorder-requests.index');
        Route::post('reorder-requests', [ReorderRequestController::class, 'store'])->name('cmms.reorder-requests.store');
        Route::post('reorder-requests/evaluate', [ReorderRequestController::class, 'evaluate'])->name('cmms.reorder-requests.evaluate');
        Route::post('reorder-requests/{id}/approve', [ReorderRequestController::class, 'approve'])->whereUuid('id')->name('cmms.reorder-requests.approve');
        Route::post('reorder-requests/{id}/reject', [ReorderRequestController::class, 'reject'])->whereUuid('id')->name('cmms.reorder-requests.reject');

        // Reliability and cost reports
        Route::get('reports/dashboard', [ReportController::class, 'dashboard'])->name('cmms.reports.dashboard');
        Route::get('reports/reliability', [ReportController::class, 'reliability'])->name('cmms.reports.reliability');
        Route::get('reports/pareto', [ReportController::class, 'pareto'])->name('cmms.reports.pareto');
        Route::get('reports/costs', [ReportController::class, 'costs'])->name('cmms.reports.costs');
    });
