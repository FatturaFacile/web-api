<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\RmaEngine\Http\Controllers\AnalyticsController;
use Modules\RmaEngine\Http\Controllers\PhotoController;
use Modules\RmaEngine\Http\Controllers\PolicyController;
use Modules\RmaEngine\Http\Controllers\RmaController;

/*
| Enterprise RMA, returns and replacements engine (Mod 089 / Issue #277). module.access:rma_engine lets every member read (GET) and only the roles
| with write access of config/permissions.php change anything; RmaPolicy reserves approving, settling and the policies to owners and administrators.
*/
Route::prefix('api/v1/rma-engine')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:rma_engine'])
    ->name('api.v1.rma-engine.')
    ->group(function (): void {
        Route::get('summary', [RmaController::class, 'summary'])->name('summary');
        Route::get('sources', [RmaController::class, 'sources'])->name('sources');
        Route::get('carriers', [RmaController::class, 'carriers'])->name('carriers');
        Route::get('scan/{barcode}', [RmaController::class, 'scan'])->name('scan');

        Route::get('rmas', [RmaController::class, 'index'])->name('rmas.index');
        Route::post('rmas', [RmaController::class, 'store'])->name('rmas.store');
        Route::get('rmas/{id}', [RmaController::class, 'show'])->whereUuid('id')->name('rmas.show');
        Route::post('rmas/{id}/approve', [RmaController::class, 'approve'])->whereUuid('id')->name('rmas.approve');
        Route::get('rmas/{id}/label', [RmaController::class, 'label'])->whereUuid('id')->name('rmas.label.show');
        Route::post('rmas/{id}/label', [RmaController::class, 'generateLabel'])->whereUuid('id')->name('rmas.label.store');
        Route::post('rmas/{id}/receive-inspect', [RmaController::class, 'receiveInspect'])->whereUuid('id')->name('rmas.receive-inspect');
        Route::post('rmas/{id}/settlement/preview', [RmaController::class, 'preview'])->whereUuid('id')->name('rmas.settlement.preview');
        Route::post('rmas/{id}/settle', [RmaController::class, 'settle'])->whereUuid('id')->name('rmas.settle');

        Route::get('photos', [PhotoController::class, 'show'])->name('photos.show');
        Route::post('photos', [PhotoController::class, 'store'])->name('photos.store');

        Route::get('analytics/return-rates', [AnalyticsController::class, 'returnRates'])->name('analytics.return-rates');

        Route::get('policies', [PolicyController::class, 'index'])->name('policies.index');
        Route::put('policies', [PolicyController::class, 'upsert'])->name('policies.upsert');
    });
