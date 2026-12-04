<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\FiscalRetail\Http\Controllers\CashMovementController;
use Modules\FiscalRetail\Http\Controllers\CommercialDocumentController;
use Modules\FiscalRetail\Http\Controllers\CorrispettiviController;
use Modules\FiscalRetail\Http\Controllers\GiftCardController;
use Modules\FiscalRetail\Http\Controllers\OmnichannelController;
use Modules\FiscalRetail\Http\Controllers\PosInvoiceController;
use Modules\FiscalRetail\Http\Controllers\PromotionController;
use Modules\FiscalRetail\Http\Controllers\ReturnController;
use Modules\FiscalRetail\Http\Controllers\SessionReportController;
use Modules\FiscalRetail\Http\Controllers\SyncController;
use Modules\FiscalRetail\Http\Controllers\TerminalController;
use Modules\FiscalRetail\Http\Controllers\TicketController;

Route::prefix('api/v1/fiscal-retail')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:fiscal_retail'])
    ->group(function (): void {
        Route::get('commercial-documents', [CommercialDocumentController::class, 'index'])->name('fiscal-retail.documents.index');
        Route::post('commercial-documents', [CommercialDocumentController::class, 'store'])->name('fiscal-retail.documents.store');
        Route::get('commercial-documents/{id}', [CommercialDocumentController::class, 'show'])->name('fiscal-retail.documents.show');
        Route::post('commercial-documents/{id}/retransmit', [CommercialDocumentController::class, 'retransmit'])->whereUuid('id')->name('fiscal-retail.documents.retransmit');
        Route::post('commercial-documents/{id}/void', [CommercialDocumentController::class, 'void'])->name('fiscal-retail.documents.void');
        Route::post('commercial-documents/{id}/return', [CommercialDocumentController::class, 'return'])->name('fiscal-retail.documents.return');

        Route::get('corrispettivi/daily/{date}', [CorrispettiviController::class, 'daily'])->name('fiscal-retail.corrispettivi.daily');
        Route::post('corrispettivi/daily/{date}/close', [CorrispettiviController::class, 'close'])->name('fiscal-retail.corrispettivi.close');
        Route::prefix('pos')->whereUuid('id')->group(function (): void {
            Route::get('promotions', [PromotionController::class, 'index'])->name('fiscal-retail.pos.promotions.index');
            Route::post('promotions', [PromotionController::class, 'store'])->name('fiscal-retail.pos.promotions.store');
            Route::post('promotions/preview', [PromotionController::class, 'preview'])->name('fiscal-retail.pos.promotions.preview');
            Route::get('promotions/{id}', [PromotionController::class, 'show'])->name('fiscal-retail.pos.promotions.show');
            Route::put('promotions/{id}', [PromotionController::class, 'update'])->name('fiscal-retail.pos.promotions.update');
            Route::delete('promotions/{id}', [PromotionController::class, 'destroy'])->name('fiscal-retail.pos.promotions.destroy');

            Route::post('tickets', [TicketController::class, 'store'])->name('fiscal-retail.pos.tickets.store');
            Route::get('tickets/{id}', [TicketController::class, 'show'])->name('fiscal-retail.pos.tickets.show');

            Route::get('sessions/{id}/cash-movements', [CashMovementController::class, 'index'])->name('fiscal-retail.pos.cash-movements.index');
            Route::post('sessions/{id}/cash-movements', [CashMovementController::class, 'store'])->name('fiscal-retail.pos.cash-movements.store');
            Route::get('sessions/{id}/x-report', [SessionReportController::class, 'x'])->name('fiscal-retail.pos.x-report');
            Route::get('sessions/{id}/z-report', [SessionReportController::class, 'z'])->name('fiscal-retail.pos.z-report');
            Route::get('z-reports', [SessionReportController::class, 'index'])->name('fiscal-retail.pos.z-reports.index');

            Route::post('sales/{id}/returns', [ReturnController::class, 'store'])->name('fiscal-retail.pos.returns.store');
            Route::post('sales/{id}/refund', [ReturnController::class, 'refundSale'])->name('fiscal-retail.pos.sales.refund');
            Route::get('returns', [ReturnController::class, 'index'])->name('fiscal-retail.pos.returns.index');
            Route::get('returns/{id}', [ReturnController::class, 'show'])->name('fiscal-retail.pos.returns.show');

            Route::get('terminals', [TerminalController::class, 'index'])->name('fiscal-retail.pos.terminals.index');
            Route::post('terminals', [TerminalController::class, 'store'])->name('fiscal-retail.pos.terminals.store');
            Route::get('terminals/{id}', [TerminalController::class, 'show'])->name('fiscal-retail.pos.terminals.show');
            Route::put('terminals/{id}', [TerminalController::class, 'update'])->name('fiscal-retail.pos.terminals.update');
            Route::delete('terminals/{id}', [TerminalController::class, 'destroy'])->name('fiscal-retail.pos.terminals.destroy');

            Route::post('sync/sales', [SyncController::class, 'sales'])->name('fiscal-retail.pos.sync.sales');
            Route::get('sync/conflicts', [SyncController::class, 'conflicts'])->name('fiscal-retail.pos.sync.conflicts');
            Route::post('sync/conflicts/{id}/resolve', [SyncController::class, 'resolve'])->name('fiscal-retail.pos.sync.conflicts.resolve');

            Route::get('gift-cards', [GiftCardController::class, 'index'])->name('fiscal-retail.pos.gift-cards.index');
            Route::post('gift-cards', [GiftCardController::class, 'store'])->name('fiscal-retail.pos.gift-cards.store');
            Route::get('gift-cards/lookup/{code}', [GiftCardController::class, 'lookup'])->name('fiscal-retail.pos.gift-cards.lookup');
            Route::post('gift-cards/{id}/cancel', [GiftCardController::class, 'cancel'])->name('fiscal-retail.pos.gift-cards.cancel');

            Route::post('sales/{id}/invoice', [PosInvoiceController::class, 'store'])->name('fiscal-retail.pos.sales.invoice');
        });

        Route::get('corrispettivi/register', [CorrispettiviController::class, 'register'])->name('fiscal-retail.corrispettivi.register');

        Route::prefix('omnichannel')->group(function (): void {
            Route::get('catalog', [OmnichannelController::class, 'catalog'])->name('fiscal-retail.omnichannel.catalog');
            Route::get('stock', [OmnichannelController::class, 'stock'])->name('fiscal-retail.omnichannel.stock');
            Route::get('overview', [OmnichannelController::class, 'overview'])->name('fiscal-retail.omnichannel.overview');
            Route::get('events', [OmnichannelController::class, 'events'])->name('fiscal-retail.omnichannel.events');
            Route::post('reservations', [OmnichannelController::class, 'reserve'])->name('fiscal-retail.omnichannel.reservations.store');
            Route::post('reservations/{reference}/commit', [OmnichannelController::class, 'commit'])->name('fiscal-retail.omnichannel.reservations.commit');
            Route::post('reservations/{reference}/release', [OmnichannelController::class, 'release'])->name('fiscal-retail.omnichannel.reservations.release');
        });
    });
