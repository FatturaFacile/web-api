<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Models\ConsExchangeRate;

/**
 * @mixin ConsExchangeRate
 */
final class RateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'node_id' => $this->node_id !== null ? (string) $this->node_id : null,
            'currency' => $this->currency,
            'rate_type' => $this->rate_type->value,
            'rate' => (string) $this->rate,
            'rate_date' => $this->rate_date?->toDateString(),
        ];
    }
}
