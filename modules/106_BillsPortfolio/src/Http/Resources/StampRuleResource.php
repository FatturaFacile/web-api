<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Models\StampRule;

/**
 * @mixin StampRule
 */
final class StampRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'country' => $this->country,
            'effect_type' => $this->effect_type,
            'rate_per_mille' => (string) $this->rate_per_mille,
            'rounding_unit' => (string) $this->rounding_unit,
            'min_amount' => (string) $this->min_amount,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
            'is_active' => $this->is_active,
            'legal_reference' => $this->legal_reference,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
