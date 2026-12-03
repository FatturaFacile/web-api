<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\OutpatientSurgeryClinic\Http\Controllers\BillingController;
use Modules\OutpatientSurgeryClinic\Http\Controllers\DictionaryController;
use Modules\OutpatientSurgeryClinic\Http\Controllers\FeeController;
use Modules\OutpatientSurgeryClinic\Http\Controllers\MasterDataController;
use Modules\OutpatientSurgeryClinic\Http\Controllers\ProcedureController;
use Modules\OutpatientSurgeryClinic\Http\Controllers\SafetyController;

/*
|--------------------------------------------------------------------------
| Outpatient surgery clinic vertical (Mod 309 / Issue #555)
|--------------------------------------------------------------------------
*/

// Clinic management: finance and operations roles (module "surgery_clinic").
Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:surgery_clinic'])
    ->group(function (): void {
        Route::get('verticals/surgery-clinic/dictionary', [DictionaryController::class, 'dictionary'])->name('surgery-clinic.dictionary');

        Route::prefix('surgery-clinic')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('surgery-clinic.dictionary.alias');
            Route::get('dashboard', [DictionaryController::class, 'dashboard'])->name('surgery-clinic.dashboard');
            Route::get('board', [DictionaryController::class, 'board'])->name('surgery-clinic.board');

            Route::get('master/{entity}', [MasterDataController::class, 'index'])->where('entity', 'rooms|staff|kits|fee-rules|payer-conventions|stock-lots')->name('surgery-clinic.master.index');
            Route::post('master/{entity}', [MasterDataController::class, 'store'])->where('entity', 'rooms|staff|kits|fee-rules|payer-conventions|stock-lots')->name('surgery-clinic.master.store');
            Route::put('master/{entity}/{id}', [MasterDataController::class, 'update'])->where('entity', 'rooms|staff|kits|fee-rules|payer-conventions|stock-lots')->whereUuid('id')->name('surgery-clinic.master.update');
            Route::delete('master/{entity}/{id}', [MasterDataController::class, 'destroy'])->where('entity', 'rooms|staff|kits|fee-rules|payer-conventions|stock-lots')->whereUuid('id')->name('surgery-clinic.master.destroy');
            Route::post('kits/{id}/sterilize', [MasterDataController::class, 'sterilize'])->whereUuid('id')->name('surgery-clinic.kits.sterilize');
            Route::get('kits/{id}/cycles', [MasterDataController::class, 'cycles'])->whereUuid('id')->name('surgery-clinic.kits.cycles');

            Route::get('procedures', [ProcedureController::class, 'index'])->name('surgery-clinic.procedures.index');
            Route::post('procedures', [ProcedureController::class, 'store'])->name('surgery-clinic.procedures.store');
            Route::post('procedures/availability', [ProcedureController::class, 'availability'])->name('surgery-clinic.procedures.availability');
            Route::get('procedures/{id}', [ProcedureController::class, 'show'])->whereUuid('id')->name('surgery-clinic.procedures.show');
            Route::put('procedures/{id}', [ProcedureController::class, 'update'])->whereUuid('id')->name('surgery-clinic.procedures.update');
            Route::post('procedures/{id}/cancel', [ProcedureController::class, 'cancel'])->whereUuid('id')->name('surgery-clinic.procedures.cancel');
            Route::post('procedures/{id}/advance', [ProcedureController::class, 'advance'])->whereUuid('id')->name('surgery-clinic.procedures.advance');
            Route::post('procedures/{id}/counts', [ProcedureController::class, 'counts'])->whereUuid('id')->name('surgery-clinic.procedures.counts');
            Route::put('procedures/{id}/anesthesia', [ProcedureController::class, 'anesthesia'])->whereUuid('id')->name('surgery-clinic.procedures.anesthesia');

            Route::get('procedures/{id}/checklists', [SafetyController::class, 'checklists'])->whereUuid('id')->name('surgery-clinic.checklists.index');
            Route::post('procedures/{id}/checklists/{phase}/complete', [SafetyController::class, 'complete'])->whereUuid('id')->where('phase', 'sign_in|time_out|sign_out')->name('surgery-clinic.checklists.complete');
            Route::get('procedures/{id}/implants', [SafetyController::class, 'implants'])->whereUuid('id')->name('surgery-clinic.implants.index');
            Route::post('procedures/{id}/implants', [SafetyController::class, 'logImplant'])->whereUuid('id')->name('surgery-clinic.implants.store');
            Route::get('procedures/{id}/drugs', [SafetyController::class, 'drugs'])->whereUuid('id')->name('surgery-clinic.drugs.index');
            Route::post('procedures/{id}/drugs', [SafetyController::class, 'administer'])->whereUuid('id')->name('surgery-clinic.drugs.store');
            Route::get('narcotics-register', [SafetyController::class, 'register'])->name('surgery-clinic.narcotics-register');

            Route::get('billing/profile', [BillingController::class, 'profile'])->name('surgery-clinic.billing.profile');
            Route::put('billing/profile', [BillingController::class, 'updateProfile'])->name('surgery-clinic.billing.profile.update');
            Route::get('procedures/{id}/claims', [BillingController::class, 'claims'])->whereUuid('id')->name('surgery-clinic.claims.index');
            Route::post('procedures/{id}/billing/preview', [BillingController::class, 'preview'])->whereUuid('id')->name('surgery-clinic.billing.preview');
            Route::post('procedures/{id}/billing/split', [BillingController::class, 'split'])->whereUuid('id')->name('surgery-clinic.billing.split');
            Route::post('procedures/{id}/billing/invoice', [BillingController::class, 'invoice'])->whereUuid('id')->name('surgery-clinic.billing.invoice');
            Route::post('procedures/{id}/billing/export', [BillingController::class, 'export'])->whereUuid('id')->name('surgery-clinic.billing.export');
            Route::get('claims/{id}/payload', [BillingController::class, 'payload'])->whereUuid('id')->name('surgery-clinic.claims.payload');

            Route::get('fees/splits', [FeeController::class, 'index'])->name('surgery-clinic.fees.splits');
            Route::get('fees/overview', [FeeController::class, 'overview'])->name('surgery-clinic.fees.overview');
            Route::post('procedures/{id}/fees/calculate', [FeeController::class, 'calculate'])->whereUuid('id')->name('surgery-clinic.fees.calculate');
            Route::post('fees/reconcile', [FeeController::class, 'reconcile'])->name('surgery-clinic.fees.reconcile');
            Route::post('fees/settle/{staffId}', [FeeController::class, 'settle'])->whereUuid('staffId')->name('surgery-clinic.fees.settle');
            Route::get('fees/settlements', [FeeController::class, 'settlements'])->name('surgery-clinic.fees.settlements');
        });
    });

// Doctor portal: a doctor reaches the own surgeries and fees only, enforced by SurgeryClinicPolicy::doctorPortal (module "surgery_clinic_doctor").
Route::prefix('api/v1/surgery-clinic')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:surgery_clinic_doctor'])
    ->group(function (): void {
        Route::get('doctor-portal', [FeeController::class, 'portal'])->name('surgery-clinic.doctor-portal');
        Route::get('doctor-portal/dictionary', [DictionaryController::class, 'doctorDictionary'])->name('surgery-clinic.doctor-portal.dictionary');
    });
