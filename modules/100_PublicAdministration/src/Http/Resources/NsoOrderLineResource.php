<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PublicAdministration\Models\NsoOrderLine;

/**
 * @mixin NsoOrderLine
 */
final class NsoOrderLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'line_id' => $this->line_id,
            'position' => $this->position,
            'description' => $this->description,
            'item_name' => $this->item_name,
            'quantity' => (string) $this->quantity,
            'unit_code' => $this->unit_code,
            'unit_price' => (string) $this->unit_price,
            'line_total' => (string) $this->line_total,
            'vat_rate' => (string) $this->vat_rate,
            'aic_code' => $this->aic_code,
            'dm_code' => $this->dm_code,
            'cpv_code' => $this->cpv_code,
            'gtin' => $this->gtin,
            'supplier_item_code' => $this->supplier_item_code,
            'buyer_item_code' => $this->buyer_item_code,
            'cig' => $this->cig,
            'cup' => $this->cup,
            'product_id' => $this->product_id,
            'match_status' => $this->match_status,
            'matched_by' => $this->matched_by,
            'sales_order_item_id' => $this->sales_order_item_id,
        ];
    }
}
