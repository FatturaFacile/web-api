<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PackagingCompliance\Http\Controllers\ContainerTypeController;
use Modules\PackagingCompliance\Http\Controllers\DeclarationController;
use Modules\PackagingCompliance\Http\Controllers\DocumentPackagingController;
use Modules\PackagingCompliance\Http\Controllers\OptionsController;
use Modules\PackagingCompliance\Http\Controllers\PartnerProfileController;
use Modules\PackagingCompliance\Http\Controllers\ProductPackagingController;
use Modules\PackagingCompliance\Http\Controllers\ReturnableLedgerController;
use Modules\PackagingCompliance\Http\Controllers\TariffController;

/*
|--------------------------------------------------------------------------
| Packaging, returnable containers and environmental contributions (Mod 151 / Issue #397)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:packaging_compliance'])
    ->group(function (): void {
        Route::get('packaging/options', [OptionsController::class, 'show'])->name('packaging.options');

        Route::get('products/{id}/packaging-spec', [ProductPackagingController::class, 'show'])->whereUuid('id')->name('packaging.spec.show');
        Route::put('products/{id}/packaging-spec', [ProductPackagingController::class, 'update'])->whereUuid('id')->name('packaging.spec.update');
        Route::post('packaging/estimate', [ProductPackagingController::class, 'estimate'])->name('packaging.estimate');

        Route::get('contacts/{id}/environmental-profile', [PartnerProfileController::class, 'show'])->whereUuid('id')->name('packaging.profile.show');
        Route::put('contacts/{id}/environmental-profile', [PartnerProfileController::class, 'update'])->whereUuid('id')->name('packaging.profile.update');

        Route::get('packaging/tariffs', [TariffController::class, 'index'])->name('packaging.tariffs.index');
        Route::post('packaging/tariffs', [TariffController::class, 'store'])->name('packaging.tariffs.store');
        Route::put('packaging/tariffs/{id}', [TariffController::class, 'update'])->whereUuid('id')->name('packaging.tariffs.update');
        Route::delete('packaging/tariffs/{id}', [TariffController::class, 'destroy'])->whereUuid('id')->name('packaging.tariffs.destroy');

        Route::get('packaging/container-types', [ContainerTypeController::class, 'index'])->name('packaging.containers.index');
        Route::post('packaging/container-types', [ContainerTypeController::class, 'store'])->name('packaging.containers.store');
        Route::put('packaging/container-types/{id}', [ContainerTypeController::class, 'update'])->whereUuid('id')->name('packaging.containers.update');
        Route::delete('packaging/container-types/{id}', [ContainerTypeController::class, 'destroy'])->whereUuid('id')->name('packaging.containers.destroy');

        Route::get('packaging/returnables/ledger', [ReturnableLedgerController::class, 'ledger'])->name('packaging.returnables.ledger');
        Route::get('packaging/returnables/balances', [ReturnableLedgerController::class, 'balances'])->name('packaging.returnables.balances');
        Route::get('packaging/returnables/partners/{id}/statement', [ReturnableLedgerController::class, 'statement'])->whereUuid('id')->name('packaging.returnables.statement');
        Route::post('packaging/returnables/movements', [ReturnableLedgerController::class, 'record'])->name('packaging.returnables.record');
        Route::post('packaging/returnables/reconcile', [ReturnableLedgerController::class, 'reconcile'])->name('packaging.returnables.reconcile');

        Route::get('ddt/{id}/packaging', [DocumentPackagingController::class, 'deliveryNote'])->whereUuid('id')->name('packaging.ddt.show');
        Route::get('ddt/{id}/packaging/suggestions', [DocumentPackagingController::class, 'suggestions'])->whereUuid('id')->name('packaging.ddt.suggestions');
        Route::get('invoices/{id}/packaging', [DocumentPackagingController::class, 'invoice'])->whereUuid('id')->name('packaging.invoice.show');
        Route::post('invoices/{id}/packaging/recalculate', [DocumentPackagingController::class, 'recalculate'])->whereUuid('id')->name('packaging.invoice.recalculate');

        Route::get('packaging/declarations', [DeclarationController::class, 'index'])->name('packaging.declarations.index');
        Route::post('packaging/declarations/preview', [DeclarationController::class, 'preview'])->name('packaging.declarations.preview');
        Route::post('packaging/declarations', [DeclarationController::class, 'store'])->name('packaging.declarations.store');
        Route::get('packaging/declarations/{id}', [DeclarationController::class, 'show'])->whereUuid('id')->name('packaging.declarations.show');
        Route::post('packaging/declarations/{id}/finalize', [DeclarationController::class, 'finalize'])->whereUuid('id')->name('packaging.declarations.finalize');
        Route::get('packaging/declarations/{id}/export', [DeclarationController::class, 'export'])->whereUuid('id')->name('packaging.declarations.export');
    });
