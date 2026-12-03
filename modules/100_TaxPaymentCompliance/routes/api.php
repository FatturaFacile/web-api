<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\TaxPaymentCompliance\Http\Controllers\F24DelegationController;
use Modules\TaxPaymentCompliance\Http\Controllers\RavvedimentoController;
use Modules\TaxPaymentCompliance\Http\Controllers\ReferenceController;
use Modules\TaxPaymentCompliance\Http\Controllers\SwissTaxController;
use Modules\TaxPaymentCompliance\Http\Controllers\TaxCreditController;
use Modules\TaxPaymentCompliance\Http\Controllers\VerrechnungssteuerController;

/*
|--------------------------------------------------------------------------
| Tax payment compliance: F24, offsets, ravvedimento operoso, Swiss tax installments (Mod 165 / Issue #411)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/tax-payments')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:tax_payments'])
    ->group(function (): void {
        Route::get('tax-codes', [ReferenceController::class, 'taxCodes'])->name('tax-payments.tax-codes');
        Route::get('legal-interest-rates', [ReferenceController::class, 'legalRates'])->name('tax-payments.legal-rates');
        Route::get('profile', [ReferenceController::class, 'profile'])->name('tax-payments.profile.show');
        Route::put('profile', [ReferenceController::class, 'updateProfile'])->name('tax-payments.profile.update');

        Route::get('f24', [F24DelegationController::class, 'index'])->name('tax-payments.f24.index');
        Route::post('f24', [F24DelegationController::class, 'store'])->name('tax-payments.f24.store');
        Route::post('f24/compile', [F24DelegationController::class, 'compile'])->name('tax-payments.f24.compile');
        Route::get('f24/{id}', [F24DelegationController::class, 'show'])->whereUuid('id')->name('tax-payments.f24.show');
        Route::put('f24/{id}', [F24DelegationController::class, 'update'])->whereUuid('id')->name('tax-payments.f24.update');
        Route::delete('f24/{id}', [F24DelegationController::class, 'destroy'])->whereUuid('id')->name('tax-payments.f24.destroy');
        Route::post('f24/{id}/validate', [F24DelegationController::class, 'validateDelegation'])->whereUuid('id')->name('tax-payments.f24.validate');
        Route::post('f24/{id}/export', [F24DelegationController::class, 'export'])->whereUuid('id')->name('tax-payments.f24.export');
        Route::get('f24/{id}/download/{kind}', [F24DelegationController::class, 'download'])->whereUuid('id')->whereIn('kind', ['pdf', 'telematic', 'quietanza'])->name('tax-payments.f24.download');
        Route::post('f24/{id}/quietanza', [F24DelegationController::class, 'reconcile'])->whereUuid('id')->name('tax-payments.f24.quietanza');
        Route::post('f24/{id}/ravvedimento', [RavvedimentoController::class, 'apply'])->whereUuid('id')->name('tax-payments.f24.ravvedimento');

        Route::post('ravvedimento/simulate', [RavvedimentoController::class, 'simulate'])->name('tax-payments.ravvedimento.simulate');
        Route::post('ravvedimento', [RavvedimentoController::class, 'store'])->name('tax-payments.ravvedimento.store');

        Route::get('credits/drawer', [TaxCreditController::class, 'drawer'])->name('tax-payments.credits.drawer');
        Route::get('credits', [TaxCreditController::class, 'index'])->name('tax-payments.credits.index');
        Route::post('credits', [TaxCreditController::class, 'store'])->name('tax-payments.credits.store');
        Route::put('credits/{id}', [TaxCreditController::class, 'update'])->whereUuid('id')->name('tax-payments.credits.update');
        Route::delete('credits/{id}', [TaxCreditController::class, 'destroy'])->whereUuid('id')->name('tax-payments.credits.destroy');

        Route::get('swiss/schedules', [SwissTaxController::class, 'index'])->name('tax-payments.swiss.index');
        Route::post('swiss/schedules/sync', [SwissTaxController::class, 'sync'])->name('tax-payments.swiss.sync');
        Route::get('swiss/schedules/{id}', [SwissTaxController::class, 'show'])->whereUuid('id')->name('tax-payments.swiss.show');
        Route::post('swiss/schedules/{id}/payments', [SwissTaxController::class, 'pay'])->whereUuid('id')->name('tax-payments.swiss.payment');
        Route::post('swiss/schedules/{id}/installments/{installmentId}/qr-bill', [SwissTaxController::class, 'qrBill'])->whereUuid(['id', 'installmentId'])->name('tax-payments.swiss.qr-bill');
        Route::post('swiss/schedules/{id}/pain001', [SwissTaxController::class, 'pain001'])->whereUuid('id')->name('tax-payments.swiss.pain001');
        Route::get('swiss/pain001/{exportId}/download', [SwissTaxController::class, 'download'])->whereUuid('exportId')->name('tax-payments.swiss.pain001.download');
        Route::post('swiss/late-payment-cost', [SwissTaxController::class, 'lateCost'])->name('tax-payments.swiss.late-cost');

        // Verrechnungssteuer 35%: dividend declaration (forms 103 / 102), refund claim (form 25) and the deadline tracker.
        Route::post('swiss/verrechnungssteuer/preview', [VerrechnungssteuerController::class, 'preview'])->name('tax-payments.vst.preview');
        Route::get('swiss/verrechnungssteuer/deadlines', [VerrechnungssteuerController::class, 'deadlines'])->name('tax-payments.vst.deadlines');
        Route::get('swiss/verrechnungssteuer/declarations', [VerrechnungssteuerController::class, 'declarations'])->name('tax-payments.vst.declarations.index');
        Route::post('swiss/verrechnungssteuer/declarations', [VerrechnungssteuerController::class, 'storeDeclaration'])->name('tax-payments.vst.declarations.store');
        Route::get('swiss/verrechnungssteuer/declarations/{id}', [VerrechnungssteuerController::class, 'showDeclaration'])->whereUuid('id')->name('tax-payments.vst.declarations.show');
        Route::post('swiss/verrechnungssteuer/declarations/{id}/declare', [VerrechnungssteuerController::class, 'declare'])->whereUuid('id')->name('tax-payments.vst.declarations.declare');
        Route::post('swiss/verrechnungssteuer/declarations/{id}/payment', [VerrechnungssteuerController::class, 'pay'])->whereUuid('id')->name('tax-payments.vst.declarations.payment');
        Route::get('swiss/verrechnungssteuer/refund-claims', [VerrechnungssteuerController::class, 'claims'])->name('tax-payments.vst.claims.index');
        Route::post('swiss/verrechnungssteuer/refund-claims', [VerrechnungssteuerController::class, 'storeClaim'])->name('tax-payments.vst.claims.store');
        Route::get('swiss/verrechnungssteuer/refund-claims/{id}', [VerrechnungssteuerController::class, 'showClaim'])->whereUuid('id')->name('tax-payments.vst.claims.show');
        Route::post('swiss/verrechnungssteuer/refund-claims/{id}/file', [VerrechnungssteuerController::class, 'fileClaim'])->whereUuid('id')->name('tax-payments.vst.claims.file');
        Route::post('swiss/verrechnungssteuer/refund-claims/{id}/refund', [VerrechnungssteuerController::class, 'refund'])->whereUuid('id')->name('tax-payments.vst.claims.refund');
    });
