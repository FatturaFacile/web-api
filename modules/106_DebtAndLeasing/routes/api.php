<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController;
use Modules\DebtAndLeasing\Http\Controllers\GuaranteeController;
use Modules\DebtAndLeasing\Http\Controllers\LeasingController;
use Modules\DebtAndLeasing\Http\Controllers\LoanController;
use Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController;

/*
| Mod 147 (Issue #393): loans and mortgages (IT / CH), leasing (OIC 12 / IFRS 16 / FER 13), bank guarantees and the net financial position.
*/
Route::prefix('api/v1/debt-leasing')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:debt_and_leasing'])
    ->group(function (): void {
        Route::get('dictionary', [FinancialPositionController::class, 'dictionary'])->name('debt-leasing.dictionary');
        Route::get('pfn', [FinancialPositionController::class, 'pfn'])->name('debt-leasing.pfn');
        Route::get('nota-integrativa', [FinancialPositionController::class, 'notaIntegrativa'])->name('debt-leasing.nota-integrativa');
        Route::post('rol-deductibility', [FinancialPositionController::class, 'rolDeductibility'])->name('debt-leasing.rol');

        Route::get('reference-rates', [ReferenceRateController::class, 'index'])->name('debt-leasing.rates.index');
        Route::post('reference-rates', [ReferenceRateController::class, 'store'])->name('debt-leasing.rates.store');
        Route::delete('reference-rates/{id}', [ReferenceRateController::class, 'destroy'])->whereUuid('id')->name('debt-leasing.rates.destroy');

        Route::get('loans', [LoanController::class, 'index'])->name('debt-leasing.loans.index');
        Route::post('loans', [LoanController::class, 'store'])->name('debt-leasing.loans.store');
        Route::get('loans/{id}', [LoanController::class, 'show'])->whereUuid('id')->name('debt-leasing.loans.show');
        Route::put('loans/{id}', [LoanController::class, 'update'])->whereUuid('id')->name('debt-leasing.loans.update');
        Route::delete('loans/{id}', [LoanController::class, 'destroy'])->whereUuid('id')->name('debt-leasing.loans.destroy');
        Route::post('loans/{id}/activate', [LoanController::class, 'activate'])->whereUuid('id')->name('debt-leasing.loans.activate');
        Route::get('loans/{id}/schedule', [LoanController::class, 'schedule'])->whereUuid('id')->name('debt-leasing.loans.schedule');
        Route::post('loans/{id}/schedule/generate', [LoanController::class, 'generate'])->whereUuid('id')->name('debt-leasing.loans.generate');
        Route::post('loans/{id}/installments/post', [LoanController::class, 'post'])->whereUuid('id')->name('debt-leasing.loans.post');
        Route::post('loans/{id}/installments/{number}/pay', [LoanController::class, 'pay'])->whereUuid('id')->whereNumber('number')->name('debt-leasing.loans.pay');
        Route::post('loans/{id}/simulate', [LoanController::class, 'simulate'])->whereUuid('id')->name('debt-leasing.loans.simulate');
        Route::post('loans/{id}/early-settlement', [LoanController::class, 'settle'])->whereUuid('id')->name('debt-leasing.loans.settle');
        Route::post('loans/{id}/renegotiate', [LoanController::class, 'renegotiate'])->whereUuid('id')->name('debt-leasing.loans.renegotiate');
        Route::get('loans/{id}/compliance', [LoanController::class, 'compliance'])->whereUuid('id')->name('debt-leasing.loans.compliance');

        Route::get('leasing', [LeasingController::class, 'index'])->name('debt-leasing.leasing.index');
        Route::post('leasing', [LeasingController::class, 'store'])->name('debt-leasing.leasing.store');
        Route::get('leasing/{id}', [LeasingController::class, 'show'])->whereUuid('id')->name('debt-leasing.leasing.show');
        Route::put('leasing/{id}', [LeasingController::class, 'update'])->whereUuid('id')->name('debt-leasing.leasing.update');
        Route::delete('leasing/{id}', [LeasingController::class, 'destroy'])->whereUuid('id')->name('debt-leasing.leasing.destroy');
        Route::post('leasing/{id}/close', [LeasingController::class, 'close'])->whereUuid('id')->name('debt-leasing.leasing.close');
        Route::get('leasing/{id}/schedule', [LeasingController::class, 'schedule'])->whereUuid('id')->name('debt-leasing.leasing.schedule');
        Route::post('leasing/{id}/schedule/generate', [LeasingController::class, 'generate'])->whereUuid('id')->name('debt-leasing.leasing.generate');
        Route::post('leasing/{id}/installments/post', [LeasingController::class, 'post'])->whereUuid('id')->name('debt-leasing.leasing.post');
        Route::post('leasing/{id}/installments/{number}/pay', [LeasingController::class, 'pay'])->whereUuid('id')->whereNumber('number')->name('debt-leasing.leasing.pay');
        Route::get('leasing/{id}/maxicanone', [LeasingController::class, 'maxicanone'])->whereUuid('id')->name('debt-leasing.leasing.maxicanone');
        Route::get('leasing/{id}/nota-integrativa', [LeasingController::class, 'notaIntegrativa'])->whereUuid('id')->name('debt-leasing.leasing.nota-integrativa');

        Route::get('guarantee-facilities', [GuaranteeController::class, 'facilities'])->name('debt-leasing.facilities.index');
        Route::post('guarantee-facilities', [GuaranteeController::class, 'storeFacility'])->name('debt-leasing.facilities.store');
        Route::put('guarantee-facilities/{id}', [GuaranteeController::class, 'updateFacility'])->whereUuid('id')->name('debt-leasing.facilities.update');

        Route::get('guarantee-alerts', [GuaranteeController::class, 'alerts'])->name('debt-leasing.alerts.index');
        Route::post('guarantee-alerts/check', [GuaranteeController::class, 'check'])->name('debt-leasing.alerts.check');
        Route::post('guarantee-alerts/{id}/acknowledge', [GuaranteeController::class, 'acknowledge'])->whereUuid('id')->name('debt-leasing.alerts.acknowledge');

        Route::get('guarantee-commissions/forecast', [GuaranteeController::class, 'forecast'])->name('debt-leasing.commissions.forecast');
        Route::post('guarantee-commissions/{id}/post', [GuaranteeController::class, 'postCommission'])->whereUuid('id')->name('debt-leasing.commissions.post');

        Route::get('guarantees', [GuaranteeController::class, 'index'])->name('debt-leasing.guarantees.index');
        Route::post('guarantees', [GuaranteeController::class, 'store'])->name('debt-leasing.guarantees.store');
        Route::get('guarantees/{id}', [GuaranteeController::class, 'show'])->whereUuid('id')->name('debt-leasing.guarantees.show');
        Route::put('guarantees/{id}', [GuaranteeController::class, 'update'])->whereUuid('id')->name('debt-leasing.guarantees.update');
        Route::get('guarantees/{id}/commissions', [GuaranteeController::class, 'commissions'])->whereUuid('id')->name('debt-leasing.guarantees.commissions');
        Route::post('guarantees/{id}/release', [GuaranteeController::class, 'release'])->whereUuid('id')->name('debt-leasing.guarantees.release');
        Route::post('guarantees/{id}/call', [GuaranteeController::class, 'call'])->whereUuid('id')->name('debt-leasing.guarantees.call');
    });
