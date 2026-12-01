<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\InternationalTaxEngine\Http\Controllers\CrossBorderController;
use Modules\InternationalTaxEngine\Http\Controllers\DictionaryController;
use Modules\InternationalTaxEngine\Http\Controllers\OssReturnController;
use Modules\InternationalTaxEngine\Http\Controllers\TaxDeterminationController;
use Modules\InternationalTaxEngine\Http\Controllers\VatRateController;

/*
|--------------------------------------------------------------------------
| International tax rules engine (Mod 184 / Issue #430)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/tax-engine')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale'])
    ->group(function (): void {
        // A simulation and a split preview are POSTs that save nothing: read access is enough.
        Route::middleware('module.access:tax_engine,read')->group(function (): void {
            Route::post('determine', [TaxDeterminationController::class, 'determine'])->name('tax-engine.determine');
            Route::post('pro-rata', [TaxDeterminationController::class, 'proRata'])->name('tax-engine.pro-rata');
        });

        Route::middleware('module.access:tax_engine')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('tax-engine.dictionary');

            Route::get('vat-rates', [VatRateController::class, 'index'])->name('tax-engine.vat-rates.index');
            Route::post('vat-rates/{id}/intervals', [VatRateController::class, 'storeInterval'])->whereUuid('id')->name('tax-engine.vat-rates.intervals.store');
            Route::put('vat-rates/{id}/intervals/{intervalId}', [VatRateController::class, 'updateInterval'])->whereUuid(['id', 'intervalId'])->name('tax-engine.vat-rates.intervals.update');
            Route::delete('vat-rates/intervals/{intervalId}', [VatRateController::class, 'destroyInterval'])->whereUuid('intervalId')->name('tax-engine.vat-rates.intervals.destroy');

            Route::get('rules', [TaxDeterminationController::class, 'rules'])->name('tax-engine.rules.index');
            Route::post('transactions', [TaxDeterminationController::class, 'record'])->name('tax-engine.transactions.store');

            Route::get('cross-border/summary', [CrossBorderController::class, 'summary'])->name('tax-engine.cross-border.summary');
            Route::get('settings', [CrossBorderController::class, 'settings'])->name('tax-engine.settings.show');
            Route::put('settings', [CrossBorderController::class, 'updateSettings'])->name('tax-engine.settings.update');
            Route::post('exchange-rates', [CrossBorderController::class, 'importRates'])->name('tax-engine.exchange-rates.store');

            Route::get('oss-returns', [OssReturnController::class, 'index'])->name('tax-engine.oss-returns.index');
            Route::post('oss-returns/compile', [OssReturnController::class, 'compile'])->name('tax-engine.oss-returns.compile');
            Route::get('oss-returns/{id}', [OssReturnController::class, 'show'])->whereUuid('id')->name('tax-engine.oss-returns.show');
            Route::post('oss-returns/{id}/export-xml', [OssReturnController::class, 'exportXml'])->whereUuid('id')->name('tax-engine.oss-returns.export-xml');
            Route::get('oss-returns/{id}/xml', [OssReturnController::class, 'downloadXml'])->whereUuid('id')->name('tax-engine.oss-returns.xml');
            Route::post('oss-returns/{id}/submit', [OssReturnController::class, 'submit'])->whereUuid('id')->name('tax-engine.oss-returns.submit');
        });
    });
