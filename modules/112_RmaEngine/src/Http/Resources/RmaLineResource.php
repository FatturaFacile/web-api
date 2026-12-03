<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\RmaEngine\Models\RmaAuthorizationLine;

/**
 * @mixin RmaAuthorizationLine
 */
final class RmaLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'original_order_line_id' => $this->original_order_line_id,
            'original_invoice_line_id' => $this->original_invoice_line_id,
            'original_pos_line_id' => $this->original_pos_line_id,
            'product_id' => $this->product_id,
            'description' => $this->description,
            'supplier_id' => $this->supplier_id,
            'lot_or_serial_id' => $this->lot_or_serial_id,
            'lot_number' => $this->lot_number,
            'serial_number' => $this->serial_number,
            'requested_qty' => $this->requested_qty,
            'approved_qty' => $this->approved_qty,
            'received_qty' => $this->received_qty,
            'unit_price' => $this->unit_price,
            'tax_rate' => $this->tax_rate,
            'return_reason_code' => $this->return_reason_code->value,
            'inspection_disposition' => $this->inspection_disposition?->value,
            'financial_resolution' => $this->financial_resolution?->value,
            'restocking_fee_percent' => $this->restocking_fee_percent,
            'restocking_fee_amount' => $this->restocking_fee_amount,
            'net_refund_amount' => $this->net_refund_amount,
            'replacement_product_id' => $this->replacement_product_id,
            'inspection_notes' => $this->inspection_notes,
            'photo_attachments' => $this->photo_attachments ?? [],
            'settled_at' => $this->settled_at?->toIso8601String(),
        ];
    }
}
