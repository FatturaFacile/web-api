<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController;
use Modules\PagoPaEbillHub\Http\Controllers\DictionaryController;
use Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController;
use Modules\PagoPaEbillHub\Http\Controllers\EbillHubWebhookController;
use Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController;
use Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController;
use Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController;
use Modules\PagoPaEbillHub\Http\Controllers\PagoPaWebhookController;
use Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController;
use Modules\PagoPaEbillHub\Http\Controllers\ReconciliationBoardController;

/*
|--------------------------------------------------------------------------
| PagoPA national node & Swiss multi-biller eBill hub (Mod 351 / Issue #597)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/fiscal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:pagopa_ebill'])
    ->group(function (): void {
        Route::prefix('pagopa')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'pagopa'])->name('pagopa.dictionary');

            Route::get('configs', [PagoPaConfigController::class, 'index'])->name('pagopa.configs.index');
            Route::post('configs', [PagoPaConfigController::class, 'store'])->name('pagopa.configs.store');
            Route::get('configs/{id}', [PagoPaConfigController::class, 'show'])->whereUuid('id')->name('pagopa.configs.show');
            Route::put('configs/{id}', [PagoPaConfigController::class, 'update'])->whereUuid('id')->name('pagopa.configs.update');
            Route::delete('configs/{id}', [PagoPaConfigController::class, 'destroy'])->whereUuid('id')->name('pagopa.configs.destroy');
            Route::post('configs/{id}/test-connection', [PagoPaConfigController::class, 'testConnection'])->whereUuid('id')->name('pagopa.configs.test-connection');

            Route::get('debt-positions', [DebtPositionController::class, 'index'])->name('pagopa.debt-positions.index');
            Route::post('debt-positions', [DebtPositionController::class, 'store'])->name('pagopa.debt-positions.store');
            Route::post('debt-positions/publish-batch', [DebtPositionController::class, 'publishBatch'])->name('pagopa.debt-positions.publish-batch');
            Route::get('debt-positions/export', [DebtPositionController::class, 'export'])->name('pagopa.debt-positions.export');
            Route::get('debt-positions/by-invoice/{invoiceId}', [DebtPositionController::class, 'byInvoice'])->whereUuid('invoiceId')->name('pagopa.debt-positions.by-invoice');
            Route::get('debt-positions/{id}', [DebtPositionController::class, 'show'])->whereUuid('id')->name('pagopa.debt-positions.show');
            Route::post('debt-positions/{id}/cancel', [DebtPositionController::class, 'cancel'])->whereUuid('id')->name('pagopa.debt-positions.cancel');
            Route::post('debt-positions/{id}/notify-app-io', [DebtPositionController::class, 'notifyAppIo'])->whereUuid('id')->name('pagopa.debt-positions.notify-app-io');
            Route::get('debt-positions/{id}/notice', [DebtPositionController::class, 'notice'])->whereUuid('id')->name('pagopa.debt-positions.notice');

            Route::get('rt-receipts', [ReceiptAndFlowController::class, 'receipts'])->name('pagopa.rt-receipts.index');
            Route::post('rt-receipts', [ReceiptAndFlowController::class, 'ingestReceipt'])->name('pagopa.rt-receipts.ingest');

            Route::get('fdr-flows', [ReceiptAndFlowController::class, 'flows'])->name('pagopa.fdr-flows.index');
            Route::post('fdr-flows/import', [ReceiptAndFlowController::class, 'importFlow'])->name('pagopa.fdr-flows.import');
            Route::get('fdr-flows/{id}', [ReceiptAndFlowController::class, 'showFlow'])->whereUuid('id')->name('pagopa.fdr-flows.show');
            Route::post('fdr-flows/{id}/reconcile', [ReceiptAndFlowController::class, 'reconcileFlow'])->whereUuid('id')->name('pagopa.fdr-flows.reconcile');

            Route::get('reconciliation/board', ReconciliationBoardController::class)->name('pagopa.reconciliation.board');
            Route::post('reconciliation/manual', [ReceiptAndFlowController::class, 'manual'])->name('pagopa.reconciliation.manual');
        });

        Route::prefix('ebill')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'ebill'])->name('ebill-hub.dictionary');

            Route::get('billers', [EbillBillerController::class, 'index'])->name('ebill-hub.billers.index');
            Route::post('billers', [EbillBillerController::class, 'store'])->name('ebill-hub.billers.store');
            Route::get('billers/{id}', [EbillBillerController::class, 'show'])->whereUuid('id')->name('ebill-hub.billers.show');
            Route::put('billers/{id}', [EbillBillerController::class, 'update'])->whereUuid('id')->name('ebill-hub.billers.update');
            Route::delete('billers/{id}', [EbillBillerController::class, 'destroy'])->whereUuid('id')->name('ebill-hub.billers.destroy');
            Route::post('billers/{id}/test-connection', [EbillBillerController::class, 'testConnection'])->whereUuid('id')->name('ebill-hub.billers.test-connection');

            Route::get('recipients', [EbillRecipientController::class, 'index'])->name('ebill-hub.recipients.index');
            Route::post('recipients/lookup', [EbillRecipientController::class, 'lookup'])->name('ebill-hub.recipients.lookup');
            Route::get('recipients/by-customer/{customerId}', [EbillRecipientController::class, 'byCustomer'])->whereUuid('customerId')->name('ebill-hub.recipients.by-customer');

            Route::get('transmissions', [EbillTransmissionController::class, 'index'])->name('ebill-hub.transmissions.index');
            Route::post('transmissions/dispatch', [EbillTransmissionController::class, 'dispatch'])->name('ebill-hub.transmissions.dispatch');
            Route::post('transmissions/sync', [EbillTransmissionController::class, 'sync'])->name('ebill-hub.transmissions.sync');
            Route::get('transmissions/by-invoice/{invoiceId}', [EbillTransmissionController::class, 'byInvoice'])->whereUuid('invoiceId')->name('ebill-hub.transmissions.by-invoice');
            Route::get('transmissions/{id}', [EbillTransmissionController::class, 'show'])->whereUuid('id')->name('ebill-hub.transmissions.show');
            Route::post('transmissions/{id}/fallback', [EbillTransmissionController::class, 'fallback'])->whereUuid('id')->name('ebill-hub.transmissions.fallback');
            Route::post('transmissions/{id}/redispatch', [EbillTransmissionController::class, 'redispatch'])->whereUuid('id')->name('ebill-hub.transmissions.redispatch');
        });
    });

// Public: the signature of the call (HMAC-SHA256) is the credential, the unguessable slug selects the creditor institution / the biller profile.
Route::post('api/v1/webhooks/pagopa/{slug}', PagoPaWebhookController::class)
    ->middleware(['api', 'throttle:300,1'])
    ->where('slug', '[A-Za-z0-9_-]{16,80}')
    ->name('webhooks.pagopa');

Route::post('api/v1/webhooks/ebill-hub/{slug}', EbillHubWebhookController::class)
    ->middleware(['api', 'throttle:300,1'])
    ->where('slug', '[A-Za-z0-9_-]{16,80}')
    ->name('webhooks.ebill-hub');
