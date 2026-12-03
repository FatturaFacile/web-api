<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierPortal\Http\Controllers\ActivityLogController;
use Modules\SupplierPortal\Http\Controllers\AmendmentReviewController;
use Modules\SupplierPortal\Http\Controllers\AsnInboundController;
use Modules\SupplierPortal\Http\Controllers\BankChangeController;
use Modules\SupplierPortal\Http\Controllers\DocumentController;
use Modules\SupplierPortal\Http\Controllers\MagicLinkController;
use Modules\SupplierPortal\Http\Controllers\OnboardingController;
use Modules\SupplierPortal\Http\Controllers\PortalAsnController;
use Modules\SupplierPortal\Http\Controllers\PortalInvoiceController;
use Modules\SupplierPortal\Http\Controllers\PortalOrderController;
use Modules\SupplierPortal\Http\Controllers\PortalRfqController;
use Modules\SupplierPortal\Http\Controllers\PortalSessionController;
use Modules\SupplierPortal\Http\Controllers\ProfileChangeReviewController;
use Modules\SupplierPortal\Http\Controllers\QualificationController;
use Modules\SupplierPortal\Http\Controllers\RfqResponseController;
use Modules\SupplierPortal\Http\Controllers\RiskController;
use Modules\SupplierPortal\Http\Controllers\SummaryController;
use Modules\SupplierPortal\Http\Controllers\SupplierPortalController;
use Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Internal side: supplier lifecycle for the purchasing and finance staff. module.access:supplier_portal decides who
| reads (GET) and who writes; the policy reserves approving, rejecting and blocking a supplier and deciding bank detail
| changes.
*/
Route::prefix('api/v1/supplier-portal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:supplier_portal'])
    ->name('api.v1.supplier-portal.')
    ->where(['id' => $uuid, 'supplierId' => $uuid, 'rfqId' => $uuid])
    ->group(function (): void {
        Route::get('/summary', [SummaryController::class, 'show'])->name('summary');

        Route::get('/onboardings', [OnboardingController::class, 'index'])->name('onboardings.index');
        Route::post('/onboardings', [OnboardingController::class, 'store'])->name('onboardings.store');
        Route::get('/onboardings/{id}', [OnboardingController::class, 'show'])->name('onboardings.show');
        Route::post('/onboardings/{id}/portal-access', [OnboardingController::class, 'portalAccess'])->name('onboardings.portal-access');
        Route::post('/onboardings/{id}/request-documents', [OnboardingController::class, 'requestDocuments'])->name('onboardings.request-documents');
        Route::post('/onboardings/{id}/start-review', [OnboardingController::class, 'startReview'])->name('onboardings.start-review');
        Route::post('/onboardings/{id}/approve', [OnboardingController::class, 'approve'])->name('onboardings.approve');
        Route::post('/onboardings/{id}/reject', [OnboardingController::class, 'reject'])->name('onboardings.reject');
        Route::post('/onboardings/{id}/block', [OnboardingController::class, 'block'])->name('onboardings.block');

        Route::get('/document-requirements', [DocumentController::class, 'requirements'])->name('document-requirements.index');
        Route::post('/document-requirements', [DocumentController::class, 'storeRequirement'])->name('document-requirements.store');
        Route::post('/document-requirements/seed-defaults', [DocumentController::class, 'seedDefaults'])->name('document-requirements.seed-defaults');
        Route::put('/document-requirements/{id}', [DocumentController::class, 'updateRequirement'])->name('document-requirements.update');

        Route::get('/documents', [DocumentController::class, 'index'])->name('documents.index');
        Route::post('/documents', [DocumentController::class, 'store'])->name('documents.store');
        Route::post('/documents/{id}/accept', [DocumentController::class, 'accept'])->name('documents.accept');
        Route::post('/documents/{id}/reject', [DocumentController::class, 'reject'])->name('documents.reject');
        Route::get('/documents/{id}/download', [DocumentController::class, 'download'])->name('documents.download');

        Route::get('/qualification-criteria', [QualificationController::class, 'criteria'])->name('qualification-criteria.index');
        Route::post('/qualification-criteria', [QualificationController::class, 'storeCriterion'])->name('qualification-criteria.store');
        Route::put('/qualification-criteria/{id}', [QualificationController::class, 'updateCriterion'])->name('qualification-criteria.update');
        Route::get('/qualification-assessments', [QualificationController::class, 'assessments'])->name('qualification-assessments.index');
        Route::post('/qualification-assessments', [QualificationController::class, 'storeAssessment'])->name('qualification-assessments.store');
        Route::get('/qualification-assessments/{id}', [QualificationController::class, 'showAssessment'])->name('qualification-assessments.show');
        Route::put('/qualification-assessments/{id}/scores', [QualificationController::class, 'recordScores'])->name('qualification-assessments.scores');
        Route::post('/qualification-assessments/{id}/complete', [QualificationController::class, 'complete'])->name('qualification-assessments.complete');

        Route::get('/risk', [RiskController::class, 'index'])->name('risk.index');
        Route::post('/risk/recalculate', [RiskController::class, 'recalculate'])->name('risk.recalculate');
        Route::get('/suppliers/{supplierId}/risk', [RiskController::class, 'show'])->name('risk.show');
        Route::get('/checks', [RiskController::class, 'checks'])->name('checks.index');
        Route::post('/checks', [RiskController::class, 'storeCheck'])->name('checks.store');

        Route::get('/bank-changes', [BankChangeController::class, 'index'])->name('bank-changes.index');
        Route::post('/bank-changes', [BankChangeController::class, 'store'])->name('bank-changes.store');
        Route::get('/bank-changes/{id}', [BankChangeController::class, 'show'])->name('bank-changes.show');
        Route::post('/bank-changes/{id}/verify-callback', [BankChangeController::class, 'verifyCallback'])->name('bank-changes.verify-callback');
        Route::post('/bank-changes/{id}/approve', [BankChangeController::class, 'approve'])->name('bank-changes.approve');
        Route::post('/bank-changes/{id}/reject', [BankChangeController::class, 'reject'])->name('bank-changes.reject');
        Route::post('/bank-changes/{id}/cancel', [BankChangeController::class, 'cancel'])->name('bank-changes.cancel');

        Route::get('/rfq-responses', [RfqResponseController::class, 'index'])->name('rfq-responses.index');
        Route::get('/rfq-responses/{rfqId}/comparison', [RfqResponseController::class, 'comparison'])->name('rfq-responses.comparison');

        Route::get('/magic-links', [MagicLinkController::class, 'index'])->name('magic-links.index');
        Route::post('/magic-links', [MagicLinkController::class, 'store'])->name('magic-links.store');
        Route::post('/magic-links/{id}/revoke', [MagicLinkController::class, 'revoke'])->name('magic-links.revoke');

        Route::get('/po-amendments', [AmendmentReviewController::class, 'index'])->name('po-amendments.index');
        Route::get('/po-amendments/{id}', [AmendmentReviewController::class, 'show'])->name('po-amendments.show');
        Route::post('/po-amendments/{id}/approve', [AmendmentReviewController::class, 'approve'])->name('po-amendments.approve');
        Route::post('/po-amendments/{id}/reject', [AmendmentReviewController::class, 'reject'])->name('po-amendments.reject');

        Route::get('/asns', [AsnInboundController::class, 'index'])->name('asns.index');
        Route::get('/asns/{id}', [AsnInboundController::class, 'show'])->name('asns.show');
        Route::post('/asns/{id}/receive', [AsnInboundController::class, 'receive'])->name('asns.receive');

        Route::get('/profile-changes', [ProfileChangeReviewController::class, 'index'])->name('profile-changes.index');
        Route::post('/profile-changes/{id}/approve', [ProfileChangeReviewController::class, 'approve'])->name('profile-changes.approve');
        Route::post('/profile-changes/{id}/reject', [ProfileChangeReviewController::class, 'reject'])->name('profile-changes.reject');

        Route::get('/activity-logs', [ActivityLogController::class, 'index'])->name('activity-logs.index');
    });

