<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController;
use Modules\ArubaEInvoicing\Http\Controllers\ArubaWebhookController;

// Settings and administration of the Aruba account (environment, credentials, tier, linked companies).
Route::prefix('api/v1/settings/aruba')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:system'])
    ->group(function (): void {
        Route::get('/', [ArubaConfigurationController::class, 'show'])->name('aruba.configuration.show');
        Route::put('/', [ArubaConfigurationController::class, 'update'])->name('aruba.configuration.update');
        Route::post('/test-connection', [ArubaConfigurationController::class, 'testConnection'])->name('aruba.configuration.test');
        Route::post('/webhook-secret/rotate', [ArubaConfigurationController::class, 'rotateWebhookSecret'])->name('aruba.configuration.rotate-secret');

        Route::get('/multicedenti', [ArubaMulticedentiController::class, 'index'])->name('aruba.multicedenti.index');
        Route::post('/multicedenti/sync', [ArubaMulticedentiController::class, 'sync'])->name('aruba.multicedenti.sync');
        Route::post('/multicedenti/report', [ArubaMulticedentiController::class, 'report'])->name('aruba.multicedenti.report');
        Route::get('/multicedenti/{id}', [ArubaMulticedentiController::class, 'show'])->whereUuid('id')->name('aruba.multicedenti.show');
    });

// Operations of the invoicing users: invoices, notifications, downloads, buyer outcome, financial communications, demo simulator.
Route::prefix('api/v1/aruba')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:invoicing'])
    ->group(function (): void {
        Route::get('summary', [ArubaTransmissionController::class, 'summary'])->name('aruba.summary');
        Route::post('sync', [ArubaTransmissionController::class, 'sync'])->name('aruba.sync');

        // Sent (out) and received (in) invoices.
        Route::get('invoices-{direction}', [ArubaTransmissionController::class, 'index'])->whereIn('direction', ['out', 'in'])->name('aruba.invoices.index');
        Route::get('invoices-{direction}/remote', [ArubaTransmissionController::class, 'remote'])->whereIn('direction', ['out', 'in'])->name('aruba.invoices.remote');
        Route::get('invoices-{direction}/{id}', [ArubaTransmissionController::class, 'show'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.show');
        Route::post('invoices-{direction}/{id}/refresh', [ArubaTransmissionController::class, 'refresh'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.refresh');
        Route::get('invoices-{direction}/{id}/notifications', [ArubaTransmissionController::class, 'notifications'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.notifications');
        Route::post('invoices-{direction}/{id}/notifications/sync', [ArubaTransmissionController::class, 'syncNotifications'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.notifications.sync');
        Route::get('invoices-{direction}/{id}/xml', [ArubaDocumentController::class, 'xml'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.xml');
        Route::get('invoices-{direction}/{id}/preview', [ArubaDocumentController::class, 'preview'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.preview');
        Route::get('invoices-{direction}/{id}/zip', [ArubaDocumentController::class, 'zip'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.zip');
        Route::get('invoices-{direction}/{id}/pdd', [ArubaDocumentController::class, 'pdd'])->whereIn('direction', ['out', 'in'])->whereUuid('id')->name('aruba.invoices.pdd');

        // Active cycle: send an invoice of the application, check or upload a FatturaPA file (kind: unsigned or signed).
        Route::post('invoices/{invoice}/send', [ArubaUploadController::class, 'sendInvoice'])->whereUuid('invoice')->name('aruba.invoices.send');
        Route::post('uploads/{kind}/preflight', [ArubaUploadController::class, 'preflight'])->whereIn('kind', ['unsigned', 'signed'])->name('aruba.uploads.preflight');
        Route::post('uploads/{kind}', [ArubaUploadController::class, 'upload'])->whereIn('kind', ['unsigned', 'signed'])->name('aruba.uploads.store');

        // Passive cycle: import a received invoice into the supplier invoices and answer as the buyer.
        Route::post('invoices-in/{id}/import', [ArubaTransmissionController::class, 'import'])->whereUuid('id')->name('aruba.invoices-in.import');
        Route::post('invoices-in/{id}/esito', [ArubaEsitoCommittenteController::class, 'store'])->whereUuid('id')->name('aruba.invoices-in.esito');
        Route::get('esiti', [ArubaEsitoCommittenteController::class, 'index'])->name('aruba.esiti.index');
        Route::get('esiti/{id}', [ArubaEsitoCommittenteController::class, 'show'])->whereUuid('id')->name('aruba.esiti.show');
        Route::post('esiti/{id}/refresh', [ArubaEsitoCommittenteController::class, 'refresh'])->whereUuid('id')->name('aruba.esiti.refresh');

        // Asynchronous bulk downloads.
        Route::get('downloads', [ArubaDocumentController::class, 'downloads'])->name('aruba.downloads.index');
        Route::post('downloads', [ArubaDocumentController::class, 'requestDownload'])->name('aruba.downloads.store');
        Route::get('downloads/{id}', [ArubaDocumentController::class, 'showDownload'])->whereUuid('id')->name('aruba.downloads.show');
        Route::get('downloads/{id}/file', [ArubaDocumentController::class, 'downloadFile'])->whereUuid('id')->name('aruba.downloads.file');

        // Notifications of the SDI.
        Route::get('notifications', [ArubaNotificationController::class, 'index'])->name('aruba.notifications.index');
        Route::get('notifications/{id}', [ArubaNotificationController::class, 'show'])->whereUuid('id')->name('aruba.notifications.show');
        Route::get('notifications/{id}/remote', [ArubaNotificationController::class, 'remote'])->whereUuid('id')->name('aruba.notifications.remote');

        // Financial communications (LIPE / dati fatture).
        Route::get('financial-communications', [ArubaFinancialCommunicationController::class, 'index'])->name('aruba.financial-communications.index');
        Route::post('financial-communications', [ArubaFinancialCommunicationController::class, 'store'])->name('aruba.financial-communications.store');
        Route::get('financial-communications/{id}', [ArubaFinancialCommunicationController::class, 'show'])->whereUuid('id')->name('aruba.financial-communications.show');
        Route::post('financial-communications/{id}/refresh', [ArubaFinancialCommunicationController::class, 'refresh'])->whereUuid('id')->name('aruba.financial-communications.refresh');
        Route::get('financial-communications/{id}/pdd', [ArubaFinancialCommunicationController::class, 'pdd'])->whereUuid('id')->name('aruba.financial-communications.pdd');

        // SDI simulator (demo environment only: the service refuses the production one).
        Route::get('simulator/types', [ArubaSimulatorController::class, 'types'])->name('aruba.simulator.types');
        Route::post('simulator/received-invoice', [ArubaSimulatorController::class, 'receivedInvoice'])->name('aruba.simulator.received-invoice');
        Route::post('simulator/notification', [ArubaSimulatorController::class, 'notification'])->name('aruba.simulator.notification');
    });

// Callbacks of Aruba, authenticated by the API key of the tenant (see ArubaWebhookRequest).
Route::post('api/webhooks/aruba/{endpoint}', ArubaWebhookController::class)
    ->middleware(['api', 'throttle:240,1'])
    ->whereIn('endpoint', ['createInvoice', 'createNotification', 'updateInvoiceStatus', 'updateUsage'])
    ->name('aruba.webhook');
