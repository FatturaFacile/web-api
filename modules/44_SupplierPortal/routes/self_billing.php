<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal;
use Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingAgreementController;
use Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingPortalController;
use Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingRunController;
use Modules\SupplierPortal\SelfBilling\Http\Controllers\SelfBillingSourceController;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Internal side: self-billing agreements and runs for the purchasing and finance staff. module.access:supplier_portal
| decides who reads (GET) and who writes; the policy reserves the approval of an agreement (maker-checker), its
| suspension and termination, and the issue and cancellation of a run.
*/
Route::prefix('api/v1/supplier-portal/self-billing')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:supplier_portal'])
    ->name('api.v1.supplier-portal.self-billing.')
    ->where(['id' => $uuid, 'format' => 'xml|pdf|json'])
    ->group(function (): void {
        Route::get('/agreements', [SelfBillingAgreementController::class, 'index'])->name('agreements.index');
        Route::post('/agreements', [SelfBillingAgreementController::class, 'store'])->name('agreements.store');
        Route::get('/agreements/{id}', [SelfBillingAgreementController::class, 'show'])->name('agreements.show');
        Route::put('/agreements/{id}', [SelfBillingAgreementController::class, 'update'])->name('agreements.update');
        Route::delete('/agreements/{id}', [SelfBillingAgreementController::class, 'destroy'])->name('agreements.destroy');
        Route::post('/agreements/{id}/submit', [SelfBillingAgreementController::class, 'submit'])->name('agreements.submit');
        Route::post('/agreements/{id}/approve', [SelfBillingAgreementController::class, 'approve'])->name('agreements.approve');
        Route::post('/agreements/{id}/reject', [SelfBillingAgreementController::class, 'reject'])->name('agreements.reject');
        Route::post('/agreements/{id}/suspend', [SelfBillingAgreementController::class, 'suspend'])->name('agreements.suspend');
        Route::post('/agreements/{id}/resume', [SelfBillingAgreementController::class, 'resume'])->name('agreements.resume');
        Route::post('/agreements/{id}/terminate', [SelfBillingAgreementController::class, 'terminate'])->name('agreements.terminate');
        Route::post('/agreements/{id}/acceptance', [SelfBillingAgreementController::class, 'acceptance'])->name('agreements.acceptance');
        Route::get('/agreements/{id}/acceptance-document', [SelfBillingAgreementController::class, 'acceptanceDocument'])->name('agreements.acceptance-document');
        Route::get('/agreements/{id}/history', [SelfBillingAgreementController::class, 'history'])->name('agreements.history');

        Route::get('/sources', [SelfBillingSourceController::class, 'index'])->name('sources.index');

        Route::get('/runs', [SelfBillingRunController::class, 'index'])->name('runs.index');
        Route::post('/runs/preview', [SelfBillingRunController::class, 'preview'])->name('runs.preview');
        Route::post('/runs', [SelfBillingRunController::class, 'store'])->name('runs.store');
        Route::get('/runs/{id}', [SelfBillingRunController::class, 'show'])->name('runs.show');
        Route::post('/runs/{id}/generate', [SelfBillingRunController::class, 'generate'])->name('runs.generate');
        Route::post('/runs/{id}/regenerate', [SelfBillingRunController::class, 'regenerate'])->name('runs.regenerate');
        Route::post('/runs/{id}/issue', [SelfBillingRunController::class, 'issue'])->name('runs.issue');
        Route::post('/runs/{id}/cancel', [SelfBillingRunController::class, 'cancel'])->name('runs.cancel');
        Route::post('/runs/{id}/sdi-outcome', [SelfBillingRunController::class, 'sdiOutcome'])->name('runs.sdi-outcome');
        Route::get('/runs/{id}/history', [SelfBillingRunController::class, 'history'])->name('runs.history');
        Route::get('/runs/{id}/download/{format}', [SelfBillingRunController::class, 'download'])->name('runs.download');
    });

/*
| Supplier side: the personal token (X-Supplier-Token) selects the tenant and the supplier. The supplier reads its own
| agreements, accepts them electronically and downloads the documents issued on its behalf.
*/
Route::prefix('api/v1/supplier-self-service/self-billing')
    ->middleware(['api', 'locale', 'throttle:60,1', AuthenticateSupplierPortal::class])
    ->name('api.v1.supplier-self-service.self-billing.')
    ->where(['id' => $uuid, 'format' => 'xml|pdf'])
    ->group(function (): void {
        Route::get('/agreements', [SelfBillingPortalController::class, 'agreements'])->name('agreements.index');
        Route::get('/agreements/{id}', [SelfBillingPortalController::class, 'agreement'])->name('agreements.show');
        Route::post('/agreements/{id}/accept', [SelfBillingPortalController::class, 'accept'])->name('agreements.accept');
        Route::get('/documents', [SelfBillingPortalController::class, 'documents'])->name('documents.index');
        Route::get('/documents/{id}', [SelfBillingPortalController::class, 'document'])->name('documents.show');
        Route::get('/documents/{id}/download/{format}', [SelfBillingPortalController::class, 'download'])->name('documents.download');
    });
