<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Jobs\RecalculateVendorRatingJob;

/**
 * The single door through which business events ask for a vendor rating recalculation: it resolves the supplier of the
 * document and queues one de-duplicated job (see RecalculateVendorRatingJob). Nothing is computed inline, so the
 * receiving, inspection or matching transaction that raised the event is never slowed down or broken by the rating.
 */
final class VendorRatingRecalculationRequester
{
    public function forSupplier(string $tenantId, ?string $supplierId, VendorRatingTrigger $trigger = VendorRatingTrigger::Event): void
    {
        if ($supplierId === null || $supplierId === '' || $tenantId === '') {
            return;
        }

        RecalculateVendorRatingJob::dispatch($tenantId, $supplierId, $trigger->value);
    }

    /**
     * Queues a recalculation for every supplier of the company (the "recalculate all" action); returns how many were queued.
     */
    public function forAllSuppliers(string $tenantId, VendorRatingTrigger $trigger = VendorRatingTrigger::Manual): int
    {
        $queued = 0;

        Supplier::query()->where('tenant_id', $tenantId)->orderBy('id')->select('id')->chunkById(200, function ($suppliers) use ($tenantId, $trigger, &$queued): void {
            foreach ($suppliers as $supplier) {
                $this->forSupplier($tenantId, (string) $supplier->id, $trigger);
                $queued++;
            }
        });

        return $queued;
    }

    /**
     * The supplier of a purchase order (goods receipts and invoice matches carry the order, not the supplier).
     */
    public function forPurchaseOrder(string $tenantId, ?string $purchaseOrderId): void
    {
        if ($purchaseOrderId === null || $purchaseOrderId === '') {
            return;
        }

        $supplierId = PurchaseOrder::withoutGlobalScopes()->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereKey($purchaseOrderId)->value('supplier_id');

        $this->forSupplier($tenantId, $supplierId === null ? null : (string) $supplierId);
    }

    /**
     * The supplier behind a contact (a non-conformity report names the contact of the supplier).
     */
    public function forContact(string $tenantId, ?string $contactId): void
    {
        if ($contactId === null || $contactId === '') {
            return;
        }

        $supplierId = Supplier::withoutGlobalScopes()->where('tenant_id', $tenantId)->whereNull('deleted_at')->where(static fn ($query) => $query->where('contact_id', $contactId)->orWhere('id', $contactId))->value('id');

        $this->forSupplier($tenantId, $supplierId === null ? null : (string) $supplierId);
    }
}
