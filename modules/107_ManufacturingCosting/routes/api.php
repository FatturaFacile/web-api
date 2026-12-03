<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ManufacturingCosting\Http\Controllers\CoProductRuleController;
use Modules\ManufacturingCosting\Http\Controllers\CostingReportController;
use Modules\ManufacturingCosting\Http\Controllers\ProductionOrderCostController;
use Modules\ManufacturingCosting\Http\Controllers\StandardCostVersionController;

/*
|--------------------------------------------------------------------------
| Manufacturing costing (Mod 067 / Issue #344)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/manufacturing/costing')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:manufacturing_costing'])
    ->group(function (): void {
        Route::get('rollup-versions', [StandardCostVersionController::class, 'index'])->name('manufacturing.costing.versions.index');
        Route::post('rollup-versions', [StandardCostVersionController::class, 'store'])->name('manufacturing.costing.versions.store');
        Route::get('rollup-versions/{id}', [StandardCostVersionController::class, 'show'])->whereUuid('id')->name('manufacturing.costing.versions.show');
        Route::put('rollup-versions/{id}', [StandardCostVersionController::class, 'update'])->whereUuid('id')->name('manufacturing.costing.versions.update');
        Route::delete('rollup-versions/{id}', [StandardCostVersionController::class, 'destroy'])->whereUuid('id')->name('manufacturing.costing.versions.destroy');
        Route::post('rollup-versions/{id}/freeze', [StandardCostVersionController::class, 'freeze'])->whereUuid('id')->name('manufacturing.costing.versions.freeze');
        Route::post('rollup-versions/{id}/archive', [StandardCostVersionController::class, 'archive'])->whereUuid('id')->name('manufacturing.costing.versions.archive');
        Route::get('rollup-versions/{id}/items', [StandardCostVersionController::class, 'items'])->whereUuid('id')->name('manufacturing.costing.versions.items');
        Route::get('rollup-versions/{id}/tree', [StandardCostVersionController::class, 'tree'])->whereUuid('id')->name('manufacturing.costing.versions.tree');

        Route::get('orders', [ProductionOrderCostController::class, 'index'])->name('manufacturing.costing.orders.index');
        Route::get('orders/{orderId}', [ProductionOrderCostController::class, 'show'])->whereUuid('orderId')->name('manufacturing.costing.orders.show');
        Route::get('orders/{orderId}/entries', [ProductionOrderCostController::class, 'entries'])->whereUuid('orderId')->name('manufacturing.costing.orders.entries');
        Route::post('orders/{orderId}/entries', [ProductionOrderCostController::class, 'postEntry'])->whereUuid('orderId')->name('manufacturing.costing.orders.entries.store');
        Route::get('orders/{orderId}/variances', [ProductionOrderCostController::class, 'variances'])->whereUuid('orderId')->name('manufacturing.costing.orders.variances');
        Route::patch('orders/{orderId}/ledger', [ProductionOrderCostController::class, 'updateLedger'])->whereUuid('orderId')->name('manufacturing.costing.orders.ledger');
        Route::post('orders/{orderId}/settlement/preview', [ProductionOrderCostController::class, 'preview'])->whereUuid('orderId')->name('manufacturing.costing.orders.preview');
        Route::post('orders/{orderId}/settle', [ProductionOrderCostController::class, 'settle'])->whereUuid('orderId')->name('manufacturing.costing.orders.settle');

        Route::get('co-product-rules', [CoProductRuleController::class, 'index'])->name('manufacturing.costing.rules.index');
        Route::post('co-product-rules', [CoProductRuleController::class, 'store'])->name('manufacturing.costing.rules.store');
        Route::put('co-product-rules/{id}', [CoProductRuleController::class, 'update'])->whereUuid('id')->name('manufacturing.costing.rules.update');
        Route::delete('co-product-rules/{id}', [CoProductRuleController::class, 'destroy'])->whereUuid('id')->name('manufacturing.costing.rules.destroy');

        Route::get('reports/variance-analysis', [CostingReportController::class, 'varianceAnalysis'])->name('manufacturing.costing.reports.variance');
        Route::get('reports/wip-valuation', [CostingReportController::class, 'wipValuation'])->name('manufacturing.costing.reports.wip');
        Route::get('reports/export', [CostingReportController::class, 'export'])->name('manufacturing.costing.reports.export');
    });
