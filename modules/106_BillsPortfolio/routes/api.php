<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\BillsPortfolio\Http\Controllers\DiscountListController;
use Modules\BillsPortfolio\Http\Controllers\EffectController;
use Modules\BillsPortfolio\Http\Controllers\LookupController;
use Modules\BillsPortfolio\Http\Controllers\ProtestController;
use Modules\BillsPortfolio\Http\Controllers\SettingsController;

/*
|--------------------------------------------------------------------------
| Bills of exchange and checks portfolio: vault, endorsement, renewal, bank lists, unpaid and protests (Mod 229 / Issue #475)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/bills-portfolio')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:bills_portfolio'])
    ->group(function (): void {
        Route::get('dashboard', [LookupController::class, 'dashboard'])->name('portfolio.dashboard');
        Route::get('dictionary', [LookupController::class, 'dictionary'])->name('portfolio.dictionary');
        Route::get('eligible-installments', [LookupController::class, 'installments'])->name('portfolio.eligible');
        Route::get('supplier-open-items', [LookupController::class, 'supplierItems'])->name('portfolio.supplier-items');

        Route::post('stamp-duty/calculate', [EffectController::class, 'stampDuty'])->name('portfolio.stamp.calculate');
        Route::get('stamp-rules', [SettingsController::class, 'stampRules'])->name('portfolio.stamp-rules.index');
        Route::post('stamp-rules', [SettingsController::class, 'storeStampRule'])->name('portfolio.stamp-rules.store');
        Route::put('stamp-rules/{id}', [SettingsController::class, 'updateStampRule'])->whereUuid('id')->name('portfolio.stamp-rules.update');

        Route::get('castelletto', [SettingsController::class, 'castelletto'])->name('portfolio.castelletto');
        Route::put('castelletto/{bankAccountId}', [SettingsController::class, 'setCeiling'])->whereUuid('bankAccountId')->name('portfolio.castelletto.ceiling');

        Route::get('account-defaults', [SettingsController::class, 'accountDefaults'])->name('portfolio.accounts.index');
        Route::put('account-defaults/{role}', [SettingsController::class, 'saveAccountDefault'])->name('portfolio.accounts.save');

        Route::get('effects', [EffectController::class, 'index'])->name('portfolio.effects.index');
        Route::post('effects', [EffectController::class, 'store'])->name('portfolio.effects.store');
        Route::get('effects/{id}', [EffectController::class, 'show'])->whereUuid('id')->name('portfolio.effects.show');
        Route::put('effects/{id}', [EffectController::class, 'update'])->whereUuid('id')->name('portfolio.effects.update');
        Route::post('effects/{id}/scans', [EffectController::class, 'scan'])->whereUuid('id')->name('portfolio.effects.scan');
        Route::get('effects/{id}/scans/{scanId}', [EffectController::class, 'scanDownload'])->whereUuid(['id', 'scanId'])->name('portfolio.effects.scan.download');
        Route::get('effects/{id}/form', [EffectController::class, 'form'])->whereUuid('id')->name('portfolio.effects.form');
        Route::post('effects/{id}/endorse', [EffectController::class, 'endorse'])->whereUuid('id')->name('portfolio.effects.endorse');
        Route::post('effects/{id}/settle', [EffectController::class, 'settle'])->whereUuid('id')->name('portfolio.effects.settle');
        Route::post('effects/{id}/renewal-preview', [EffectController::class, 'renewalPreview'])->whereUuid('id')->name('portfolio.effects.renewal-preview');
        Route::post('effects/{id}/renew', [EffectController::class, 'renew'])->whereUuid('id')->name('portfolio.effects.renew');
        Route::post('effects/{id}/return-preview', [ProtestController::class, 'preview'])->whereUuid('id')->name('portfolio.effects.return-preview');
        Route::post('effects/{id}/return', [ProtestController::class, 'store'])->whereUuid('id')->name('portfolio.effects.return');

        Route::get('lists', [DiscountListController::class, 'index'])->name('portfolio.lists.index');
        Route::post('lists', [DiscountListController::class, 'store'])->name('portfolio.lists.store');
        Route::post('lists/quote', [DiscountListController::class, 'quote'])->name('portfolio.lists.quote');
        Route::post('check-deposits', [DiscountListController::class, 'deposit'])->name('portfolio.check-deposits');
        Route::get('lists/{id}', [DiscountListController::class, 'show'])->whereUuid('id')->name('portfolio.lists.show');
        Route::delete('lists/{id}', [DiscountListController::class, 'destroy'])->whereUuid('id')->name('portfolio.lists.destroy');
        Route::post('lists/{id}/present', [DiscountListController::class, 'present'])->whereUuid('id')->name('portfolio.lists.present');
        Route::post('lists/{id}/credit', [DiscountListController::class, 'credit'])->whereUuid('id')->name('portfolio.lists.credit');
        Route::post('lists/{id}/settle', [DiscountListController::class, 'settle'])->whereUuid('id')->name('portfolio.lists.settle');
        Route::get('lists/{id}/pdf', [DiscountListController::class, 'pdf'])->whereUuid('id')->name('portfolio.lists.pdf');
        Route::get('lists/{id}/export', [DiscountListController::class, 'export'])->whereUuid('id')->name('portfolio.lists.export');

        Route::get('dossiers', [ProtestController::class, 'index'])->name('portfolio.dossiers.index');
        Route::get('dossiers/{id}', [ProtestController::class, 'show'])->whereUuid('id')->name('portfolio.dossiers.show');
        Route::put('dossiers/{id}', [ProtestController::class, 'update'])->whereUuid('id')->name('portfolio.dossiers.update');
        Route::post('dossiers/{id}/recharge', [ProtestController::class, 'recharge'])->whereUuid('id')->name('portfolio.dossiers.recharge');
    });
