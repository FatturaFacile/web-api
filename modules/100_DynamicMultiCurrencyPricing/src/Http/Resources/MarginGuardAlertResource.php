<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DynamicMultiCurrencyPricing\Models\MarginGuardAlert;

/**
 * @mixin MarginGuardAlert
 */
final class MarginGuardAlertResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'document_type' => $this->document_type->value,
            'document_id' => $this->document_id,
            'document_line_id' => $this->document_line_id,
            'product_id' => $this->product_id,
            'currency_code' => $this->currency_code,
            'selling_unit_price' => $this->selling_unit_price,
            'purchase_cost_original' => $this->purchase_cost_original,
            'purchase_currency_code' => $this->purchase_currency_code,
            'spot_fx_rate_used' => $this->spot_fx_rate_used,
            'converted_purchase_cost' => $this->converted_purchase_cost,
            'calculated_margin_pct' => $this->calculated_margin_pct,
            'required_min_margin_pct' => $this->required_min_margin_pct,
            'status' => $this->status->value,
            'resolved_by_user_id' => $this->resolved_by_user_id,
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'override_reason' => $this->override_reason,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
