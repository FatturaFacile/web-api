<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingTaskLineAllocation;

/**
 * One routed pick stop: where, what, how many, for whom and how it went.
 *
 * @mixin PickingTaskLine
 */
final class PickingTaskLineResource extends JsonResource
{
    /** @var array<string, mixed>|null */
    private ?array $location = null;

    /**
     * The floor position of the bin of the stop, for the route map.
     *
     * @param  array<string, mixed>|null  $location
     */
    public function withLocation(?array $location): self
    {
        $this->location = $location;

        return $this;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'picking_task_id' => $this->picking_task_id,
            'picking_wave_id' => $this->picking_wave_id,
            'sales_order_id' => $this->sales_order_id,
            'sales_order_item_id' => $this->sales_order_item_id,
            'product_id' => $this->product_id,
            'stock_item_id' => $this->stock_item_id,
            'lot_id' => $this->lot_id,
            'serial_number' => $this->serial_number,
            'source_location_id' => $this->source_location_id,
            'target_cart_slot_id' => $this->target_cart_slot_id,
            'route_sequence' => $this->route_sequence,
            'step_distance_meters' => $this->step_distance_meters,
            'quantity_requested' => $this->quantity_requested,
            'quantity_picked' => $this->quantity_picked,
            'quantity_short' => $this->quantity_short,
            'short_reason' => $this->short_reason,
            'status' => $this->status,
            'picked_by_user_id' => $this->picked_by_user_id,
            'picked_at' => $this->picked_at?->toIso8601String(),
            'adjustment_reference' => $this->adjustment_reference,
            'location' => $this->location,
            'bin' => $this->whenLoaded('sourceLocation', fn (): ?array => $this->sourceLocation !== null ? ['id' => $this->sourceLocation->id, 'code' => $this->sourceLocation->code, 'barcode' => $this->sourceLocation->barcode] : null),
            'item' => $this->whenLoaded('stockItem', fn (): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name, 'barcode' => $this->stockItem->barcode_ean13 ?? $this->stockItem->barcode_custom] : null),
            'target_slot' => $this->whenLoaded('targetSlot', fn (): ?array => $this->targetSlot !== null ? ['id' => $this->targetSlot->id, 'slot_code' => $this->targetSlot->slot_code, 'barcode' => $this->targetSlot->barcode] : null),
            'allocations' => $this->whenLoaded('allocations', fn (): array => $this->allocations->map(static fn (PickingTaskLineAllocation $allocation): array => [
                'id' => $allocation->id,
                'sales_order_id' => $allocation->sales_order_id,
                'sales_order_line_id' => $allocation->sales_order_line_id,
                'picking_wave_order_id' => $allocation->picking_wave_order_id,
                'target_cart_slot_id' => $allocation->target_cart_slot_id,
                'quantity' => $allocation->quantity,
                'quantity_picked' => $allocation->quantity_picked,
            ])->all()),
        ];
    }
}
