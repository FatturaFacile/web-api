<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\RmaEngine\Application\Adapters\AccrualRevenueReversalGateway;
use Modules\RmaEngine\Application\Adapters\FiscalRetailPosReturnGateway;
use Modules\RmaEngine\Application\Adapters\InvoicingCreditNoteGateway;
use Modules\RmaEngine\Application\Adapters\LocalReturnLabelGateway;
use Modules\RmaEngine\Application\Adapters\LoyaltyCardStoreCreditGateway;
use Modules\RmaEngine\Application\Adapters\SalesOrderReplacementGateway;
use Modules\RmaEngine\Application\Adapters\StockReturnInventoryGateway;
use Modules\RmaEngine\Application\Adapters\TreasuryRefundPaymentGateway;
use Modules\RmaEngine\Application\Contracts\CreditNoteGateway;
use Modules\RmaEngine\Application\Contracts\PosReturnGateway;
use Modules\RmaEngine\Application\Contracts\RefundPaymentGateway;
use Modules\RmaEngine\Application\Contracts\ReplacementOrderGateway;
use Modules\RmaEngine\Application\Contracts\ReturnInventoryGateway;
use Modules\RmaEngine\Application\Contracts\ReturnLabelGateway;
use Modules\RmaEngine\Application\Contracts\RevenueReversalGateway;
use Modules\RmaEngine\Application\Contracts\StoreCreditGateway;
use Modules\RmaEngine\Events\RmaRefundSettled;
use Modules\RmaEngine\Listeners\ReverseCommissionsOnRmaRefund;
use Modules\RmaEngine\Listeners\ReverseLoyaltyPointsOnRmaRefund;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Policies\RmaPolicy;

/**
 * Mod 089 — enterprise RMA, returns and replacements engine (Issue #277): return authorizations with a strict lifecycle, return labels, dock
 * receipt and inspection with stock dispositions, financial settlement (TD04 / Gutschrift / POS return receipt, replacement order, store credit),
 * proportional commission and loyalty clawbacks and return rate analytics. Every cross-module effect goes through a port so the adapters can be
 * swapped by the modules that own the capability.
 */
final class RmaEngineServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(ReturnLabelGateway::class, LocalReturnLabelGateway::class);
        $this->app->singleton(ReturnInventoryGateway::class, StockReturnInventoryGateway::class);
        $this->app->singleton(CreditNoteGateway::class, InvoicingCreditNoteGateway::class);
        $this->app->singleton(PosReturnGateway::class, FiscalRetailPosReturnGateway::class);
        $this->app->singleton(RefundPaymentGateway::class, TreasuryRefundPaymentGateway::class);
        $this->app->singleton(ReplacementOrderGateway::class, SalesOrderReplacementGateway::class);
        $this->app->singleton(StoreCreditGateway::class, LoyaltyCardStoreCreditGateway::class);
        $this->app->singleton(RevenueReversalGateway::class, AccrualRevenueReversalGateway::class);
    }

    public function boot(): void
    {
        Gate::policy(RmaAuthorization::class, RmaPolicy::class);
        Event::listen(RmaRefundSettled::class, [ReverseCommissionsOnRmaRefund::class, 'handle']);
        Event::listen(RmaRefundSettled::class, [ReverseLoyaltyPointsOnRmaRefund::class, 'handle']);

        $this->app->booted(fn () => $this->loadRoutesFrom(__DIR__.'/../../routes/api.php'));
    }
}
