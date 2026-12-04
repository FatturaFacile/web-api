<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\MarketRate;

/**
 * FX spot / forward point.
 *
 * @mixin MarketRate
 */
final class MarketRateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'rate_date' => $this->rate_date->toDateString(),
            'base_currency' => $this->base_currency,
            'quote_currency' => $this->quote_currency,
            'tenor_days' => $this->tenor_days,
            'rate' => $this->rate,
            'swap_points' => $this->swap_points,
            'source' => $this->source->value,
            'is_manual' => $this->is_manual,
            'tenant_id' => $this->tenant_id,
        ];
    }
}
