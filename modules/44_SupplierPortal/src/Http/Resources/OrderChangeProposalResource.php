<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Models\OrderChangeProposalLine;
use Modules\SupplierPortal\Support\ProposalVariance;

/**
 * A change proposal with, per line, the order as it was, what the supplier proposes and the variance (quantity percent,
 * price percent, delivery days), side by side.
 *
 * @mixin OrderChangeProposal
 */
final class OrderChangeProposalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'status' => $this->status->value,
            'purchase_order' => $this->whenLoaded('purchaseOrder', fn (): array => [
                'id' => (string) $this->purchase_order_id,
                'order_number' => (string) $this->purchaseOrder?->order_number,
                'status' => (string) $this->purchaseOrder?->status,
                'currency' => (string) $this->purchaseOrder?->currency,
            ]),
            'purchase_order_id' => $this->purchase_order_id,
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn () => $this->supplier?->company_name),
            'header_note' => $this->header_note,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'original_total_net' => (string) $this->original_total_net,
            'proposed_total_net' => (string) $this->proposed_total_net,
            'total_variance_percent' => ProposalVariance::percent((string) $this->original_total_net, (string) $this->proposed_total_net),
            'decided_by' => $this->decided_by,
            'decided_at' => $this->decided_at?->toIso8601String(),
            'decision_reason' => $this->decision_reason,
            'withdrawn_at' => $this->withdrawn_at?->toIso8601String(),
            'confirmation_id' => $this->confirmation_id,
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (OrderChangeProposalLine $line): array => [
                'id' => (string) $line->id,
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'line_number' => (int) $line->line_number,
                'description' => $line->description,
                'uom' => $line->uom,
                'original' => [
                    'quantity' => (string) $line->original_quantity,
                    'unit_price' => (string) $line->original_unit_price,
                    'delivery_date' => $line->original_delivery_date?->toDateString(),
                ],
                'proposed' => [
                    'quantity' => $line->proposed_quantity !== null ? (string) $line->proposed_quantity : null,
                    'unit_price' => $line->proposed_unit_price !== null ? (string) $line->proposed_unit_price : null,
                    'delivery_date' => $line->proposed_delivery_date?->toDateString(),
                ],
                'variance' => [
                    'quantity_percent' => $line->quantity_variance_percent !== null ? (string) $line->quantity_variance_percent : null,
                    'price_percent' => $line->price_variance_percent !== null ? (string) $line->price_variance_percent : null,
                    'delivery_days' => $line->delivery_variance_days,
                ],
                'note' => $line->note,
            ])->values()->all()),
            'can_withdraw' => $this->status->isOpen(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
