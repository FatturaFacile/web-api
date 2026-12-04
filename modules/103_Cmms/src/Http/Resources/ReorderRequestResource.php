<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Cmms\Models\CmmsReorderRequest;

/**
 * @mixin CmmsReorderRequest
 */
final class ReorderRequestResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'spare_part_id' => $this->spare_part_id,
            'product_id' => $this->product_id,
            'product' => $this->whenLoaded('product', fn (): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null),
            'warehouse_id' => $this->warehouse_id,
            'quantity' => $this->quantity,
            'status' => $this->status->value,
            'trigger' => $this->trigger->value,
            'work_order_id' => $this->work_order_id,
            'purchase_requisition_id' => $this->purchase_requisition_id,
            'requested_by' => $this->requested_by,
            'decided_by' => $this->decided_by,
            'decided_at' => $this->decided_at?->toIso8601String(),
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
