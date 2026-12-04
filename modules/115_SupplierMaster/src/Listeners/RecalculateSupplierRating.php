<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Listeners;

use Illuminate\Support\Facades\Log;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Events\InvoiceMatchClearedEvent;
use Modules\Procurement\Events\PurchaseReturnCreatedEvent;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Events\SupplierCertificationChanged;
use Modules\SupplierMaster\Services\VendorRatingService;
use Throwable;

/**
 * Event-driven rating: a goods receipt, a vendor return, a cleared invoice match or a certification change snapshots the
 * rating of the supplier again. A failure here never undoes the business document that raised the event.
 */
final readonly class RecalculateSupplierRating
{
    public function __construct(private VendorRatingService $ratings) {}

    public function handle(GoodsReceivedEvent|PurchaseReturnCreatedEvent|InvoiceMatchClearedEvent|SupplierCertificationChanged $event): void
    {
        try {
            [$supplierId, $trigger] = match (true) {
                $event instanceof SupplierCertificationChanged => [$event->supplierId, $event->reason],
                $event instanceof PurchaseReturnCreatedEvent => [$event->supplierId, 'vendor_return'],
                $event instanceof GoodsReceivedEvent => [PurchaseOrder::query()->whereKey($event->purchaseOrderId)->value('supplier_id'), 'goods_receipt'],
                default => [$event->purchaseOrderId === null ? null : PurchaseOrder::query()->whereKey($event->purchaseOrderId)->value('supplier_id'), 'invoice_matched'],
            };

            if ($supplierId === null) {
                return;
            }

            $supplier = Supplier::query()->find($supplierId);

            if ($supplier !== null) {
                $this->ratings->recalculate($supplier, $trigger);
            }
        } catch (Throwable $exception) {
            Log::warning('Supplier rating not recalculated.', ['reason' => $exception->getMessage()]);
        }
    }
}
