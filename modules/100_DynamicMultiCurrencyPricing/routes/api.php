<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListController;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\CurrencyPriceListItemController;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\DictionaryController;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\FxCorridorController;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\MarginGuardController;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\RoundingProfileController;

/*
|--------------------------------------------------------------------------
| Dynamic multi-currency price lists (Issue #455)
|--------------------------------------------------------------------------
*/

// Price lists, rounding profiles, FX corridors and the guided repricing: finance and sales managers (module "fx_pricing").
Route::prefix('api/v1/fx-pricing')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:fx_pricing'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('fx-pricing.dictionary');
        Route::get('spot-rate', [DictionaryController::class, 'spotRate'])->name('fx-pricing.spot-rate');

        Route::get('rounding-profiles', [RoundingProfileController::class, 'index'])->name('fx-pricing.rounding-profiles.index');
        Route::post('rounding-profiles', [RoundingProfileController::class, 'store'])->name('fx-pricing.rounding-profiles.store');
        Route::post('rounding-profiles/preview', [RoundingProfileController::class, 'preview'])->name('fx-pricing.rounding-profiles.preview');
        Route::get('rounding-profiles/{id}', [RoundingProfileController::class, 'show'])->whereUuid('id')->name('fx-pricing.rounding-profiles.show');
        Route::put('rounding-profiles/{id}', [RoundingProfileController::class, 'update'])->whereUuid('id')->name('fx-pricing.rounding-profiles.update');
        Route::delete('rounding-profiles/{id}', [RoundingProfileController::class, 'destroy'])->whereUuid('id')->name('fx-pricing.rounding-profiles.destroy');

        Route::get('price-lists', [CurrencyPriceListController::class, 'index'])->name('fx-pricing.price-lists.index');
        Route::post('price-lists', [CurrencyPriceListController::class, 'store'])->name('fx-pricing.price-lists.store');
        Route::get('price-lists/{id}', [CurrencyPriceListController::class, 'show'])->whereUuid('id')->name('fx-pricing.price-lists.show');
        Route::put('price-lists/{id}', [CurrencyPriceListController::class, 'update'])->whereUuid('id')->name('fx-pricing.price-lists.update');
        Route::delete('price-lists/{id}', [CurrencyPriceListController::class, 'destroy'])->whereUuid('id')->name('fx-pricing.price-lists.destroy');
        Route::get('price-lists/{id}/clause-preview', [CurrencyPriceListController::class, 'clausePreview'])->whereUuid('id')->name('fx-pricing.price-lists.clause-preview');

        Route::get('price-lists/{id}/items', [CurrencyPriceListItemController::class, 'index'])->whereUuid('id')->name('fx-pricing.items.index');
        Route::post('price-lists/{id}/items', [CurrencyPriceListItemController::class, 'store'])->whereUuid('id')->name('fx-pricing.items.store');
        Route::post('price-lists/{id}/items/generate', [CurrencyPriceListItemController::class, 'generate'])->whereUuid('id')->name('fx-pricing.items.generate');
        Route::put('price-lists/{id}/items/{itemId}', [CurrencyPriceListItemController::class, 'update'])->whereUuid(['id', 'itemId'])->name('fx-pricing.items.update');
        Route::post('price-lists/{id}/items/{itemId}/reset-override', [CurrencyPriceListItemController::class, 'resetOverride'])->whereUuid(['id', 'itemId'])->name('fx-pricing.items.reset-override');
        Route::delete('price-lists/{id}/items/{itemId}', [CurrencyPriceListItemController::class, 'destroy'])->whereUuid(['id', 'itemId'])->name('fx-pricing.items.destroy');

        Route::get('price-lists/{id}/corridor', [FxCorridorController::class, 'show'])->whereUuid('id')->name('fx-pricing.corridor.show');
        Route::put('price-lists/{id}/corridor', [FxCorridorController::class, 'update'])->whereUuid('id')->name('fx-pricing.corridor.update');
        Route::post('price-lists/{id}/corridor/evaluate', [FxCorridorController::class, 'evaluate'])->whereUuid('id')->name('fx-pricing.corridor.evaluate');
        Route::post('price-lists/{id}/reprice/preview', [FxCorridorController::class, 'previewReprice'])->whereUuid('id')->name('fx-pricing.reprice.preview');
        Route::post('price-lists/{id}/reprice', [FxCorridorController::class, 'reprice'])->whereUuid('id')->name('fx-pricing.reprice.apply');
        Route::get('corridor-proposals', [FxCorridorController::class, 'proposals'])->name('fx-pricing.proposals.index');
        Route::post('corridor-proposals/{id}/dismiss', [FxCorridorController::class, 'dismiss'])->whereUuid('id')->name('fx-pricing.proposals.dismiss');
    });

// Margin protection of quotes and sales orders: whoever writes them evaluates the margin; unlocking is limited by the policy to the approvers.
Route::prefix('api/v1/fx-pricing/margin-guard')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:fx_pricing_guard'])
    ->group(function (): void {
        Route::post('evaluate', [MarginGuardController::class, 'evaluate'])->name('fx-pricing.margin-guard.evaluate');
        Route::post('preview-line', [MarginGuardController::class, 'previewLine'])->name('fx-pricing.margin-guard.preview-line');
        Route::get('alerts', [MarginGuardController::class, 'alerts'])->name('fx-pricing.margin-guard.alerts');
        Route::post('documents/{documentType}/{documentId}/unlock', [MarginGuardController::class, 'unlockDocument'])
            ->where('documentType', 'QUOTE|SALES_ORDER')->whereUuid('documentId')->name('fx-pricing.margin-guard.unlock-document');
        Route::post('alerts/{id}/unlock', [MarginGuardController::class, 'unlock'])->whereUuid('id')->name('fx-pricing.margin-guard.unlock');
        Route::post('alerts/{id}/reject', [MarginGuardController::class, 'reject'])->whereUuid('id')->name('fx-pricing.margin-guard.reject');
    });
