<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Listeners;

use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Events\InvoiceMatchBlockedEvent;
use Modules\Procurement\Events\InvoiceMatchClearedEvent;
use Modules\SupplierPortal\Events\SupplierComplianceChanged;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingRecalculationRequester;

/**
 * Turns the business events that change vendor rating evidence into one de-duplicated recalculation request per supplier:
 * goods received, invoice matched (cleared or blocked) and a change of the compliance dossier. The inspection result and
 * the non-conformity reports are covered by the model observers of the same module (see the Observers directory).
 */
final readonly class RequestVendorRatingRecalculation
{
    public function __construct(private VendorRatingRecalculationRequester $requester) {}

    public function onGoodsReceived(GoodsReceivedEvent $event): void
    {
        $this->requester->forPurchaseOrder($event->tenantId, $event->purchaseOrderId);
    }

    public function onInvoiceCleared(InvoiceMatchClearedEvent $event): void
    {
        $this->requester->forPurchaseOrder($event->tenantId, $event->purchaseOrderId);
    }

    public function onInvoiceBlocked(InvoiceMatchBlockedEvent $event): void
    {
        $this->requester->forPurchaseOrder($event->tenantId, $event->purchaseOrderId);
    }

    public function onComplianceChanged(SupplierComplianceChanged $event): void
    {
        $this->requester->forSupplier($event->tenantId, $event->supplierId);
    }
}
