<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ReturnableTransportItems\Http\Controllers\BillingController;
use Modules\ReturnableTransportItems\Http\Controllers\CatalogController;
use Modules\ReturnableTransportItems\Http\Controllers\CustodyController;
use Modules\ReturnableTransportItems\Http\Controllers\DepositController;
use Modules\ReturnableTransportItems\Http\Controllers\PickupController;
use Modules\ReturnableTransportItems\Http\Controllers\PortalController;
use Modules\ReturnableTransportItems\Http\Controllers\SanitationController;
use Modules\ReturnableTransportItems\Http\Controllers\UnitController;

/*
|--------------------------------------------------------------------------
| Returnable transport items: RTI custody, demurrage and sanitation cycles (Mod 234 / Issue #480)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/rti')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:rti'])
    ->group(function (): void {
        Route::get('dashboard', [CatalogController::class, 'dashboard'])->name('rti.dashboard');

        Route::get('container-types', [CatalogController::class, 'types'])->name('rti.container-types.index');
        Route::post('container-types', [CatalogController::class, 'storeType'])->name('rti.container-types.store');
        Route::get('container-types/{id}', [CatalogController::class, 'showType'])->whereUuid('id')->name('rti.container-types.show');
        Route::put('container-types/{id}', [CatalogController::class, 'updateType'])->whereUuid('id')->name('rti.container-types.update');
        Route::delete('container-types/{id}', [CatalogController::class, 'destroyType'])->whereUuid('id')->name('rti.container-types.destroy');

        Route::get('deposits', [DepositController::class, 'index'])->name('rti.deposits.index');
        Route::get('deposits/balances', [DepositController::class, 'balances'])->name('rti.deposits.balances');

        Route::get('rules', [CatalogController::class, 'rules'])->name('rti.rules.index');
        Route::get('rules/resolve', [CatalogController::class, 'resolve'])->name('rti.rules.resolve');
        Route::post('rules', [CatalogController::class, 'storeRule'])->name('rti.rules.store');
        Route::get('rules/{id}', [CatalogController::class, 'showRule'])->whereUuid('id')->name('rti.rules.show');
        Route::put('rules/{id}', [CatalogController::class, 'updateRule'])->whereUuid('id')->name('rti.rules.update');
        Route::delete('rules/{id}', [CatalogController::class, 'destroyRule'])->whereUuid('id')->name('rti.rules.destroy');

        Route::get('units', [UnitController::class, 'index'])->name('rti.units.index');
        Route::post('units', [UnitController::class, 'store'])->name('rti.units.store');
        Route::post('units/generate', [UnitController::class, 'generate'])->name('rti.units.generate');
        Route::get('units/scan/{code}', [UnitController::class, 'scan'])->name('rti.units.scan');
        Route::get('units/{id}', [UnitController::class, 'show'])->whereUuid('id')->name('rti.units.show');
        Route::get('units/{id}/timeline', [UnitController::class, 'timeline'])->whereUuid('id')->name('rti.units.timeline');
        Route::put('units/{id}', [UnitController::class, 'update'])->whereUuid('id')->name('rti.units.update');
        Route::delete('units/{id}', [UnitController::class, 'destroy'])->whereUuid('id')->name('rti.units.destroy');

        Route::get('movements', [CustodyController::class, 'index'])->name('rti.movements.index');
        Route::post('movements/dispatch', [CustodyController::class, 'dispatch'])->name('rti.movements.dispatch');
        Route::post('movements/return', [CustodyController::class, 'receive'])->name('rti.movements.return');
        Route::post('movements/transfer', [CustodyController::class, 'transfer'])->name('rti.movements.transfer');
        Route::post('movements/adjust', [CustodyController::class, 'adjust'])->name('rti.movements.adjust');
        Route::post('movements/lost', [CustodyController::class, 'lost'])->name('rti.movements.lost');
        Route::get('movements/{id}', [CustodyController::class, 'show'])->whereUuid('id')->name('rti.movements.show');

        Route::get('balances', [CustodyController::class, 'balances'])->name('rti.balances.index');
        Route::get('statements/{counterpartyType}/{counterpartyId}', [CustodyController::class, 'statement'])->whereIn('counterpartyType', ['customer', 'supplier', 'carrier'])->whereUuid('counterpartyId')->name('rti.statements.show');
        Route::post('statements/{counterpartyType}/{counterpartyId}/send', [CustodyController::class, 'sendStatement'])->whereIn('counterpartyType', ['customer', 'supplier', 'carrier'])->whereUuid('counterpartyId')->name('rti.statements.send');

        Route::get('sanitation/queue', [SanitationController::class, 'queue'])->name('rti.sanitation.queue');
        Route::get('sanitation/cycles', [SanitationController::class, 'cycles'])->name('rti.sanitation.cycles.index');
        Route::post('sanitation/cycles', [SanitationController::class, 'open'])->name('rti.sanitation.cycles.open');
        Route::post('sanitation/cycles/{id}/start', [SanitationController::class, 'start'])->whereUuid('id')->name('rti.sanitation.cycles.start');
        Route::post('sanitation/cycles/{id}/complete', [SanitationController::class, 'complete'])->whereUuid('id')->name('rti.sanitation.cycles.complete');

        Route::get('billings', [BillingController::class, 'index'])->name('rti.billings.index');
        Route::post('billings/preview', [BillingController::class, 'preview'])->name('rti.billings.preview');
        Route::post('billings/generate', [BillingController::class, 'generate'])->name('rti.billings.generate');
        Route::get('billings/{id}', [BillingController::class, 'show'])->whereUuid('id')->name('rti.billings.show');
        Route::post('billings/{id}/approve', [BillingController::class, 'approve'])->whereUuid('id')->name('rti.billings.approve');
        Route::post('billings/{id}/cancel', [BillingController::class, 'cancel'])->whereUuid('id')->name('rti.billings.cancel');
        Route::post('billings/{id}/invoice', [BillingController::class, 'invoice'])->whereUuid('id')->name('rti.billings.invoice');

        Route::get('pickup-requests', [PickupController::class, 'index'])->name('rti.pickup-requests.index');
        Route::post('pickup-requests', [PickupController::class, 'store'])->name('rti.pickup-requests.store');
        Route::get('pickup-requests/{id}', [PickupController::class, 'show'])->whereUuid('id')->name('rti.pickup-requests.show');
        Route::post('pickup-requests/{id}/schedule', [PickupController::class, 'schedule'])->whereUuid('id')->name('rti.pickup-requests.schedule');
        Route::post('pickup-requests/{id}/complete', [PickupController::class, 'complete'])->whereUuid('id')->name('rti.pickup-requests.complete');
        Route::post('pickup-requests/{id}/cancel', [PickupController::class, 'cancel'])->whereUuid('id')->name('rti.pickup-requests.cancel');
    });

// Account-less statement portal of customers and carriers: the token of the e-mailed link (stored hashed) is the credential, the endpoints are throttled by IP.
Route::prefix('api/v1/public/rti-portal')
    ->middleware(['api', 'locale', 'throttle:'.(int) config('rti.portal.throttle_per_minute', 30).',1'])
    ->group(function (): void {
        Route::get('dictionary', [PortalController::class, 'dictionary'])->name('rti.portal.dictionary');
        Route::get('{token}', [PortalController::class, 'statement'])->name('rti.portal.statement');
        Route::get('{token}/pickup-requests', [PortalController::class, 'pickups'])->name('rti.portal.pickups');
        Route::post('{token}/pickup-requests', [PortalController::class, 'requestPickup'])->name('rti.portal.pickups.store');
    });
