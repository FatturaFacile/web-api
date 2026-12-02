<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderConfirmation;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierConfirmationService;
use Modules\SupplierPortal\Enums\ProposalStatus;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Models\OrderChangeProposal;

/**
 * The supplier confirms an order exactly as it was sent. The confirmation is the one of the procurement module, so the
 * promised dates reach MRP and the linked sales order the same way as a confirmation entered by the buyer.
 */
final readonly class OrderConfirmationService
{
    public function __construct(
        private SupplierSelfService $self,
        private SupplierConfirmationService $confirmations,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * @param  array{confirmation_number?: ?string, notes?: ?string}  $data
     *
     * @throws OrderCollaborationException when the order is not waiting for the confirmation, or a change proposal is open
     */
    public function confirm(Supplier $supplier, string $orderId, array $data): PurchaseOrderConfirmation
    {
        $order = $this->self->purchaseOrder($supplier, $orderId);

        return DB::transaction(function () use ($supplier, $order, $data): PurchaseOrderConfirmation {
            $locked = PurchaseOrder::query()->whereKey($order->id)->lockForUpdate()->firstOrFail();
            $status = (string) $locked->status;

            if ($status === 'confirmed') {
                throw OrderCollaborationException::because('order_already_confirmed');
            }

            if (! in_array($status, OrderWorkspaceService::ConfirmableStatuses, true)) {
                throw OrderCollaborationException::because('order_not_confirmable', ['status' => $status]);
            }

            if (OrderChangeProposal::query()->where('purchase_order_id', $locked->id)->where('status', ProposalStatus::Pending->value)->exists()) {
                throw OrderCollaborationException::because('confirm_blocked_by_proposal');
            }

            $reference = isset($data['confirmation_number']) && trim((string) $data['confirmation_number']) !== '' ? trim((string) $data['confirmation_number']) : 'CONF-'.$locked->order_number;
            $confirmation = $this->confirmations->record($locked, [
                'confirmation_number' => $reference,
                'confirmed_at' => now()->toDateString(),
                'notes' => $data['notes'] ?? null,
            ]);

            $this->ledger->record('SUPPLIER_ORDER_CONFIRMED_FROM_PORTAL', $confirmation, ['supplier_id' => $supplier->id, 'purchase_order_id' => $locked->id, 'confirmation_number' => $reference]);

            return $confirmation;
        });
    }
}
