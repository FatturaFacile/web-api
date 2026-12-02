<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController;

Route::prefix('api/v1/scrap-metal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:inventory'])
    ->group(function (): void {
        Route::get('/dashboard', [ScrapMetalTradingController::class, 'dashboard']);

        Route::get('/tickets', [ScrapMetalTradingController::class, 'indexTickets']);
        Route::post('/tickets', [ScrapMetalTradingController::class, 'storeTicket']);
        Route::get('/tickets/{id}', [ScrapMetalTradingController::class, 'showTicket']);
        Route::post('/tickets/{id}/tare', [ScrapMetalTradingController::class, 'recordSecondWeigh']);
        Route::post('/tickets/{id}/finalize', [ScrapMetalTradingController::class, 'finalizeTicket']);
        Route::post('/tickets/{id}/scale-reading', [ScrapMetalTradingController::class, 'ingestScaleReading']);
        Route::post('/tickets/{id}/photos', [ScrapMetalTradingController::class, 'uploadPhotos']);
        Route::get('/tickets/{id}/acceptance-report', [ScrapMetalTradingController::class, 'acceptanceReportPdf']);
        Route::post('/tickets/{id}/reverse-charge-invoice', [ScrapMetalTradingController::class, 'generateReverseChargeInvoice']);

        Route::get('/vehicle-tares', [ScrapMetalTradingController::class, 'indexVehicleTares']);
        Route::post('/vehicle-tares', [ScrapMetalTradingController::class, 'storeVehicleTare']);
        Route::get('/vehicle-tares/lookup/{plate}', [ScrapMetalTradingController::class, 'lookupVehicleTare']);

        Route::get('/lme-quotes', [ScrapMetalTradingController::class, 'indexLmeQuotes']);
        Route::post('/lme-quotes', [ScrapMetalTradingController::class, 'upsertLmeQuote']);
        Route::post('/lme-quotes/sync', [ScrapMetalTradingController::class, 'syncLmeQuotes']);

        Route::get('/fixing-contracts', [ScrapMetalTradingController::class, 'indexFixingContracts']);
        Route::post('/fixing-contracts', [ScrapMetalTradingController::class, 'storeFixingContract']);

        Route::get('/purchase-receipts', [ScrapMetalTradingController::class, 'indexPurchaseReceipts']);
        Route::post('/purchase-receipts', [ScrapMetalTradingController::class, 'storePurchaseReceipt']);
        Route::post('/purchase-receipts/{id}/verify-id', [ScrapMetalTradingController::class, 'verifyPurchaseReceiptId']);
    });
