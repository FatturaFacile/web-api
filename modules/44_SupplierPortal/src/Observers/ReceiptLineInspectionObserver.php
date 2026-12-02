<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Observers;

use Illuminate\Contracts\Events\ShouldHandleEventsAfterCommit;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingRecalculationRequester;

/**
 * Incoming quality evidence: when the inspection of a goods receipt line is decided (its inspection status or its accepted,
 * rejected, released or returned quantity changes) the vendor rating of the supplier is recalculated. The creation of the
 * line is covered by the goods received event, so it is not observed here. No change is made to the procurement module.
 */
final class ReceiptLineInspectionObserver implements ShouldHandleEventsAfterCommit
{
    public function __construct(private readonly VendorRatingRecalculationRequester $requester) {}

    public function updated(PurchaseReceiptLine $line): void
    {
        if (! $line->wasChanged(['inspection_status', 'quantity_accepted', 'quantity_rejected', 'quantity_released', 'quantity_returned'])) {
            return;
        }

        $receipt = $line->receipt;

        if ($receipt !== null) {
            $this->requester->forPurchaseOrder((string) $line->tenant_id, (string) $receipt->purchase_order_id);
        }
    }
}
