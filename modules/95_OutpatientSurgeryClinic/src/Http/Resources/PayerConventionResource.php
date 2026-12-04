<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;

/**
 * @mixin ClinicPayerConvention
 */
final class PayerConventionResource extends JsonResource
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
            'payer_type' => $this->payer_type->value,
            'jurisdiction' => $this->jurisdiction->value,
            'coverage_percent' => (float) $this->coverage_percent,
            'deductible_amount' => (float) $this->deductible_amount,
            'copay_percent' => (float) $this->copay_percent,
            'ceiling_amount' => $this->ceiling_amount === null ? null : (float) $this->ceiling_amount,
            'is_active' => (bool) $this->is_active,
            'is_global' => $this->tenant_id === null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
