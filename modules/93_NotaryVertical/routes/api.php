<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\NotaryVertical\Http\Controllers\BillingController;
use Modules\NotaryVertical\Http\Controllers\DictionaryController;
use Modules\NotaryVertical\Http\Controllers\DossierController;
use Modules\NotaryVertical\Http\Controllers\LedgerController;
use Modules\NotaryVertical\Http\Controllers\MuiController;
use Modules\NotaryVertical\Http\Controllers\RepertoryController;
use Modules\NotaryVertical\Http\Controllers\SimulatorController;

/*
|--------------------------------------------------------------------------
| Notary offices vertical (Mod 361 / Issue #607)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:notary'])
    ->group(function (): void {
        Route::get('verticals/notary/dictionary', [DictionaryController::class, 'dictionary'])->name('notary.dictionary');

        Route::prefix('notary')->group(function (): void {
            Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('notary.dictionary.alias');
            Route::get('dashboard', [SimulatorController::class, 'dashboard'])->name('notary.dashboard');
            Route::post('simulator/quote', [SimulatorController::class, 'quote'])->name('notary.simulator.quote');

            Route::get('dossiers', [DossierController::class, 'index'])->name('notary.dossiers.index');
            Route::post('dossiers', [DossierController::class, 'store'])->name('notary.dossiers.store');
            Route::get('dossiers/{id}', [DossierController::class, 'show'])->whereUuid('id')->name('notary.dossiers.show');
            Route::put('dossiers/{id}', [DossierController::class, 'update'])->whereUuid('id')->name('notary.dossiers.update');
            Route::put('dossiers/{id}/parties', [DossierController::class, 'parties'])->whereUuid('id')->name('notary.dossiers.parties');
            Route::put('dossiers/{id}/assets', [DossierController::class, 'assets'])->whereUuid('id')->name('notary.dossiers.assets');
            Route::put('dossiers/{id}/checklist', [DossierController::class, 'checklist'])->whereUuid('id')->name('notary.dossiers.checklist');
            Route::put('dossiers/{id}/aml', [DossierController::class, 'aml'])->whereUuid('id')->name('notary.dossiers.aml');
            Route::post('dossiers/{id}/transition', [DossierController::class, 'transition'])->whereUuid('id')->name('notary.dossiers.transition');
            Route::post('dossiers/{id}/stipulate', [DossierController::class, 'stipulate'])->whereUuid('id')->name('notary.dossiers.stipulate');
            Route::post('dossiers/{id}/mui', [MuiController::class, 'generate'])->whereUuid('id')->name('notary.mui.generate');
            Route::post('dossiers/{id}/billing/quote', [BillingController::class, 'quote'])->whereUuid('id')->name('notary.billing.quote');
            Route::post('dossiers/{id}/billing/invoice', [BillingController::class, 'invoice'])->whereUuid('id')->name('notary.billing.invoice');

            Route::get('mui/{id}', [MuiController::class, 'show'])->whereUuid('id')->name('notary.mui.show');
            Route::get('mui/{id}/xml', [MuiController::class, 'xml'])->whereUuid('id')->name('notary.mui.xml');
            Route::post('mui/{id}/transmit', [MuiController::class, 'transmit'])->whereUuid('id')->name('notary.mui.transmit');
            Route::post('mui/{id}/register', [MuiController::class, 'register'])->whereUuid('id')->name('notary.mui.register');
            Route::post('mui/{id}/transcribe', [MuiController::class, 'transcribe'])->whereUuid('id')->name('notary.mui.transcribe');
            Route::post('mui/{id}/reject', [MuiController::class, 'reject'])->whereUuid('id')->name('notary.mui.reject');
            Route::post('mui/{id}/voltura', [MuiController::class, 'voltura'])->whereUuid('id')->name('notary.mui.voltura');

            Route::get('repertory', [RepertoryController::class, 'index'])->name('notary.repertory.index');
            Route::get('archive-returns', [RepertoryController::class, 'returns'])->name('notary.archive-returns.index');
            Route::post('archive-returns', [RepertoryController::class, 'generate'])->name('notary.archive-returns.store');
            Route::get('archive-returns/{id}/export', [RepertoryController::class, 'export'])->whereUuid('id')->name('notary.archive-returns.export');

            Route::get('ledger/reconciliation', [LedgerController::class, 'reconciliation'])->name('notary.ledger.reconciliation');
            Route::get('ledger/movements', [LedgerController::class, 'movements'])->name('notary.ledger.movements');
            Route::get('ledger/escrows', [LedgerController::class, 'escrows'])->name('notary.ledger.escrows');
            Route::post('ledger/payments', [LedgerController::class, 'payment'])->name('notary.ledger.payments');
            Route::post('ledger/mui-debits', [LedgerController::class, 'muiDebit'])->name('notary.ledger.mui-debits');
            Route::post('ledger/escrows/{id}/release', [LedgerController::class, 'release'])->whereUuid('id')->name('notary.ledger.escrows.release');
            Route::post('ledger/interest', [LedgerController::class, 'interest'])->name('notary.ledger.interest');
            Route::post('ledger/interest/remit', [LedgerController::class, 'remit'])->name('notary.ledger.interest.remit');
        });
    });
