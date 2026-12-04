<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;

/**
 * @mixin FxCorridorBreachProposal
 */
final class BreachProposalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'currency_price_list_id' => $this->currency_price_list_id,
            'fx_corridor_rule_id' => $this->fx_corridor_rule_id,
            'detected_spot_rate' => $this->detected_spot_rate,
            'reference_rate' => $this->reference_rate,
            'deviation_pct' => $this->deviation_pct,
            'breach_days' => $this->breach_days,
            'status' => $this->status->value,
            'proposed_new_fx_rate' => $this->proposed_new_fx_rate,
            'reviewed_by_user_id' => $this->reviewed_by_user_id,
            'reviewed_at' => $this->reviewed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'price_list' => $this->whenLoaded('priceList', fn () => [
                'id' => (string) $this->priceList->id,
                'code' => $this->priceList->code,
                'name' => $this->priceList->name,
                'base_currency' => $this->priceList->base_currency->value,
                'target_currency' => $this->priceList->target_currency->value,
            ]),
        ];
    }
}
