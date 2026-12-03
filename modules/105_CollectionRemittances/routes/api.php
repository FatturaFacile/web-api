<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\CollectionRemittances\Http\Controllers\CreditLineController;
use Modules\CollectionRemittances\Http\Controllers\DictionaryController;
use Modules\CollectionRemittances\Http\Controllers\MandateController;
use Modules\CollectionRemittances\Http\Controllers\RemittanceController;
use Modules\CollectionRemittances\Http\Controllers\UnpaidController;

/*
|--------------------------------------------------------------------------
| Collection remittances: Ri.Ba. CBI, SEPA SDD / LSV+ / BDD, SBF advance and factoring (Mod 146 / Issue #392)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/collection-remittances')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:collection_remittances'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('collections.dictionary');

        Route::get('eligible-installments', [RemittanceController::class, 'eligible'])->name('collections.eligible');

        Route::get('remittances', [RemittanceController::class, 'index'])->name('collections.remittances.index');
        Route::post('remittances', [RemittanceController::class, 'store'])->name('collections.remittances.store');
        Route::post('remittances/simulate', [RemittanceController::class, 'simulate'])->name('collections.remittances.simulate');
        Route::post('remittances/advance-factoring', [RemittanceController::class, 'storeFinancing'])->name('collections.remittances.financing');
        Route::post('remittances/settle-matured', [RemittanceController::class, 'settleMatured'])->name('collections.remittances.settle');
        Route::get('remittances/{id}', [RemittanceController::class, 'show'])->whereUuid('id')->name('collections.remittances.show');
        Route::post('remittances/{id}/generate-file', [RemittanceController::class, 'generateFile'])->whereUuid('id')->name('collections.remittances.generate');
        Route::post('remittances/{id}/submit', [RemittanceController::class, 'submit'])->whereUuid('id')->name('collections.remittances.submit');
        Route::get('remittances/{id}/download', [RemittanceController::class, 'download'])->whereUuid('id')->name('collections.remittances.download');
        Route::post('remittance-items/{id}/recall', [RemittanceController::class, 'recall'])->whereUuid('id')->name('collections.items.recall');

        Route::get('credit-lines/dashboard', [CreditLineController::class, 'dashboard'])->name('collections.credit-lines.dashboard');
        Route::get('credit-lines', [CreditLineController::class, 'index'])->name('collections.credit-lines.index');
        Route::post('credit-lines', [CreditLineController::class, 'store'])->name('collections.credit-lines.store');
        Route::put('credit-lines/{id}', [CreditLineController::class, 'update'])->whereUuid('id')->name('collections.credit-lines.update');

        Route::get('mandates', [MandateController::class, 'index'])->name('collections.mandates.index');
        Route::post('mandates', [MandateController::class, 'store'])->name('collections.mandates.store');
        Route::get('mandates/{id}', [MandateController::class, 'show'])->whereUuid('id')->name('collections.mandates.show');
        Route::put('mandates/{id}', [MandateController::class, 'update'])->whereUuid('id')->name('collections.mandates.update');
        Route::post('mandates/{id}/document', [MandateController::class, 'document'])->whereUuid('id')->name('collections.mandates.document');
        Route::post('mandates/{id}/activate', [MandateController::class, 'activate'])->whereUuid('id')->name('collections.mandates.activate');
        Route::post('mandates/{id}/suspend', [MandateController::class, 'suspend'])->whereUuid('id')->name('collections.mandates.suspend');
        Route::post('mandates/{id}/revoke', [MandateController::class, 'revoke'])->whereUuid('id')->name('collections.mandates.revoke');
        Route::get('mandates/{id}/pdf', [MandateController::class, 'pdf'])->whereUuid('id')->name('collections.mandates.pdf');

        Route::get('unpaids/dashboard', [UnpaidController::class, 'dashboard'])->name('collections.unpaids.dashboard');
        Route::post('unpaids/process', [UnpaidController::class, 'process'])->name('collections.unpaids.process');
        Route::post('penalty-notes/{id}/issue', [UnpaidController::class, 'issueNote'])->whereUuid('id')->name('collections.penalty-notes.issue');
        Route::post('penalty-notes/{id}/mark-paid', [UnpaidController::class, 'payNote'])->whereUuid('id')->name('collections.penalty-notes.paid');
    });
