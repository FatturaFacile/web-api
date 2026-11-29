<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\BillingProfile;

/**
 * @mixin BillingProfile
 */
final class BillingProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'jurisdiction' => $this->jurisdiction->value,
            'practitioner_category' => $this->practitioner_category->value,
            'cassa_rate_override' => $this->cassa_rate_override === null ? null : (float) $this->cassa_rate_override,
            'wellness_vat_rate' => $this->wellness_vat_rate === null ? null : (float) $this->wellness_vat_rate,
            'bollo_charged_to_patient' => $this->bollo_charged_to_patient,
            'sistema_ts_enabled' => $this->sistema_ts_enabled,
            'professional_register_number' => $this->professional_register_number,
            'zsr_number' => $this->zsr_number,
            'gln' => $this->gln,
            'canton' => $this->canton,
            'tax_point_value' => $this->tax_point_value === null ? null : (float) $this->tax_point_value,
        ];
    }
}
