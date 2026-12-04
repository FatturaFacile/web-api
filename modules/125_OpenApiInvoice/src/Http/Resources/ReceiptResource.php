<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;
use Modules\OpenApiInvoice\Models\OaiReceipt;

/**
 * @mixin OaiReceipt
 */
final class ReceiptResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'kind' => ReceiptKind::from($this->kind)->segment(),
            'remote_id' => $this->remote_id,
            'fiscal_id' => $this->fiscal_id,
            'type' => $this->type,
            'status' => $this->status,
            'document_number' => $this->document_number,
            'document_date' => $this->document_date?->toIso8601String(),
            'total_amount' => $this->total_amount,
            'parent_receipt_id' => $this->parent_receipt_id,
            'store_id' => $this->store_id,
            'cr_id' => $this->cr_id,
            'cashier_id' => $this->cashier_id,
            'is_voidable' => $this->is_voidable,
            'is_returnable' => $this->is_returnable,
            'items' => $this->items ?? [],
            'error_code' => $this->error_code,
            'error_message' => $this->error_message,
            'queued_window_notice_at' => $this->queued_window_notice_at?->toIso8601String(),
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
