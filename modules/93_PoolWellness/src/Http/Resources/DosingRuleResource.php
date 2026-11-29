<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\ChemicalDosingRule;

/**
 * @mixin ChemicalDosingRule
 */
final class DosingRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'chemical_code' => $this->chemical_code->value,
            'product_id' => $this->product_id,
            'product_name' => $this->product_name,
            'concentration_percent' => (float) $this->concentration_percent,
            'target' => $this->target->value,
            'calculation_mode' => $this->calculation_mode->value,
            'amount_per_m3' => (float) $this->amount_per_m3,
            'per_delta' => (float) $this->per_delta,
            'unit' => $this->unit,
            'priority' => $this->priority,
            'is_active' => $this->is_active,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
