<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Vlm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\WmsVlmRequest;

/**
 * A request sent to a vertical lift module.
 *
 * @mixin WmsVlmRequest
 */
final class VlmRequestResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'vlm_device_id' => $this->vlm_device_id,
            'correlation_id' => $this->correlation_id,
            'request_type' => $this->request_type,
            'status' => $this->status,
            'tray_code' => $this->tray_code,
            'bay' => $this->bay,
            'position_code' => $this->position_code,
            'stock_item_id' => $this->stock_item_id,
            'lot_id' => $this->lot_id,
            'quantity' => $this->quantity,
            'quantity_confirmed' => $this->quantity_confirmed,
            'picking_task_id' => $this->picking_task_id,
            'picking_task_line_id' => $this->picking_task_line_id,
            'external_reference' => $this->external_reference,
            'attempts' => $this->attempts,
            'error_message' => $this->error_message,
            'dispatched_at' => $this->dispatched_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'device' => $this->whenLoaded('device', fn (): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null),
            'stock_item' => $this->whenLoaded('stockItem', fn (): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
