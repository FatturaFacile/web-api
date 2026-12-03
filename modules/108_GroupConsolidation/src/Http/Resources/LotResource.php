<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * @mixin ConsInventoryProfitElimination
 */
final class LotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $names = $this->additional['names'] ?? ConsSubsidiaryNode::query()->where('perimeter_id', $this->perimeter_id)->pluck('name', 'id')->all();

        return [
            'id' => (string) $this->id,
            'kind' => $this->kind->value,
            'source' => $this->source->value,
            'seller_node_id' => (string) $this->seller_node_id,
            'buyer_node_id' => (string) $this->buyer_node_id,
            'seller_name' => $names[(string) $this->seller_node_id] ?? null,
            'buyer_name' => $names[(string) $this->buyer_node_id] ?? null,
            'item_reference' => $this->item_reference,
            'lot_reference' => $this->lot_reference,
            'original_quantity' => (string) $this->original_quantity,
            'remaining_quantity' => (string) $this->remaining_quantity,
            'unit_transfer_price' => (string) $this->unit_transfer_price,
            'remaining_value' => (string) $this->remaining_value,
            'seller_carrying_value' => $this->seller_carrying_value !== null ? (string) $this->seller_carrying_value : null,
            'seller_margin_pct' => (string) $this->seller_margin_pct,
            'useful_life_years' => $this->useful_life_years,
            'years_elapsed' => $this->years_elapsed !== null ? (string) $this->years_elapsed : null,
            'buyer_tax_rate_pct' => (string) $this->buyer_tax_rate_pct,
            'upi_amount' => (string) $this->upi_amount,
            'dta_amount' => (string) $this->dta_amount,
            'depreciation_adjustment' => (string) $this->depreciation_adjustment,
        ];
    }
}
