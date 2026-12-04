<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Procurement\Contracts\SupplierEligibilityGuardInterface;
use Modules\Procurement\Contracts\SupplierPaymentEligibilityInterface;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Events\InvoiceMatchClearedEvent;
use Modules\Procurement\Events\PurchaseReturnCreatedEvent;
use Modules\SupplierMaster\Console\RecalculateRatingsCommand;
use Modules\SupplierMaster\Console\SendCertificationAlertsCommand;
use Modules\SupplierMaster\Events\SupplierCertificationChanged;
use Modules\SupplierMaster\Listeners\RecalculateSupplierRating;
use Modules\SupplierMaster\Policies\SupplierMasterPolicy;
use Modules\SupplierMaster\Services\SupplierMasterGuard;
use Modules\SupplierMaster\Services\SupplierPaymentGuard;

/**
 * Mod 043 — supplier master data (Switzerland / Italy), ESG onboarding, certification vault with expiry alerts, vendor
 * rating and the purchase order gate (Issue #339). Binds the real eligibility guard into procurement.
 */
final class SupplierMasterServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(SupplierEligibilityGuardInterface::class, SupplierMasterGuard::class);
        $this->app->bind(SupplierPaymentEligibilityInterface::class, SupplierPaymentGuard::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'supplier-master');

        Gate::define('supplier-master.override', [SupplierMasterPolicy::class, 'override']);
        Gate::define('supplier-master.decide', [SupplierMasterPolicy::class, 'decide']);
        Gate::define('supplier-master.configure', [SupplierMasterPolicy::class, 'configure']);

        foreach ([GoodsReceivedEvent::class, PurchaseReturnCreatedEvent::class, InvoiceMatchClearedEvent::class, SupplierCertificationChanged::class] as $event) {
            Event::listen($event, RecalculateSupplierRating::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([SendCertificationAlertsCommand::class, RecalculateRatingsCommand::class]);
        }
    }
}
