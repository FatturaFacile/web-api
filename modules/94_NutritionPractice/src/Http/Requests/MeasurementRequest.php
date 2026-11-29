<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NutritionPractice\Domain\Enums\VisitType;
use Modules\NutritionPractice\Http\Requests\Concerns\NutritionRules;

/**
 * Record (or preview) an anthropometric and BIA visit. Everything except the weight is optional: the engine derives what it can.
 */
final class MeasurementRequest extends FormRequest
{
    use NutritionRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'care_package_id' => ['nullable', 'uuid', $this->inTenant('nutrition_care_packages')],
            'visit_type' => ['nullable', Rule::enum(VisitType::class)],
            'measured_at' => ['nullable', 'date'],
            'next_visit_date' => ['nullable', 'date'],
            'weight_kg' => ['required', 'numeric', 'min:20', 'max:500'],
            'height_cm' => ['nullable', 'numeric', 'min:40', 'max:250'],
            'waist_cm' => ['nullable', 'numeric', 'min:30', 'max:300'],
            'hip_cm' => ['nullable', 'numeric', 'min:30', 'max:300'],
            'neck_cm' => ['nullable', 'numeric', 'min:15', 'max:80'],
            'arm_circumference_cm' => ['nullable', 'numeric', 'min:10', 'max:100'],
            'thigh_circumference_cm' => ['nullable', 'numeric', 'min:20', 'max:150'],
            'skinfolds' => ['nullable', 'array'],
            'skinfolds.triceps' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.biceps' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.subscapular' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.suprailiac' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.abdominal' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.thigh' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.calf' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.chest' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'skinfolds.midaxillary' => ['nullable', 'numeric', 'min:1', 'max:80'],
            'resistance_rz_ohm' => ['nullable', 'numeric', 'min:50', 'max:1500'],
            'reactance_xc_ohm' => ['nullable', 'numeric', 'min:1', 'max:300'],
            'frequency_khz' => ['nullable', 'numeric', 'min:1', 'max:1000'],
            'fat_mass_kg' => ['nullable', 'numeric', 'min:0', 'max:400'],
            'fat_mass_pct' => ['nullable', 'numeric', 'min:0', 'max:80'],
            'fat_free_mass_kg' => ['nullable', 'numeric', 'min:0', 'max:400'],
            'fat_free_mass_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'skeletal_muscle_mass_kg' => ['nullable', 'numeric', 'min:0', 'max:200'],
            'tbw_liters' => ['nullable', 'numeric', 'min:0', 'max:200'],
            'tbw_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'ecw_liters' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'ecw_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'icw_liters' => ['nullable', 'numeric', 'min:0', 'max:150'],
            'icw_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'ecw_tbw_ratio' => ['nullable', 'numeric', 'min:0.1', 'max:1'],
            'phase_angle_deg' => ['nullable', 'numeric', 'min:1', 'max:20'],
            'bcm_kg' => ['nullable', 'numeric', 'min:0', 'max:200'],
            'practitioner_notes' => ['nullable', 'string', 'max:10000'],
        ];
    }
}
