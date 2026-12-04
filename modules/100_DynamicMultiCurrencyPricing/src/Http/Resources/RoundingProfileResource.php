<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;

/**
 * @mixin RoundingProfile
 */
final class RoundingProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'name_key' => $this->name_key,
            'currency_code' => $this->currency_code,
            'strategy' => $this->strategy->value,
            'direction' => $this->direction->value,
            'step_value' => $this->step_value,
            'decimal_places' => $this->decimal_places,
            'price_tiers' => $this->price_tiers ?? [],
            'is_default' => $this->is_default,
            'is_active' => $this->is_active,
            'is_global' => $this->isGlobal(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
