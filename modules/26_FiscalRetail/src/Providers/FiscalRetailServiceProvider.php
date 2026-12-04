<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Providers;

use App\Models\PosSale;
use App\Models\PosSession;
use App\Models\PosTerminal;
use App\Models\StockMovement;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\FiscalRetail\Contracts\ChannelEvent;
use Modules\FiscalRetail\Events\PosSaleCompleted;
use Modules\FiscalRetail\Events\SessionClosed;
use Modules\FiscalRetail\Events\StockUpdated;
use Modules\FiscalRetail\Listeners\RecordChannelEvent;
use Modules\FiscalRetail\Models\RetailCashMovement;
use Modules\FiscalRetail\Models\RetailChannelEvent;
use Modules\FiscalRetail\Models\RetailGiftCard;
use Modules\FiscalRetail\Models\RetailPromotion;
use Modules\FiscalRetail\Models\RetailReturn;
use Modules\FiscalRetail\Models\RetailSessionReport;
use Modules\FiscalRetail\Models\RetailStockReservation;
use Modules\FiscalRetail\Models\RetailSyncConflict;
use Modules\FiscalRetail\Policies\RetailPolicy;
use Modules\FiscalRetail\Services\ChannelEventPublisher;
use Modules\FiscalRetail\Services\CorrispettiviGatewayManager;
use Throwable;

final class FiscalRetailServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(CorrispettiviGatewayManager::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            PosSale::class, PosTerminal::class, RetailPromotion::class, RetailCashMovement::class, RetailReturn::class, RetailSessionReport::class,
            RetailGiftCard::class, RetailStockReservation::class, RetailChannelEvent::class, RetailSyncConflict::class,
        ] as $model) {
            Gate::policy($model, RetailPolicy::class);
        }

        Event::listen(ChannelEvent::class, [RecordChannelEvent::class, 'handle']);

        $this->publishChannelEvents();
    }

    /**
     * Every path that registers a sale, closes a session or moves stock (the till, the sales API, the shops) tells the
     * channels through the same hooks. A failing feed never blocks the sale or the closure itself.
     */
    private function publishChannelEvents(): void
    {
        PosSale::created(fn (PosSale $sale) => $this->safely(fn (): bool => $this->publish(new PosSaleCompleted(
            (string) $sale->tenant_id,
            (string) $sale->id,
            (string) $sale->pos_session_id,
            (string) $sale->receipt_number,
            number_format((float) $sale->total_gross, 2, '.', ''),
            (string) ($sale->channel ?? 'pos'),
        ))));

        PosSession::saved(function (PosSession $session): void {
            if ($session->wasChanged('status') && $session->status === 'closed') {
                $this->safely(fn (): bool => $this->publish(new SessionClosed(
                    (string) $session->tenant_id,
                    (string) $session->id,
                    (string) $session->pos_terminal_id,
                    number_format((float) $session->total_sales, 2, '.', ''),
                    $session->cash_difference !== null ? number_format((float) $session->cash_difference, 2, '.', '') : null,
                )));
            }
        });

        StockMovement::created(fn (StockMovement $movement) => $this->safely(fn (): bool => $this->publish(new StockUpdated(
            (string) $movement->tenant_id,
            (string) $movement->product_id,
            $movement->warehouse_id !== null ? (string) $movement->warehouse_id : null,
        ))));
    }

    private function publish(ChannelEvent $event): bool
    {
        // Rows without a company (global data) belong to no channel feed.
        if ($event->tenantId() === '') {
            return false;
        }

        $this->app->make(ChannelEventPublisher::class)->publish($event);

        return true;
    }

    /**
     * @param  callable(): bool  $callback
     */
    private function safely(callable $callback): void
    {
        try {
            $callback();
        } catch (Throwable $e) {
            report($e);
        }
    }
}
