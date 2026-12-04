<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\OpenApiInvoice\Http\Controllers\ConfigurationController;
use Modules\OpenApiInvoice\Http\Controllers\InvoiceController;
use Modules\OpenApiInvoice\Http\Controllers\LogController;
use Modules\OpenApiInvoice\Http\Controllers\ReceiptController;
use Modules\OpenApiInvoice\Http\Controllers\ReportingController;
use Modules\OpenApiInvoice\Http\Controllers\SettingsController;
use Modules\OpenApiInvoice\Http\Controllers\StoreController;
use Modules\OpenApiInvoice\Http\Controllers\WebhookController;

/*
|--------------------------------------------------------------------------
| OpenAPI.com Invoice integration (invoice.openapi.com): SDI and EU invoicing, receipts and e-receipts, stores and cashiers, callbacks
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/openapi-invoice')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:openapi_invoice'])
    ->group(function (): void {
        Route::get('meta', [SettingsController::class, 'meta'])->name('openapi-invoice.meta');
        Route::get('dashboard', [SettingsController::class, 'dashboard'])->name('openapi-invoice.dashboard');
        Route::get('settings', [SettingsController::class, 'show'])->name('openapi-invoice.settings.show');
        Route::put('settings', [SettingsController::class, 'update'])->name('openapi-invoice.settings.update');
        Route::post('settings/test-connection', [SettingsController::class, 'testConnection'])->name('openapi-invoice.settings.test-connection');
        Route::post('settings/rotate-webhook-secret', [SettingsController::class, 'rotateWebhookSecret'])->name('openapi-invoice.settings.rotate-webhook-secret');

        // Company configurations (IT, FR, DE, BE), Italian stores / cash registers, French Annuaire.
        Route::get('configurations', [ConfigurationController::class, 'index'])->name('openapi-invoice.configurations.index');
        Route::post('configurations/sync', [ConfigurationController::class, 'sync'])->name('openapi-invoice.configurations.sync');
        Route::post('configurations', [ConfigurationController::class, 'store'])->name('openapi-invoice.configurations.store');
        Route::get('configurations/{id}', [ConfigurationController::class, 'show'])->whereUuid('id')->name('openapi-invoice.configurations.show');
        Route::post('configurations/{id}/refresh', [ConfigurationController::class, 'refresh'])->whereUuid('id')->name('openapi-invoice.configurations.refresh');
        Route::patch('configurations/{id}', [ConfigurationController::class, 'update'])->whereUuid('id')->name('openapi-invoice.configurations.update');
        Route::delete('configurations/{id}', [ConfigurationController::class, 'destroy'])->whereUuid('id')->name('openapi-invoice.configurations.destroy');
        Route::post('configurations/{id}/callbacks', [ConfigurationController::class, 'registerCallbacks'])->whereUuid('id')->name('openapi-invoice.configurations.callbacks');
        Route::patch('configurations/{id}/stores/{storeId}', [ConfigurationController::class, 'updateStore'])->whereUuid('id')->name('openapi-invoice.configurations.stores.update');
        Route::patch('configurations/{id}/stores/{storeId}/cash-registers/{cashRegisterId}', [ConfigurationController::class, 'updateCashRegister'])->whereUuid('id')->name('openapi-invoice.configurations.cash-registers.update');
        Route::get('configurations/{id}/annuaire', [ConfigurationController::class, 'annuaire'])->whereUuid('id')->name('openapi-invoice.configurations.annuaire.show');
        Route::patch('configurations/{id}/annuaire', [ConfigurationController::class, 'updateAnnuaire'])->whereUuid('id')->name('openapi-invoice.configurations.annuaire.update');
        Route::delete('configurations/{id}/annuaire', [ConfigurationController::class, 'destroyAnnuaire'])->whereUuid('id')->name('openapi-invoice.configurations.annuaire.destroy');

        // Invoices.
        Route::get('invoices', [InvoiceController::class, 'index'])->name('openapi-invoice.invoices.index');
        Route::post('invoices/validate', [InvoiceController::class, 'validateXml'])->name('openapi-invoice.invoices.validate');
        Route::post('invoices/italian', [InvoiceController::class, 'sendItalian'])->name('openapi-invoice.invoices.italian');
        Route::post('invoices/import', [InvoiceController::class, 'import'])->name('openapi-invoice.invoices.import');
        Route::post('invoices/simulate-supplier', [InvoiceController::class, 'simulateSupplier'])->name('openapi-invoice.invoices.simulate-supplier');
        Route::post('invoices/sync', [InvoiceController::class, 'sync'])->name('openapi-invoice.invoices.sync');
        Route::post('invoices/{country}/send', [InvoiceController::class, 'sendForeign'])->where('country', 'FR|DE|BE|WW')->name('openapi-invoice.invoices.send');
        Route::get('invoices/{id}', [InvoiceController::class, 'show'])->whereUuid('id')->name('openapi-invoice.invoices.show');
        Route::get('invoices/{id}/timeline', [InvoiceController::class, 'timeline'])->whereUuid('id')->name('openapi-invoice.invoices.timeline');
        Route::post('invoices/{id}/refresh', [InvoiceController::class, 'refresh'])->whereUuid('id')->name('openapi-invoice.invoices.refresh');
        Route::post('invoices/{id}/retry', [InvoiceController::class, 'retry'])->whereUuid('id')->name('openapi-invoice.invoices.retry');
        Route::post('invoices/{id}/response', [InvoiceController::class, 'respond'])->whereUuid('id')->name('openapi-invoice.invoices.response');
        Route::get('invoices/{id}/download/{format}', [InvoiceController::class, 'download'])->whereUuid('id')->where('format', 'xml|pdf')->name('openapi-invoice.invoices.download');
        Route::get('invoices/{id}/attachments/{index}', [InvoiceController::class, 'attachment'])->whereUuid('id')->whereNumber('index')->name('openapi-invoice.invoices.attachments');

        // FR e-reporting and payment notifications.
        Route::get('ereports', [ReportingController::class, 'index'])->name('openapi-invoice.ereports.index');
        Route::post('ereports', [ReportingController::class, 'store'])->name('openapi-invoice.ereports.store');
        Route::post('ereports/sync', [ReportingController::class, 'sync'])->name('openapi-invoice.ereports.sync');
        Route::get('ereports/{id}', [ReportingController::class, 'show'])->whereUuid('id')->name('openapi-invoice.ereports.show');
        Route::post('ereports/{id}/refresh', [ReportingController::class, 'refresh'])->whereUuid('id')->name('openapi-invoice.ereports.refresh');
        Route::post('payment-notifications', [ReportingController::class, 'notifyPayment'])->name('openapi-invoice.payment-notifications.store');

        // Receipts (kind = receipt | e-receipt).
        Route::get('receipts/{kind}', [ReceiptController::class, 'index'])->whereIn('kind', ['receipt', 'e-receipt'])->name('openapi-invoice.receipts.index');
        Route::post('receipts/{kind}', [ReceiptController::class, 'store'])->whereIn('kind', ['receipt', 'e-receipt'])->name('openapi-invoice.receipts.store');
        Route::post('receipts/{kind}/sync', [ReceiptController::class, 'sync'])->whereIn('kind', ['receipt', 'e-receipt'])->name('openapi-invoice.receipts.sync');
        Route::get('receipts/{kind}/{id}', [ReceiptController::class, 'show'])->whereIn('kind', ['receipt', 'e-receipt'])->whereUuid('id')->name('openapi-invoice.receipts.show');
        Route::post('receipts/{kind}/{id}/refresh', [ReceiptController::class, 'refresh'])->whereIn('kind', ['receipt', 'e-receipt'])->whereUuid('id')->name('openapi-invoice.receipts.refresh');
        Route::patch('receipts/{kind}/{id}/return', [ReceiptController::class, 'returnItems'])->whereIn('kind', ['receipt', 'e-receipt'])->whereUuid('id')->name('openapi-invoice.receipts.return');
        Route::delete('receipts/{kind}/{id}', [ReceiptController::class, 'void'])->whereIn('kind', ['receipt', 'e-receipt'])->whereUuid('id')->name('openapi-invoice.receipts.void');
        Route::get('receipts/{kind}/{id}/returnable-items', [ReceiptController::class, 'returnableItems'])->whereIn('kind', ['receipt', 'e-receipt'])->whereUuid('id')->name('openapi-invoice.receipts.returnable-items');

        // Cashiers, stores and the journal of store actions.
        Route::get('cashiers', [StoreController::class, 'cashiers'])->name('openapi-invoice.cashiers.index');
        Route::post('cashiers/sync', [StoreController::class, 'syncCashiers'])->name('openapi-invoice.cashiers.sync');
        Route::post('cashiers', [StoreController::class, 'storeCashier'])->name('openapi-invoice.cashiers.store');
        Route::get('cashiers/{id}', [StoreController::class, 'showCashier'])->whereUuid('id')->name('openapi-invoice.cashiers.show');
        Route::post('cashiers/{id}/refresh', [StoreController::class, 'refreshCashier'])->whereUuid('id')->name('openapi-invoice.cashiers.refresh');
        Route::delete('cashiers/{id}', [StoreController::class, 'destroyCashier'])->whereUuid('id')->name('openapi-invoice.cashiers.destroy');
        Route::delete('stores/{storeId}', [StoreController::class, 'discard'])->name('openapi-invoice.stores.discard');
        Route::patch('stores/{storeId}/activate', [StoreController::class, 'activate'])->name('openapi-invoice.stores.activate');
        Route::post('stores/{storeId}/actions/{action}', [StoreController::class, 'action'])->whereIn('action', ['close', 'emergency-report', 'offline-communication', 'inactivity-communication'])->name('openapi-invoice.stores.action');
        Route::get('store-events', [StoreController::class, 'events'])->name('openapi-invoice.store-events.index');
        Route::post('store-events/sync', [StoreController::class, 'syncEvents'])->name('openapi-invoice.store-events.sync');
        Route::get('store-events/{id}', [StoreController::class, 'showEvent'])->whereUuid('id')->name('openapi-invoice.store-events.show');

        // Audit logs.
        Route::get('api-logs', [LogController::class, 'apiLogs'])->name('openapi-invoice.api-logs.index');
        Route::get('api-logs/{id}', [LogController::class, 'showApiLog'])->whereUuid('id')->name('openapi-invoice.api-logs.show');
        Route::get('webhook-events', [LogController::class, 'webhookEvents'])->name('openapi-invoice.webhook-events.index');
        Route::get('webhook-events/{id}', [LogController::class, 'showWebhookEvent'])->whereUuid('id')->name('openapi-invoice.webhook-events.show');
        Route::post('webhook-events/{id}/reprocess', [LogController::class, 'reprocess'])->whereUuid('id')->name('openapi-invoice.webhook-events.reprocess');
    });

// Public: the secret header bound in the callbacks authenticates the call, the unguessable slug selects the company.
Route::post('api/v1/webhooks/openapi-invoice/{slug}', WebhookController::class)
    ->middleware(['api', 'throttle:300,1'])
    ->where('slug', '[A-Za-z0-9_-]{16,80}')
    ->name('webhooks.openapi-invoice');
