<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PosTerminal\Http\Controllers\PosCatalogController;
use Modules\PosTerminal\Http\Controllers\PosLookupController;
use Modules\PosTerminal\Http\Controllers\PosOrderController;
use Modules\PosTerminal\Http\Controllers\PosReportController;
use Modules\PosTerminal\Http\Controllers\PosSessionController;
use Modules\PosTerminal\Http\Controllers\PosTerminalController;

/*
|--------------------------------------------------------------------------
| Omnichannel POS terminal (Mod 085 / Issue #205, incorporates #204)
|--------------------------------------------------------------------------
*/

Route::prefix('api/v1/pos-terminal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:pos_terminal'])
    ->group(function (): void {
        Route::get('terminals', [PosTerminalController::class, 'index'])->name('pos-terminal.terminals.index');
        Route::post('terminals', [PosTerminalController::class, 'store'])->name('pos-terminal.terminals.store');
        Route::get('terminals/{id}', [PosTerminalController::class, 'show'])->whereUuid('id')->name('pos-terminal.terminals.show');
        Route::put('terminals/{id}', [PosTerminalController::class, 'update'])->whereUuid('id')->name('pos-terminal.terminals.update');
        Route::delete('terminals/{id}', [PosTerminalController::class, 'destroy'])->whereUuid('id')->name('pos-terminal.terminals.destroy');

        Route::get('catalog-snapshot', [PosCatalogController::class, 'snapshot'])->name('pos-terminal.catalog-snapshot');

        Route::get('sessions', [PosSessionController::class, 'index'])->name('pos-terminal.sessions.index');
        Route::get('sessions/current', [PosSessionController::class, 'current'])->name('pos-terminal.sessions.current');
        Route::post('sessions', [PosSessionController::class, 'store'])->name('pos-terminal.sessions.store');
        Route::get('sessions/{id}', [PosSessionController::class, 'show'])->whereUuid('id')->name('pos-terminal.sessions.show');
        Route::get('sessions/{id}/cash-movements', [PosSessionController::class, 'cashMovements'])->whereUuid('id')->name('pos-terminal.sessions.cash-movements.index');
        Route::post('sessions/{id}/cash-movements', [PosSessionController::class, 'recordCashMovement'])->whereUuid('id')->name('pos-terminal.sessions.cash-movements.store');
        Route::get('sessions/{id}/x-report', [PosSessionController::class, 'xReport'])->whereUuid('id')->name('pos-terminal.sessions.x-report');
        Route::get('sessions/{id}/parked-orders', [PosOrderController::class, 'parked'])->whereUuid('id')->name('pos-terminal.sessions.parked-orders');
        Route::post('sessions/{id}/begin-closing', [PosSessionController::class, 'beginClosing'])->whereUuid('id')->name('pos-terminal.sessions.begin-closing');
        Route::post('sessions/{id}/close', [PosSessionController::class, 'close'])->whereUuid('id')->name('pos-terminal.sessions.close');

        Route::get('orders', [PosOrderController::class, 'index'])->name('pos-terminal.orders.index');
        Route::post('orders/complete', [PosOrderController::class, 'complete'])->name('pos-terminal.orders.complete');
        Route::post('orders/sync', [PosOrderController::class, 'sync'])->name('pos-terminal.orders.sync');
        Route::post('orders/park', [PosOrderController::class, 'park'])->name('pos-terminal.orders.park');
        Route::get('orders/{id}', [PosOrderController::class, 'show'])->whereUuid('id')->name('pos-terminal.orders.show');
        Route::get('orders/{id}/receipt', [PosOrderController::class, 'receipt'])->whereUuid('id')->name('pos-terminal.orders.receipt');
        Route::delete('orders/{id}', [PosOrderController::class, 'discard'])->whereUuid('id')->name('pos-terminal.orders.discard');

        Route::get('z-reports', [PosReportController::class, 'index'])->name('pos-terminal.z-reports.index');
        Route::get('z-reports/{id}', [PosReportController::class, 'show'])->whereUuid('id')->name('pos-terminal.z-reports.show');

        Route::post('customers/quick', [PosLookupController::class, 'quickCustomer'])->name('pos-terminal.customers.quick');
        Route::post('gift-cards/lookup', [PosLookupController::class, 'giftCard'])->name('pos-terminal.gift-cards.lookup');
        Route::post('loyalty/lookup', [PosLookupController::class, 'loyalty'])->name('pos-terminal.loyalty.lookup');
    });
