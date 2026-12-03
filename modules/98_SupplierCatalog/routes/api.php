<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController;
use Modules\SupplierCatalog\Http\Controllers\ImportController;
use Modules\SupplierCatalog\Http\Controllers\ItemController;
use Modules\SupplierCatalog\Http\Controllers\PriceComparisonController;
use Modules\SupplierCatalog\Http\Controllers\PriceDiffController;

/*
|--------------------------------------------------------------------------
| Universal supplier catalogue and price comparison (Mod 205 / Issue #451)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/supplier-catalog')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:supplier_catalog'])
    ->group(function (): void {
        Route::get('catalogs', [ItemController::class, 'catalogs'])->name('supplier-catalog.catalogs');

        Route::get('imports', [ImportController::class, 'index'])->name('supplier-catalog.imports.index');
        Route::post('imports', [ImportController::class, 'store'])->name('supplier-catalog.imports.store');
        Route::get('imports/{id}', [ImportController::class, 'show'])->whereUuid('id')->name('supplier-catalog.imports.show');
        Route::delete('imports/{id}', [ImportController::class, 'destroy'])->whereUuid('id')->name('supplier-catalog.imports.destroy');

        Route::get('items', [ItemController::class, 'index'])->name('supplier-catalog.items.index');
        Route::get('items/facets', [ItemController::class, 'facets'])->name('supplier-catalog.items.facets');
        Route::get('items/{id}', [ItemController::class, 'show'])->whereUuid('id')->name('supplier-catalog.items.show');
        Route::post('items/{id}/promote', [ItemController::class, 'promote'])->whereUuid('id')->name('supplier-catalog.items.promote');

        Route::get('discount-matrices', [DiscountMatrixController::class, 'index'])->name('supplier-catalog.discounts.index');
        Route::post('discount-matrices', [DiscountMatrixController::class, 'store'])->name('supplier-catalog.discounts.store');
        Route::post('discount-matrices/import-metel', [ImportController::class, 'importMetelDiscounts'])->name('supplier-catalog.discounts.import-metel');
        Route::get('discount-matrices/{id}', [DiscountMatrixController::class, 'show'])->whereUuid('id')->name('supplier-catalog.discounts.show');
        Route::put('discount-matrices/{id}', [DiscountMatrixController::class, 'update'])->whereUuid('id')->name('supplier-catalog.discounts.update');
        Route::delete('discount-matrices/{id}', [DiscountMatrixController::class, 'destroy'])->whereUuid('id')->name('supplier-catalog.discounts.destroy');

        Route::post('price-comparison/evaluate', [PriceComparisonController::class, 'evaluate'])->name('supplier-catalog.comparison.evaluate');
        Route::post('price-comparison/create-purchase-orders', [PriceComparisonController::class, 'createPurchaseOrders'])->name('supplier-catalog.comparison.purchase-orders');

        Route::get('price-diffs', [PriceDiffController::class, 'index'])->name('supplier-catalog.diffs.index');
        Route::get('price-diffs/{reportId}', [PriceDiffController::class, 'show'])->whereUuid('reportId')->name('supplier-catalog.diffs.show');
        Route::post('price-diffs/{reportId}/recalculate-margins', [PriceDiffController::class, 'recalculateMargins'])->whereUuid('reportId')->name('supplier-catalog.diffs.recalculate');
    });