/*
| Supplier side: the personal token of the invitation mail (X-Supplier-Token) selects the tenant and the supplier.
*/
Route::prefix('api/v1/supplier-self-service')
    ->middleware(['api', 'locale', 'throttle:60,1', AuthenticateSupplierPortal::class])
    ->name('api.v1.supplier-self-service.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/me', [SupplierPortalController::class, 'me'])->name('me');
        Route::post('/registration', [SupplierPortalController::class, 'register'])->name('registration');
        Route::post('/documents', [SupplierPortalController::class, 'uploadDocument'])->name('documents.store');
        Route::post('/submit-for-review', [SupplierPortalController::class, 'submitForReview'])->name('submit-for-review');
        Route::get('/purchase-orders', [SupplierPortalController::class, 'purchaseOrders'])->name('purchase-orders.index');
        Route::get('/purchase-orders/{id}', [SupplierPortalController::class, 'purchaseOrder'])->name('purchase-orders.show');
        Route::get('/rfqs', [SupplierPortalController::class, 'rfqs'])->name('rfqs.index');
        Route::get('/rfqs/{id}', [SupplierPortalController::class, 'rfq'])->name('rfqs.show');
        Route::post('/rfqs/{id}/quote', [SupplierPortalController::class, 'submitQuote'])->name('rfqs.quote');
        Route::post('/rfqs/{id}/decline', [SupplierPortalController::class, 'decline'])->name('rfqs.decline');
        Route::get('/invoices', [SupplierPortalController::class, 'invoices'])->name('invoices.index');
        Route::get('/bank-changes', [SupplierPortalController::class, 'bankChanges'])->name('bank-changes.index');
        Route::post('/bank-changes', [SupplierPortalController::class, 'requestBankChange'])->name('bank-changes.store');

        Route::get('/dashboard', [PortalSessionController::class, 'dashboard'])->name('dashboard');
        Route::get('/compliance', [PortalSessionController::class, 'compliance'])->name('compliance');
        Route::get('/profile', [PortalSessionController::class, 'profile'])->name('profile');
        Route::get('/profile-changes', [PortalSessionController::class, 'profileChanges'])->name('profile-changes.index');
        Route::post('/profile-changes', [PortalSessionController::class, 'requestProfileChange'])->name('profile-changes.store');
        Route::get('/activity', [PortalSessionController::class, 'activity'])->name('activity');
        Route::post('/logout', [PortalSessionController::class, 'logout'])->name('logout');

        Route::post('/purchase-orders/{id}/accept', [PortalOrderController::class, 'accept'])->name('purchase-orders.accept');
        Route::get('/purchase-orders/{id}/amendments', [PortalOrderController::class, 'amendments'])->name('purchase-orders.amendments.index');
        Route::post('/purchase-orders/{id}/amendments', [PortalOrderController::class, 'requestAmendment'])->name('purchase-orders.amendments.store');
        Route::post('/amendments/{id}/withdraw', [PortalOrderController::class, 'withdraw'])->name('amendments.withdraw');

        Route::get('/asns', [PortalAsnController::class, 'index'])->name('asns.index');
        Route::post('/asns', [PortalAsnController::class, 'store'])->name('asns.store');
        Route::get('/asns/{id}', [PortalAsnController::class, 'show'])->name('asns.show');
        Route::post('/asns/{id}/submit', [PortalAsnController::class, 'submit'])->name('asns.submit');
        Route::post('/asns/{id}/cancel', [PortalAsnController::class, 'cancel'])->name('asns.cancel');

        Route::post('/invoices', [PortalInvoiceController::class, 'store'])->name('invoices.store');
        Route::get('/invoices/{id}', [PortalInvoiceController::class, 'show'])->name('invoices.show');

        Route::get('/rfqs/{id}/attachments', [PortalRfqController::class, 'attachments'])->name('rfqs.attachments');
        Route::get('/rfqs/{id}/attachments/{attachmentId}/download', [PortalRfqController::class, 'download'])->whereUuid('attachmentId')->name('rfqs.attachments.download');
        Route::post('/rfqs/{id}/bid', [PortalRfqController::class, 'bid'])->name('rfqs.bid');
    });

/*
| Magic link exchange: the single-use link is the credential, so there is no token header; strictly throttled.
*/
Route::prefix('api/v1/supplier-self-service')
    ->middleware(['api', 'locale', 'throttle:10,1'])
    ->name('api.v1.supplier-self-service.')
    ->group(function (): void {
        Route::post('/auth/exchange', [PortalSessionController::class, 'exchange'])->name('auth.exchange');
    });
