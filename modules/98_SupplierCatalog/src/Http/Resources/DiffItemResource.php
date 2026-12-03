<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\PriceDiffItem;

/**
 * @mixin PriceDiffItem
 */
final class DiffItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'report_id' => $this->report_id,
            'external_item_id' => $this->external_item_id,
            'supplier_id' => $this->supplier_id,
            'supplier_sku' => $this->supplier_sku,
            'manufacturer_code' => $this->manufacturer_code,
            'ean_gtin' => $this->ean_gtin,
            'description' => $this->description,
            'currency' => $this->currency,
            'old_list_price' => $this->old_list_price,
            'new_list_price' => $this->new_list_price,
            'old_net_price' => $this->old_net_price,
            'new_net_price' => $this->new_net_price,
            'delta_percent' => $this->delta_percent,
            'exceeds_threshold' => $this->exceeds_threshold,
            'is_promoted_product' => $this->is_promoted_product,
            'promoted_product_id' => $this->promoted_product_id,
            'product_cost_price' => $this->product_cost_price,
            'product_sale_price' => $this->product_sale_price,
            'current_margin_percent' => $this->is_promoted_product ? $this->currentMarginPercent() : null,
            'projected_margin_percent' => $this->is_promoted_product ? $this->projectedMarginPercent() : null,
            'impacted_quotes_count' => $this->impacted_quotes_count,
            'impacted_boms_count' => $this->impacted_boms_count,
            'recalculated_at' => $this->recalculated_at?->toIso8601String(),
        ];
    }
}
