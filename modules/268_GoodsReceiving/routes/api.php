<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\GoodsReceiving\Http\Controllers\GoodsReceiptController;
use Modules\GoodsReceiving\Http\Controllers\GoodsReceivingLookupController;
use Modules\GoodsReceiving\Http\Controllers\GoodsReceivingSettingsController;

/*
|--------------------------------------------------------------------------
| Goods receipt and incoming quality control (Mod 047 / Issue #340)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/goods-receipts')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:procurement'])
    ->group(function (): void {
        // Fixed paths first: they must not be taken for a receipt id.
        Route::get('po-lookup', [GoodsReceivingLookupController::class, 'purchaseOrders'])->name('goods-receiving.po-lookup');
        Route::get('lookups/warehouses', [GoodsReceivingLookupController::class, 'warehouses'])->name('goods-receiving.lookups.warehouses');
        Route::get('lookups/locations', [GoodsReceivingLookupController::class, 'locations'])->name('goods-receiving.lookups.locations');
        Route::get('lookups/suppliers', [GoodsReceivingLookupController::class, 'suppliers'])->name('goods-receiving.lookups.suppliers');
        Route::get('lookups/items', [GoodsReceivingLookupController::class, 'items'])->name('goods-receiving.lookups.items');

        Route::get('tolerance-settings', [GoodsReceivingSettingsController::class, 'tolerances'])->name('goods-receiving.tolerances.index');
        Route::put('tolerance-settings', [GoodsReceivingSettingsController::class, 'saveTolerance'])->name('goods-receiving.tolerances.save');
        Route::delete('tolerance-settings/{id}', [GoodsReceivingSettingsController::class, 'deleteTolerance'])->whereUuid('id')->name('goods-receiving.tolerances.delete');
        Route::get('qc-rules', [GoodsReceivingSettingsController::class, 'qcRules'])->name('goods-receiving.qc-rules.index');
        Route::put('qc-rules', [GoodsReceivingSettingsController::class, 'saveQcRule'])->name('goods-receiving.qc-rules.save');
        Route::delete('qc-rules/{id}', [GoodsReceivingSettingsController::class, 'deleteQcRule'])->whereUuid('id')->name('goods-receiving.qc-rules.delete');

        Route::get('/', [GoodsReceiptController::class, 'index'])->name('goods-receiving.index');
        Route::post('/', [GoodsReceiptController::class, 'store'])->name('goods-receiving.store');
        Route::get('{id}', [GoodsReceiptController::class, 'show'])->whereUuid('id')->name('goods-receiving.show');
        Route::put('{id}', [GoodsReceiptController::class, 'update'])->whereUuid('id')->name('goods-receiving.update');
        Route::delete('{id}', [GoodsReceiptController::class, 'destroy'])->whereUuid('id')->name('goods-receiving.destroy');
        Route::post('{id}/post', [GoodsReceiptController::class, 'post'])->whereUuid('id')->name('goods-receiving.post');
        Route::post('{id}/approve-tolerance', [GoodsReceiptController::class, 'approveTolerance'])->whereUuid('id')->name('goods-receiving.approve-tolerance');
        Route::post('{id}/reject-tolerance', [GoodsReceiptController::class, 'rejectTolerance'])->whereUuid('id')->name('goods-receiving.reject-tolerance');
        Route::post('{id}/cancel', [GoodsReceiptController::class, 'cancel'])->whereUuid('id')->name('goods-receiving.cancel');
        Route::post('{id}/lines/{lineId}/quality-resolution', [GoodsReceiptController::class, 'resolveQuality'])->whereUuid(['id', 'lineId'])->name('goods-receiving.quality-resolution');
        Route::post('{id}/lines/{lineId}/ncr', [GoodsReceiptController::class, 'raiseNcr'])->whereUuid(['id', 'lineId'])->name('goods-receiving.raise-ncr');
        Route::get('{id}/voucher', [GoodsReceiptController::class, 'voucher'])->whereUuid('id')->name('goods-receiving.voucher');
        Route::get('{id}/voucher-pdf', [GoodsReceiptController::class, 'voucherPdf'])->whereUuid('id')->name('goods-receiving.voucher-pdf');
    });
