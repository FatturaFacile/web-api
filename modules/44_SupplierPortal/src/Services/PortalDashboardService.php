<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Enums\PurchaseOrderStatus;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\PurchaseOrderAmendment;
use Modules\SupplierPortal\Models\SupplierAsn;

/**
 * The numbers on the home page of the portal: requests waiting for a quote, orders waiting for confirmation, shipments on
 * their way, documents that expire or are missing, and the invoices by their processing and payment status.
 */
final readonly class PortalDashboardService
{
    public function __construct(private SupplierSelfService $self, private PortalComplianceService $compliance) {}

    /**
     * @return array{open_rfqs: int, orders_to_confirm: int, amendments_pending: int, asns_in_transit: int, compliance: array{expiring: int, expired: int, missing: int, pending_verification: int}, invoices: array{total: int, by_processing_status: array<string, int>, by_payment_status: array<string, int>}}
     */
    public function summary(Supplier $supplier): array
    {
        $invoices = $this->self->invoices($supplier);

        return [
            'open_rfqs' => $this->self->rfqs($supplier)->where('can_quote', true)->count(),
            'orders_to_confirm' => PurchaseOrder::query()
                ->where('supplier_id', $supplier->id)
                ->whereIn('status', [PurchaseOrderStatus::Sent->value, PurchaseOrderStatus::Approved->value])
                ->whereNotIn('id', PurchaseOrderAmendment::query()->where('status', PurchaseOrderAmendment::Pending)->select('purchase_order_id'))
                ->count(),
            'amendments_pending' => PurchaseOrderAmendment::query()->where('supplier_id', $supplier->id)->where('status', PurchaseOrderAmendment::Pending)->count(),
            'asns_in_transit' => SupplierAsn::query()->where('supplier_id', $supplier->id)->where('status', SupplierAsn::Submitted)->count(),
            'compliance' => $this->compliance->counters($supplier),
            'invoices' => [
                'total' => $invoices->count(),
                'by_processing_status' => $invoices->countBy('processing_status')->all(),
                'by_payment_status' => $invoices->countBy('payment_status')->all(),
            ],
        ];
    }
}
