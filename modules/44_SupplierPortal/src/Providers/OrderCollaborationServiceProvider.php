<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\OrderAttachmentShare;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Policies\OrderCollaborationPolicy;
use Modules\SupplierPortal\Policies\SupplierPortalPolicy;
use Modules\SupplierPortal\Services\AsnReceivingBridge;

/**
 * Wiring of the order collaboration of the supplier portal: change proposals, shipping notices (ASN) and the technical
 * files shared with the suppliers. Registers the routes, the policies and the goods receipt listener that makes a
 * shipping notice follow what the warehouse receives.
 */
final class OrderCollaborationServiceProvider extends ServiceProvider
{
    public function register(): void {}

    public function boot(): void
    {
        $this->loadViewsFrom(__DIR__.'/../../resources/views/order-collaboration', 'order-collaboration');

        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/order-collaboration.php');
        });

        Gate::policy(OrderChangeProposal::class, OrderCollaborationPolicy::class);
        Gate::policy(Asn::class, SupplierPortalPolicy::class);
        Gate::policy(OrderAttachmentShare::class, SupplierPortalPolicy::class);

        Event::listen(GoodsReceivedEvent::class, [AsnReceivingBridge::class, 'handle']);
    }
}
