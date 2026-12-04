<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\GoodsReceiving\Contracts\NonConformanceRaiserInterface;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Policies\GoodsReceiptPolicy;
use Modules\GoodsReceiving\Services\QualityNcrRaiser;

/**
 * Mod 047 — goods receipt and incoming quality control against a purchase order: rapid PO lookup, partial receipts, delivery tolerances with buyer
 * authorisation, lot / serial / expiry capture, quarantine routing with the quality module (Mod 066), stock posting through the procurement receipt
 * and the internal goods receipt voucher (Issue #340).
 */
final class GoodsReceivingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(NonConformanceRaiserInterface::class, QualityNcrRaiser::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'goods-receiving');

        Gate::policy(GoodsReceipt::class, GoodsReceiptPolicy::class);
    }
}
