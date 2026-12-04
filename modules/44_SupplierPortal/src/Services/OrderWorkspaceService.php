<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderConfirmation;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierCatalog;
use Modules\SupplierPortal\Enums\ProposalStatus;
use Modules\SupplierPortal\Models\OrderAttachmentShare;
use Modules\SupplierPortal\Models\OrderChangeProposal;

/**
 * The order workspace of the supplier: one order with, per line, what is ordered, received, still open and still
 * announceable on a shipping notice, what the supplier confirmed or proposed, and what the supplier can do next.
 */
final readonly class OrderWorkspaceService
{
    /**
     * Order statuses in which the supplier can propose changes or announce a shipment.
     *
     * @var list<string>
     */
    public const array CollaborationStatuses = ['sent', 'confirmed', 'partially_received'];

    /**
     * Order statuses in which the supplier can confirm the order as it is.
     *
     * @var list<string>
     */
    public const array ConfirmableStatuses = ['sent'];

    public function __construct(
        private SupplierSelfService $self,
        private AsnQuantityCalculator $quantities,
        private OrderLineTrackingResolver $tracking,
    ) {}

    /**
     * The order of the supplier (404 for any other) with its workspace state.
     *
     * @return array<string, mixed>
     */
    public function workspace(Supplier $supplier, string $orderId): array
    {
        $order = $this->self->purchaseOrder($supplier, $orderId);
        $capacity = $this->quantities->forOrder($order);
        $lines = $this->self->orderLines($order);
        $partNumbers = SupplierCatalog::query()->whereIn('id', $lines->pluck('supplier_catalog_id')->filter()->all())->pluck('supplier_part_number', 'id');
        $open = $this->openProposal($order);
        $latest = OrderChangeProposal::query()->where('purchase_order_id', $order->id)->orderByDesc('created_at')->first();
        $confirmation = PurchaseOrderConfirmation::query()->where('purchase_order_id', $order->id)->orderByDesc('created_at')->first();
        $status = (string) $order->status;
        $collaborative = in_array($status, self::CollaborationStatuses, true);

        return [
            'id' => (string) $order->id,
            'order_number' => (string) $order->order_number,
            'status' => $status,
            'date' => $order->date?->toDateString(),
            'expected_delivery_date' => $order->expected_delivery_date?->toDateString(),
            'promised_delivery_date' => $order->promised_delivery_date?->toDateString(),
            'currency' => (string) $order->currency,
            'total_net' => $order->total_net,
            'total_tax' => $order->total_tax,
            'total_gross' => $order->total_gross,
            'payment_terms_code' => $order->payment_terms_code,
            'incoterms' => $order->incoterms,
            'lines' => $lines->map(fn (PurchaseOrderLine $line): array => $this->line($line, $capacity[(string) $line->id] ?? null, $partNumbers->get($line->supplier_catalog_id)))->values()->all(),
            'confirmation' => $confirmation === null ? null : [
                'confirmation_number' => (string) $confirmation->confirmation_number,
                'confirmed_at' => $confirmation->confirmed_at->toDateString(),
                'has_variance' => (bool) $confirmation->has_variance,
            ],
            'collaboration' => [
                'confirmation_state' => $open !== null ? 'change_pending' : ($order->confirmed_at !== null || $status === 'confirmed' ? 'confirmed' : 'not_confirmed'),
                'open_proposal_id' => $open?->id,
                'latest_proposal' => $latest === null ? null : [
                    'id' => (string) $latest->id,
                    'status' => $latest->status->value,
                    'decision_reason' => $latest->decision_reason,
                    'decided_at' => $latest->decided_at?->toIso8601String(),
                ],
                'can_confirm' => in_array($status, self::ConfirmableStatuses, true) && $open === null,
                'can_propose_change' => $collaborative && $open === null,
                'can_create_asn' => $collaborative,
                'attachments_count' => OrderAttachmentShare::query()->where('purchase_order_id', $order->id)->count(),
            ],
        ];
    }

    public function openProposal(PurchaseOrder $order): ?OrderChangeProposal
    {
        return OrderChangeProposal::query()->where('purchase_order_id', $order->id)->where('status', ProposalStatus::Pending->value)->first();
    }

    /**
     * @param  array{ordered: string, received: string, reserved: string, open: string, shippable: string, max_shippable: string, tolerance_percent: string}|null  $capacity
     * @return array<string, mixed>
     */
    private function line(PurchaseOrderLine $line, ?array $capacity, mixed $partNumber): array
    {
        $tracking = $this->tracking->forLine($line);

        return [
            'id' => (string) $line->id,
            'line_number' => (int) $line->line_number,
            'description' => (string) $line->description,
            'supplier_part_number' => $partNumber !== null ? (string) $partNumber : null,
            'uom' => (string) $line->uom,
            'quantity_ordered' => (string) $line->quantity_ordered,
            'quantity_cancelled' => (string) $line->quantity_cancelled,
            'quantity_received' => (string) $line->quantity_received,
            'open_quantity' => $capacity['open'] ?? '0.0000',
            'quantity_on_shipping_notices' => $capacity['reserved'] ?? '0.0000',
            'shippable_quantity' => $capacity['shippable'] ?? '0.0000',
            'max_shippable_quantity' => $capacity['max_shippable'] ?? '0.0000',
            'unit_price' => (string) $line->unit_price,
            'tax_rate' => (string) $line->tax_rate,
            'line_net_amount' => $line->line_net_amount,
            'expected_delivery_date' => $line->expected_delivery_date?->toDateString(),
            'confirmed_quantity' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null,
            'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(),
            'promised_delivery_date' => $line->promised_delivery_date?->toDateString(),
            'is_closed' => (bool) $line->is_closed,
            'lot_required' => $tracking['lot_required'],
            'expiry_required' => $tracking['expiry_required'],
        ];
    }
}
