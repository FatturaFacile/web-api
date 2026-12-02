<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PublicAdministration\Http\Controllers\DictionaryController;
use Modules\PublicAdministration\Http\Controllers\InvoiceValidationController;
use Modules\PublicAdministration\Http\Controllers\IpaController;
use Modules\PublicAdministration\Http\Controllers\NsoOrderController;
use Modules\PublicAdministration\Http\Controllers\NsoWebhookController;

/*
|--------------------------------------------------------------------------
| Public administration invoicing, CIG / CUP and NSO orders (Issue #285)
|--------------------------------------------------------------------------
*/

// Call of the PEPPOL access point: signed with the shared secret, no user session.
Route::post('api/v1/webhooks/nso/orders/{tenant}', NsoWebhookController::class)
    ->middleware(['api', 'throttle:120,1'])
    ->whereUuid('tenant')
    ->name('public-administration.nso.webhook');

// Invoicing roles (module "invoicing").
Route::prefix('api/v1/public-administration')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:invoicing'])
    ->group(function (): void {
        Route::get('dictionary', [DictionaryController::class, 'dictionary'])->name('public-administration.dictionary');

        Route::get('ipa/lookup', [IpaController::class, 'lookup'])->name('public-administration.ipa.lookup');
        Route::get('ipa/search', [IpaController::class, 'search'])->name('public-administration.ipa.search');
        Route::post('ipa/import', [IpaController::class, 'import'])->name('public-administration.ipa.import');
        Route::post('contacts/{contact}/verify-ipa', [IpaController::class, 'verifyContact'])->whereUuid('contact')->name('public-administration.contacts.verify-ipa');

        Route::get('invoices/{invoice}/validation', [InvoiceValidationController::class, 'validation'])->whereUuid('invoice')->name('public-administration.invoices.validation');
        Route::post('split-payment/preview', [InvoiceValidationController::class, 'splitPaymentPreview'])->name('public-administration.split-payment.preview');

        Route::get('nso/summary', [DictionaryController::class, 'summary'])->name('public-administration.nso.summary');
        Route::get('nso/orders', [NsoOrderController::class, 'index'])->name('public-administration.nso.orders.index');
        Route::post('nso/orders/import', [NsoOrderController::class, 'import'])->name('public-administration.nso.orders.import');
        Route::get('nso/orders/{order}', [NsoOrderController::class, 'show'])->whereUuid('order')->name('public-administration.nso.orders.show');
        Route::post('nso/orders/{order}/resolve', [NsoOrderController::class, 'resolve'])->whereUuid('order')->name('public-administration.nso.orders.resolve');
        Route::post('nso/orders/{order}/respond', [NsoOrderController::class, 'respond'])->whereUuid('order')->name('public-administration.nso.orders.respond');
        Route::post('nso/orders/{order}/invoice', [NsoOrderController::class, 'invoice'])->whereUuid('order')->name('public-administration.nso.orders.invoice');
    });
