<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\AllocationOverrideLog;

/**
 * @mixin AllocationOverrideLog
 */
final class AllocationOverrideLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $percentDelta = $this->calculated_residual_percent !== null && $this->required_residual_percent !== null
            ? round((float) $this->calculated_residual_percent - (float) $this->required_residual_percent, 2)
            : null;

        return [
            'id' => $this->id,
            'authorized_at' => $this->authorized_at->toIso8601String(),
            'sales_order_id' => $this->sales_order_id,
            'sales_order_line_id' => $this->sales_order_line_id,
            'pick_list_id' => $this->pick_list_id,
            'pick_list_number' => $this->whenLoaded('pickList', fn () => $this->pickList?->pick_list_number),
            'pick_line_id' => $this->pick_line_id,
            'stock_item_id' => $this->stock_item_id,
            'sku' => $this->whenLoaded('item', fn () => $this->item?->sku),
            'item_name' => $this->whenLoaded('item', fn () => $this->item?->name),
            'selected_lot_id' => $this->selected_lot_id,
            'selected_lot_number' => $this->whenLoaded('selectedLot', fn () => $this->selectedLot?->lot_number),
            'recommended_fefo_lot_id' => $this->recommended_fefo_lot_id,
            'recommended_lot_number' => $this->whenLoaded('recommendedLot', fn () => $this->recommendedLot?->lot_number),
            'violation_type' => $this->violation_type,
            'enforcement_mode' => $this->enforcement_mode,
            'override_reason_code' => $this->override_reason_code,
            'justification_notes' => $this->justification_notes,
            'calculated_residual_days' => $this->calculated_residual_days,
            'calculated_residual_percent' => $this->calculated_residual_percent === null ? null : (float) $this->calculated_residual_percent,
            'required_residual_days' => $this->required_residual_days,
            'required_residual_percent' => $this->required_residual_percent === null ? null : (float) $this->required_residual_percent,
            'residual_percent_delta' => $percentDelta,
            'requested_by_user_id' => $this->requested_by_user_id,
            'requested_by_name' => $this->whenLoaded('requestedBy', fn () => $this->requestedBy?->name),
            'authorized_by_user_id' => $this->authorized_by_user_id,
            'authorized_by_name' => $this->whenLoaded('authorizedBy', fn () => $this->authorizedBy?->name),
            'ip_address' => $this->ip_address,
        ];
    }
}
