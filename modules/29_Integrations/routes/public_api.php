<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\Integrations\Http\Controllers\PublicApi\PublicClientController;
use Modules\Integrations\Http\Controllers\PublicApi\PublicF24Controller;
use Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController;
use Modules\Integrations\Http\Controllers\PublicApi\PublicTemplateController;

// Public REST API for external systems: authenticated with an API key (which fixes the tenant), authorised by its resource
// scopes, rate limited per key and per tenant. Reads, and the creation of drafts only.
Route::prefix('api/v1/public')
    ->middleware(['api', 'api.key', 'locale'])
    ->group(function (): void {
        Route::get('invoices', [PublicInvoiceController::class, 'index'])->middleware('api.scope:invoices:read')->name('public.invoices.index');
        Route::get('invoices/{id}', [PublicInvoiceController::class, 'show'])->whereUuid('id')->middleware('api.scope:invoices:read')->name('public.invoices.show');
        Route::post('invoices', [PublicInvoiceController::class, 'store'])->middleware('api.scope:invoices:write')->name('public.invoices.store');
        Route::get('clients', [PublicClientController::class, 'index'])->middleware('api.scope:clients:read')->name('public.clients.index');
        Route::get('f24/deadlines', [PublicF24Controller::class, 'deadlines'])->middleware('api.scope:f24:read')->name('public.f24.deadlines');
        Route::get('templates', [PublicTemplateController::class, 'index'])->middleware('api.scope:templates:read')->name('public.templates.index');
    });
