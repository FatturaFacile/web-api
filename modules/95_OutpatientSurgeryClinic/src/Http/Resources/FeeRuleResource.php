<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\FeeSplitRule;

/**
 * @mixin FeeSplitRule
 */
final class FeeRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'role' => $this->role->value,
            'tariff_code' => $this->tariff_code,
            'rule_type' => $this->rule_type->value,
            'rule_value' => (float) $this->rule_value,
            'deduct_room_rental' => (bool) $this->deduct_room_rental,
            'deduct_materials' => (bool) $this->deduct_materials,
            'is_active' => (bool) $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
