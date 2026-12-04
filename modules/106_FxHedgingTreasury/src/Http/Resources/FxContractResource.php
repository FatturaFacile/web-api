<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;

/**
 * FX derivative contract.
 *
 * @mixin FxHedgingDerivativeContract
 */
final class FxContractResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'company_id' => $this->company_id,
            'contract_code' => $this->contract_code,
            'bank_counterparty_id' => $this->bank_counterparty_id,
            'bank_counterparty_name' => $this->bank_counterparty_name,
            'instrument_type' => $this->instrument_type->value,
            'hedge_purpose' => $this->hedge_purpose->value,
            'buy_currency' => $this->buy_currency,
            'sell_currency' => $this->sell_currency,
            'notional_amount' => $this->notional_amount,
            'forward_strike_rate' => $this->forward_strike_rate,
            'spot_rate_at_inception' => $this->spot_rate_at_inception === null ? null : (string) $this->spot_rate_at_inception,
            'swap_points' => $this->swap_points,
            'option_cap_rate' => $this->option_cap_rate === null ? null : (string) $this->option_cap_rate,
            'option_floor_rate' => $this->option_floor_rate === null ? null : (string) $this->option_floor_rate,
            'trade_date' => $this->trade_date->toDateString(),
            'value_date' => $this->value_date->toDateString(),
            'maturity_date' => $this->maturity_date->toDateString(),
            'status' => $this->status->value,
            'jurisdiction' => $this->jurisdiction,
            'reporting_currency' => $this->reporting_currency,
            'hedged_item_description' => $this->hedged_item_description,
            'hedge_documentation' => $this->hedge_documentation,
            'allocated_notional' => $this->allocated_notional,
            'settled_notional' => $this->settled_notional,
            'mark_to_market_fair_value' => $this->mark_to_market_fair_value,
            'carrying_amount' => $this->carrying_amount,
            'last_mtm_valuation_date' => $this->last_mtm_valuation_date?->toDateString(),
            'effective_portion_mtm' => $this->effective_portion_mtm,
            'ineffective_portion_mtm' => $this->ineffective_portion_mtm,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
            'allocated_percentage' => (float) $this->notional_amount > 0 ? round((float) $this->allocated_notional / (float) $this->notional_amount * 100, 2) : 0.0,
            'remaining_notional' => number_format((float) $this->notional_amount - (float) $this->settled_notional, 2, '.', ''),
        ];
    }
}
