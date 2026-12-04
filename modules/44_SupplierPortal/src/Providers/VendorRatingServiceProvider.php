<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Providers;

use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Events\InvoiceMatchBlockedEvent;
use Modules\Procurement\Events\InvoiceMatchClearedEvent;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Quality\Models\QmsNonconformity;
use Modules\SupplierPortal\Console\GenerateVendorRatingSnapshotsCommand;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;
use Modules\SupplierPortal\Events\SupplierComplianceChanged;
use Modules\SupplierPortal\Events\VendorRatingTierChanged;
use Modules\SupplierPortal\Listeners\NotifyPurchasingOfRatingDowngrade;
use Modules\SupplierPortal\Listeners\RequestVendorRatingRecalculation;
use Modules\SupplierPortal\Models\VendorRatingProfile;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;
use Modules\SupplierPortal\Observers\ReceiptLineInspectionObserver;
use Modules\SupplierPortal\Observers\SupplierNonconformityObserver;
use Modules\SupplierPortal\Policies\VendorRatingPolicy;
use Modules\SupplierPortal\Services\VendorRating\NullSupplierComplianceStatus;

/**
 * Wiring of the automated vendor rating (ISO 9001) of the supplier portal: routes, policy, the listeners and observers that
 * request a recalculation when rating evidence changes, the tier-change alert, the daily snapshot command and its schedule.
 */
final class VendorRatingServiceProvider extends ServiceProvider
{
    public function register(): void {}

    public function boot(): void
    {
        // The qualification dossier binds the real compliance read model; without it the compliance KPI is simply left out.
        if (! $this->app->bound(SupplierComplianceStatusInterface::class)) {
            $this->app->bind(SupplierComplianceStatusInterface::class, NullSupplierComplianceStatus::class);
        }

        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/vendor_rating.php');
        });

        foreach ([VendorRatingSnapshot::class, VendorRatingProfile::class] as $model) {
            Gate::policy($model, VendorRatingPolicy::class);
        }

        // Evidence events: one queued, de-duplicated recalculation per supplier (see RecalculateVendorRatingJob).
        Event::listen(GoodsReceivedEvent::class, [RequestVendorRatingRecalculation::class, 'onGoodsReceived']);
        Event::listen(InvoiceMatchClearedEvent::class, [RequestVendorRatingRecalculation::class, 'onInvoiceCleared']);
        Event::listen(InvoiceMatchBlockedEvent::class, [RequestVendorRatingRecalculation::class, 'onInvoiceBlocked']);
        Event::listen(SupplierComplianceChanged::class, [RequestVendorRatingRecalculation::class, 'onComplianceChanged']);
        Event::listen(VendorRatingTierChanged::class, NotifyPurchasingOfRatingDowngrade::class);

        // Inspection results and supplier non-conformity reports have no domain event: observe the models, no change to the
        // procurement and quality modules.
        PurchaseReceiptLine::observe(ReceiptLineInspectionObserver::class);
        QmsNonconformity::observe(SupplierNonconformityObserver::class);

        if ($this->app->runningInConsole()) {
            $this->commands([GenerateVendorRatingSnapshotsCommand::class]);
        }

        $this->callAfterResolving(Schedule::class, function (Schedule $schedule): void {
            $schedule->command('vendor-rating:snapshot')->dailyAt('04:20')->withoutOverlapping()->onOneServer();
        });
    }
}
