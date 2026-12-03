<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\FiscalEngine\Http\Controllers\FiscalEngineController;
use Modules\FiscalEngine\Http\Controllers\FiscalRuleController;

/*
|--------------------------------------------------------------------------
| Shared fiscal engine (Mod 107): country strategies, effective-dated rule table, preventive XML schema pipeline
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/fiscal-engine')->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])->group(function (): void {
    Route::middleware('module.access:fiscal_engine,read')->group(function (): void {
        Route::get('countries', [FiscalEngineController::class, 'countries'])->name('fiscal-engine.countries');
        Route::get('xml-schemas', [FiscalEngineController::class, 'xmlSchemas'])->name('fiscal-engine.xml-schemas');
        Route::post('xml-preflight', [FiscalEngineController::class, 'preflight'])->name('fiscal-engine.xml-preflight');
        Route::get('rules', [FiscalRuleController::class, 'index'])->name('fiscal-engine.rules.index');
        Route::get('rules/{id}', [FiscalRuleController::class, 'show'])->whereUuid('id')->name('fiscal-engine.rules.show');
        Route::get('{country}/vat-rates', [FiscalEngineController::class, 'vatRates'])->where('country', '[A-Za-z]{2}')->name('fiscal-engine.vat-rates');
        Route::get('{country}/stamp-duty', [FiscalEngineController::class, 'stampDuty'])->where('country', '[A-Za-z]{2}')->name('fiscal-engine.stamp-duty');
        Route::get('{country}/withholding', [FiscalEngineController::class, 'withholding'])->where('country', '[A-Za-z]{2}')->name('fiscal-engine.withholding');
    });

    Route::middleware('module.access:fiscal_engine')->group(function (): void {
        Route::post('rules', [FiscalRuleController::class, 'store'])->name('fiscal-engine.rules.store');
        Route::put('rules/{id}', [FiscalRuleController::class, 'update'])->whereUuid('id')->name('fiscal-engine.rules.update');
        Route::delete('rules/{id}', [FiscalRuleController::class, 'destroy'])->whereUuid('id')->name('fiscal-engine.rules.destroy');
    });
});
