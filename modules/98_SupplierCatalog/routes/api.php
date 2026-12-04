<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierCatalog\Http\Controllers\DiscountMatrixController;
use Modules\SupplierCatalog\Http\Controllers\EtimMappingController;
use Modules\SupplierCatalog\Http\Controllers\ImportController;
use Modules\SupplierCatalog\Http\Controllers\ItemController;
use Modules\SupplierCatalog\Http\Controllers\OriginDocumentController;
use Modules\SupplierCatalog\Http\Controllers\OriginStatusController;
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

        Route::get('etim-mappings', [EtimMappingController::class, 'index'])->name('supplier-catalog.etim-mappings.index');
        Route::post('etim-mappings', [EtimMappingController::class, 'store'])->name('supplier-catalog.etim-mappings.store');
        Route::post('etim-mappings/apply', [EtimMappingController::class, 'apply'])->name('supplier-catalog.etim-mappings.apply');
        Route::put('etim-mappings/{id}', [EtimMappingController::class, 'update'])->whereUuid('id')->name('supplier-catalog.etim-mappings.update');
        Route::delete('etim-mappings/{id}', [EtimMappingController::class, 'destroy'])->whereUuid('id')->name('supplier-catalog.etim-mappings.destroy');

        Route::get('origin-statuses', [OriginStatusController::class, 'index'])->name('supplier-catalog.origin-statuses.index');
        Route::post('origin-statuses', [OriginStatusController::class, 'store'])->name('supplier-catalog.origin-statuses.store');
        Route::get('origin-statuses/{id}', [OriginStatusController::class, 'show'])->whereUuid('id')->name('supplier-catalog.origin-statuses.show');
        Route::put('origin-statuses/{id}', [OriginStatusController::class, 'update'])->whereUuid('id')->name('supplier-catalog.origin-statuses.update');
        Route::delete('origin-statuses/{id}', [OriginStatusController::class, 'destroy'])->whereUuid('id')->name('supplier-catalog.origin-statuses.destroy');

        Route::get('origin-documents', [OriginDocumentController::class, 'index'])->name('supplier-catalog.origin-documents.index');
        Route::get('origin-documents/expiring', [OriginDocumentController::class, 'expiring'])->name('supplier-catalog.origin-documents.expiring');
        Route::post('origin-documents', [OriginDocumentController::class, 'store'])->name('supplier-catalog.origin-documents.store');
        Route::get('origin-documents/{id}', [OriginDocumentController::class, 'show'])->whereUuid('id')->name('supplier-catalog.origin-documents.show');
        Route::post('origin-documents/{id}', [OriginDocumentController::class, 'update'])->whereUuid('id')->name('supplier-catalog.origin-documents.update');
        Route::delete('origin-documents/{id}', [OriginDocumentController::class, 'destroy'])->whereUuid('id')->name('supplier-catalog.origin-documents.destroy');
        Route::get('origin-documents/{id}/file', [OriginDocumentController::class, 'file'])->whereUuid('id')->name('supplier-catalog.origin-documents.file');

        Route::post('price-comparison/evaluate', [PriceComparisonController::class, 'evaluate'])->name('supplier-catalog.comparison.evaluate');
        Route::post('price-comparison/create-purchase-orders', [PriceComparisonController::class, 'createPurchaseOrders'])->name('supplier-catalog.comparison.purchase-orders');

        Route::get('price-diffs', [PriceDiffController::class, 'index'])->name('supplier-catalog.diffs.index');
        Route::get('price-diffs/{reportId}', [PriceDiffController::class, 'show'])->whereUuid('reportId')->name('supplier-catalog.diffs.show');
        Route::post('price-diffs/{reportId}/recalculate-margins', [PriceDiffController::class, 'recalculateMargins'])->whereUuid('reportId')->name('supplier-catalog.diffs.recalculate');
    });
