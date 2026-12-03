<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\CustomerShelfLifeRule;

/**
 * @mixin CustomerShelfLifeRule
 */
final class CustomerShelfLifeRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'customer_name' => $this->whenLoaded('customer', fn () => $this->customer->company_name ?? trim($this->customer->first_name.' '.$this->customer->last_name)),
            'sales_channel' => $this->sales_channel,
            'stock_item_id' => $this->stock_item_id,
            'stock_item_name' => $this->whenLoaded('item', fn () => $this->item?->name),
            'stock_item_category_id' => $this->stock_item_category_id,
            'stock_item_category_name' => $this->whenLoaded('category', fn () => $this->category?->name),
            'min_residual_days' => $this->min_residual_days,
            'min_residual_percent' => $this->min_residual_percent === null ? null : (float) $this->min_residual_percent,
            'enforcement_mode' => $this->enforcement_mode,
            'reference_date_type' => $this->reference_date_type,
            'priority' => $this->priority,
            'is_active' => (bool) $this->is_active,
            'notes' => $this->notes,
            'specificity_tier' => $this->tier(),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
