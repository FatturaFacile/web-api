<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\FxCorridorEvaluator;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorRule;

/**
 * @mixin FxCorridorRule
 */
final class CorridorRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $bounds = app(FxCorridorEvaluator::class)->bounds((string) $this->reference_fx_rate, (string) $this->lower_tolerance_pct, (string) $this->upper_tolerance_pct);

        return [
            'id' => $this->id,
            'currency_price_list_id' => $this->currency_price_list_id,
            'reference_fx_rate' => $this->reference_fx_rate,
            'lower_tolerance_pct' => $this->lower_tolerance_pct,
            'upper_tolerance_pct' => $this->upper_tolerance_pct,
            'lower_bound' => $bounds['lower'],
            'upper_bound' => $bounds['upper'],
            'consecutive_breach_days_threshold' => $this->consecutive_breach_days_threshold,
            'current_breach_streak_days' => $this->current_breach_streak_days,
            'last_breach_direction' => $this->last_breach_direction?->value,
            'last_evaluated_at' => $this->last_evaluated_at?->toIso8601String(),
            'last_evaluated_rate_date' => $this->last_evaluated_rate_date?->toDateString(),
            'last_spot_rate' => $this->last_spot_rate,
            'auto_propose_recalculation' => $this->auto_propose_recalculation,
            'is_active' => $this->is_active,
        ];
    }
}
