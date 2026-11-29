<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\BiaMeasurement;

/**
 * @mixin BiaMeasurement
 */
final class MeasurementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nutrition_record_id' => $this->nutrition_record_id,
            'care_package_id' => $this->care_package_id,
            'visit_type' => $this->visit_type->value,
            'measured_at' => $this->measured_at->toIso8601String(),
            'weight_kg' => (float) $this->weight_kg,
            'height_cm' => (float) $this->height_cm,
            'waist_cm' => $this->waist_cm === null ? null : (float) $this->waist_cm,
            'hip_cm' => $this->hip_cm === null ? null : (float) $this->hip_cm,
            'neck_cm' => $this->neck_cm === null ? null : (float) $this->neck_cm,
            'arm_circumference_cm' => $this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm,
            'thigh_circumference_cm' => $this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm,
            'skinfolds' => $this->skinfolds,
            'resistance_rz_ohm' => $this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm,
            'reactance_xc_ohm' => $this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm,
            'frequency_khz' => (float) $this->frequency_khz,
            'fat_mass_kg' => $this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg,
            'fat_mass_pct' => $this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct,
            'fat_free_mass_kg' => $this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg,
            'fat_free_mass_pct' => $this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct,
            'skeletal_muscle_mass_kg' => $this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg,
            'tbw_liters' => $this->tbw_liters === null ? null : (float) $this->tbw_liters,
            'tbw_pct' => $this->tbw_pct === null ? null : (float) $this->tbw_pct,
            'ecw_liters' => $this->ecw_liters === null ? null : (float) $this->ecw_liters,
            'ecw_pct' => $this->ecw_pct === null ? null : (float) $this->ecw_pct,
            'icw_liters' => $this->icw_liters === null ? null : (float) $this->icw_liters,
            'icw_pct' => $this->icw_pct === null ? null : (float) $this->icw_pct,
            'ecw_tbw_ratio' => $this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio,
            'phase_angle_deg' => $this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg,
            'bcm_kg' => $this->bcm_kg === null ? null : (float) $this->bcm_kg,
            'bmi' => $this->bmi === null ? null : (float) $this->bmi,
            'whr' => $this->whr === null ? null : (float) $this->whr,
            'whtr' => $this->whtr === null ? null : (float) $this->whtr,
            'body_density' => $this->body_density === null ? null : (float) $this->body_density,
            'skinfold_fat_pct_jp3' => $this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3,
            'skinfold_fat_pct_jp7' => $this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7,
            'skinfold_fat_pct_dw' => $this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw,
            'bmr_mifflin_kcal' => $this->bmr_mifflin_kcal,
            'bmr_harris_benedict_kcal' => $this->bmr_harris_benedict_kcal,
            'bmr_katch_mcardle_kcal' => $this->bmr_katch_mcardle_kcal,
            'tdee_kcal' => $this->tdee_kcal,
            'phase_angle_percentile' => $this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile,
            'hydration_status' => $this->hydration_status,
            'derived' => $this->derived,
            'practitioner_notes' => $this->practitioner_notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
