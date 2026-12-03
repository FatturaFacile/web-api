<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

/**
 * @mixin SeparateVatActivityArt36
 */
final class VatActivityResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'activity_code' => $this->activity_code,
            'ateco_code' => $this->ateco_code,
            'description' => $this->description,
            'regime_type' => $this->regime_type->value,
            'pro_rata_deduction_pct' => $this->pro_rata_deduction_pct,
            'is_main_activity' => $this->is_main_activity,
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
