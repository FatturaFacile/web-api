<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Models\ResponsibilityCenter;

/**
 * @mixin ResponsibilityCenter
 */
final class CenterResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'parent_id' => $this->parent_id,
            'company_id' => $this->company_id,
            'analytical_cost_center_id' => $this->analytical_cost_center_id,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'center_type' => $this->center_type->value,
            'manager_user_id' => $this->manager_user_id,
            'manager_name' => $this->manager_name,
            'currency' => $this->currency,
            'invested_capital' => (string) $this->invested_capital,
            'internal_transfer_pricing_rule' => $this->internal_transfer_pricing_rule->value,
            'internal_markup_pct' => (string) $this->internal_markup_pct,
            'is_active' => $this->is_active,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
        ];
    }
}
