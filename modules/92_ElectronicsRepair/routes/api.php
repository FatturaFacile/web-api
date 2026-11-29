<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ElectronicsRepair\Http\Controllers\BuybackController;
use Modules\ElectronicsRepair\Http\Controllers\DealerController;
use Modules\ElectronicsRepair\Http\Controllers\LoanerController;
use Modules\ElectronicsRepair\Http\Controllers\OverviewController;
use Modules\ElectronicsRepair\Http\Controllers\PartsController;
use Modules\ElectronicsRepair\Http\Controllers\PublicRepairController;
use Modules\ElectronicsRepair\Http\Controllers\TicketController;
use Modules\ElectronicsRepair\Http\Middleware\ResolvePublicRepair;

/*
|--------------------------------------------------------------------------
| Smartphone, PC and electronics repair shops (Mod 396 / Issue #642)
|--------------------------------------------------------------------------
*/
Route::prefix('api/v1/erepair')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:erepair'])
    ->group(function (): void {
        Route::get('dashboard/stats', [OverviewController::class, 'stats'])->name('erepair.dashboard.stats');
        Route::get('reference', [OverviewController::class, 'reference'])->name('erepair.reference');
        Route::get('lookup', [OverviewController::class, 'lookup'])->name('erepair.lookup');
        Route::post('tacs', [OverviewController::class, 'storeTac'])->name('erepair.tacs.store');
        Route::get('unclaimed', [OverviewController::class, 'unclaimed'])->name('erepair.unclaimed.index');
        Route::post('unclaimed/reminders/run', [OverviewController::class, 'runReminders'])->name('erepair.unclaimed.run');

        Route::get('board', [TicketController::class, 'board'])->name('erepair.board');
        Route::get('tickets', [TicketController::class, 'index'])->name('erepair.tickets.index');
        Route::post('tickets', [TicketController::class, 'store'])->name('erepair.tickets.store');
        Route::get('tickets/{id}', [TicketController::class, 'show'])->whereUuid('id')->name('erepair.tickets.show');
        Route::put('tickets/{id}', [TicketController::class, 'update'])->whereUuid('id')->name('erepair.tickets.update');
        Route::post('tickets/{id}/move', [TicketController::class, 'move'])->whereUuid('id')->name('erepair.tickets.move');
        Route::post('tickets/{id}/quote-updates', [TicketController::class, 'sendQuote'])->whereUuid('id')->name('erepair.tickets.quote');
        Route::post('tickets/{id}/complete', [TicketController::class, 'complete'])->whereUuid('id')->name('erepair.tickets.complete');
        Route::post('tickets/{id}/deliver', [TicketController::class, 'deliver'])->whereUuid('id')->name('erepair.tickets.deliver');
        Route::put('tickets/{id}/invoice', [TicketController::class, 'attachInvoice'])->whereUuid('id')->name('erepair.tickets.invoice');
        Route::post('tickets/{id}/credentials/reveal', [TicketController::class, 'revealCredentials'])->whereUuid('id')->name('erepair.tickets.credentials');
        Route::get('tickets/{id}/wipe-logs', [TicketController::class, 'wipeLogs'])->whereUuid('id')->name('erepair.tickets.wipe-logs');
        Route::post('tickets/{id}/loaner', [TicketController::class, 'assignLoaner'])->whereUuid('id')->name('erepair.tickets.loaner');
        Route::post('tickets/{id}/loaner/return', [TicketController::class, 'returnLoaner'])->whereUuid('id')->name('erepair.tickets.loaner-return');
        Route::get('tickets/{id}/labels', [TicketController::class, 'labels'])->whereUuid('id')->name('erepair.tickets.labels');
        Route::post('tickets/{id}/parts', [PartsController::class, 'fit'])->whereUuid('id')->name('erepair.tickets.parts');

        Route::delete('ticket-parts/{id}', [PartsController::class, 'remove'])->whereUuid('id')->name('erepair.ticket-parts.destroy');
        Route::post('ticket-parts/{id}/defective', [PartsController::class, 'flagDefective'])->whereUuid('id')->name('erepair.ticket-parts.defective');

        Route::get('parts', [PartsController::class, 'index'])->name('erepair.parts.index');
        Route::post('parts', [PartsController::class, 'store'])->name('erepair.parts.store');
        Route::put('parts/{id}', [PartsController::class, 'update'])->whereUuid('id')->name('erepair.parts.update');
        Route::post('parts/{id}/stock', [PartsController::class, 'adjustStock'])->whereUuid('id')->name('erepair.parts.stock');
        Route::get('rma-claims', [PartsController::class, 'claims'])->name('erepair.rma.index');
        Route::put('rma-claims/{id}', [PartsController::class, 'updateClaim'])->whereUuid('id')->name('erepair.rma.update');

        Route::get('loaners', [LoanerController::class, 'index'])->name('erepair.loaners.index');
        Route::post('loaners', [LoanerController::class, 'store'])->name('erepair.loaners.store');
        Route::put('loaners/{id}', [LoanerController::class, 'update'])->whereUuid('id')->name('erepair.loaners.update');
        Route::delete('loaners/{id}', [LoanerController::class, 'destroy'])->whereUuid('id')->name('erepair.loaners.destroy');

        Route::get('dealers', [DealerController::class, 'index'])->name('erepair.dealers.index');
        Route::post('dealers', [DealerController::class, 'store'])->name('erepair.dealers.store');
        Route::put('dealers/{id}', [DealerController::class, 'update'])->whereUuid('id')->name('erepair.dealers.update');
        Route::delete('dealers/{id}', [DealerController::class, 'destroy'])->whereUuid('id')->name('erepair.dealers.destroy');
        Route::post('dealers/{id}/orders', [DealerController::class, 'submit'])->whereUuid('id')->name('erepair.dealers.orders.store');
        Route::get('dealer-orders', [DealerController::class, 'orders'])->name('erepair.dealer-orders.index');
        Route::put('dealer-orders/{id}/status', [DealerController::class, 'setStatus'])->whereUuid('id')->name('erepair.dealer-orders.status');
        Route::get('dealer-billing', [DealerController::class, 'billing'])->name('erepair.dealer-billing');
        Route::post('dealer-billing/close', [DealerController::class, 'markBilled'])->name('erepair.dealer-billing.close');

        Route::get('buybacks', [BuybackController::class, 'index'])->name('erepair.buybacks.index');
        Route::post('buybacks', [BuybackController::class, 'store'])->name('erepair.buybacks.store');
        Route::get('buybacks/{id}/deed', [BuybackController::class, 'deed'])->whereUuid('id')->name('erepair.buybacks.deed');
    });

// Public customer pages: no sign-in, the unguessable token of the ticket / quote selects the company, throttled by IP.
Route::prefix('api/v1/erepair/public')
    ->middleware(['api', 'locale', 'throttle:'.config('erepair.public_throttle', '30,1')])
    ->group(function (): void {
        Route::get('tickets/{token}', [PublicRepairController::class, 'ticket'])->middleware(ResolvePublicRepair::class.':ticket')->name('erepair.public.ticket');

        Route::middleware(ResolvePublicRepair::class.':quote')->group(function (): void {
            Route::get('quotes/{token}', [PublicRepairController::class, 'quote'])->name('erepair.public.quote');
            Route::get('quotes/{token}/photo', [PublicRepairController::class, 'photo'])->name('erepair.public.quote.photo');
            Route::post('quotes/{token}/approve', [PublicRepairController::class, 'approve'])->name('erepair.public.quote.approve');
            Route::post('quotes/{token}/reject', [PublicRepairController::class, 'reject'])->name('erepair.public.quote.reject');
        });
    });
