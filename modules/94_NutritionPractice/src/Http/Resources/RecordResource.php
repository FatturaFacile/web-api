<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * @mixin NutritionRecord
 */
final class RecordResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'record_code' => $this->record_code,
            'customer_id' => $this->customer_id,
            'patient_user_id' => $this->patient_user_id,
            'patient_name' => $this->patient_name,
            'biological_sex' => $this->biological_sex->value,
            'birth_date' => $this->birth_date->toDateString(),
            'age' => $this->birth_date->age,
            'height_cm' => (float) $this->height_cm,
            'activity_level_pal' => (float) $this->activity_level_pal,
            'clinical_notes' => $this->clinical_notes,
            'allergies_intolerances' => $this->allergies_intolerances ?? [],
            'pathological_conditions' => $this->pathological_conditions ?? [],
            'physiological_state' => $this->physiological_state->value,
            'target_weight_kg' => $this->target_weight_kg === null ? null : (float) $this->target_weight_kg,
            'target_kcal' => $this->target_kcal,
            'macro_split_target' => $this->macro_split_target,
            'practitioner_category' => $this->practitioner_category->value,
            'professional_register_number' => $this->professional_register_number,
            'informed_consent_at' => $this->informed_consent_at?->toIso8601String(),
            'privacy_policy_version' => $this->privacy_policy_version,
            'sistema_ts_opt_out' => $this->sistema_ts_opt_out,
            'status' => $this->status->value,
            'created_at' => $this->created_at?->toIso8601String(),
            'customer' => $this->whenLoaded('customer', fn () => $this->customer === null ? null : ['id' => (string) $this->customer->id, 'name' => trim((string) ($this->customer->company_name ?: $this->customer->first_name.' '.$this->customer->last_name))]),
            'active_package' => $this->whenLoaded('activePackage', fn () => $this->activePackage === null ? null : new PackageResource($this->activePackage)),
            'latest_measurement' => $this->whenLoaded('latestMeasurement', fn () => $this->latestMeasurement === null ? null : new MeasurementResource($this->latestMeasurement)),
        ];
    }
}
