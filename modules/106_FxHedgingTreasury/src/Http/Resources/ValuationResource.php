<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\Valuation;

/**
 * Mark-to-market valuation.
 *
 * @mixin Valuation
 */
final class ValuationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'valuation_date' => $this->valuation_date->toDateString(),
            'spot_rate' => $this->spot_rate,
            'forward_rate' => $this->forward_rate,
            'discount_factor' => $this->discount_factor,
            'fair_value_sell_currency' => $this->fair_value_sell_currency,
            'fair_value' => $this->fair_value,
            'carrying_amount' => $this->carrying_amount,
            'hypothetical_fair_value' => $this->hypothetical_fair_value,
            'effective_portion' => $this->effective_portion,
            'ineffective_portion' => $this->ineffective_portion,
            'offset_ratio' => $this->offset_ratio === null ? null : (string) $this->offset_ratio,
            'within_corridor' => $this->within_corridor === null ? null : (bool) $this->within_corridor,
            'market_observable' => $this->market_observable,
            'hierarchy_level' => $this->hierarchy_level,
            'reporting_currency' => $this->reporting_currency,
        ];
    }
}
