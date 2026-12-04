<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;

/**
 * @mixin InterBranchTransferSuggestion
 */
final class TransferSuggestionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'stock_item_id' => $this->stock_item_id,
            'sku' => $this->item?->sku,
            'name' => $this->item?->name,
            'source_warehouse_id' => $this->source_warehouse_id,
            'source_warehouse_name' => $this->sourceWarehouse?->name,
            'destination_warehouse_id' => $this->destination_warehouse_id,
            'destination_warehouse_name' => $this->destinationWarehouse?->name,
            'suggested_qty' => $this->suggested_qty,
            'source_available_qty' => $this->source_available_qty,
            'source_excess_qty' => $this->source_excess_qty,
            'destination_current_qty' => $this->destination_current_qty,
            'destination_rop' => $this->destination_rop,
            'estimated_transfer_cost' => $this->estimated_transfer_cost,
            'estimated_po_savings' => $this->estimated_po_savings,
            'status' => $this->status,
            'generated_transfer_order_id' => $this->generated_transfer_order_id,
            'generated_transfer_number' => $this->transferOrder?->transfer_number,
            'rejection_reason' => $this->rejection_reason,
            'approved_at' => $this->approved_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
