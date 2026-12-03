<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\PurchaseOrderAmendment;
use Modules\SupplierPortal\Models\PurchaseOrderAmendmentLine;

/**
 * @mixin PurchaseOrderAmendment
 */
final class OrderAmendmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'purchase_order_id' => (string) $this->purchase_order_id,
            'order_number' => $this->whenLoaded('purchaseOrder', fn (): string => (string) $this->purchaseOrder?->order_number),
            'supplier_id' => (string) $this->supplier_id,
            'status' => (string) $this->status,
            'reason' => (string) $this->reason,
            'supplier_note' => $this->supplier_note,
            'proposed_delivery_date' => $this->proposed_delivery_date?->toDateString(),
            'price_adjustment_note' => $this->price_adjustment_note,
            'requested_at' => $this->requested_at->toIso8601String(),
            'decided_at' => $this->decided_at?->toIso8601String(),
            'decision_note' => $this->decision_note,
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (PurchaseOrderAmendmentLine $line): array => [
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'proposed_quantity' => $line->proposed_quantity === null ? null : (string) $line->proposed_quantity,
                'proposed_unit_price' => $line->proposed_unit_price === null ? null : (string) $line->proposed_unit_price,
                'proposed_delivery_date' => $line->proposed_delivery_date?->toDateString(),
                'note' => $line->note,
            ])->values()->all()),
        ];
    }
}
