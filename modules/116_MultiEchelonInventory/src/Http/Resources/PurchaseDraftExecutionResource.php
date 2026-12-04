<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\PurchaseDraftExecution;

/**
 * @mixin PurchaseDraftExecution
 */
final class PurchaseDraftExecutionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'safety_stock_calculation_id' => $this->safety_stock_calculation_id,
            'stock_item_id' => $this->stock_item_id,
            'sku' => $this->item?->sku,
            'name' => $this->item?->name,
            'warehouse_id' => $this->warehouse_id,
            'warehouse_name' => $this->warehouse?->name,
            'quantity' => $this->quantity,
            'estimated_unit_price' => $this->estimated_unit_price,
            'purchase_requisition_id' => $this->purchase_requisition_id,
            'purchase_requisition_number' => $this->purchase_requisition_number,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
