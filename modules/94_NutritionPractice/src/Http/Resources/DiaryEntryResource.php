<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\FoodDiaryEntry;

/**
 * @mixin FoodDiaryEntry
 */
final class DiaryEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nutrition_record_id' => $this->nutrition_record_id,
            'meal_plan_id' => $this->meal_plan_id,
            'logged_at' => $this->logged_at->toIso8601String(),
            'meal_slot' => $this->meal_slot->value,
            'adherence_status' => $this->adherence_status->value,
            'actual_foods' => $this->actual_foods ?? [],
            'estimated_kcal' => $this->estimated_kcal,
            'water_intake_ml' => $this->water_intake_ml,
            'hunger_level_1_5' => $this->hunger_level_1_5,
            'satiety_level_1_5' => $this->satiety_level_1_5,
            'mood_energy_tag' => $this->mood_energy_tag,
            'photo_count' => count($this->photo_storage_paths ?? []),
            'patient_comment' => $this->patient_comment,
            'practitioner_feedback' => $this->practitioner_feedback,
            'reviewed_at' => $this->reviewed_at?->toIso8601String(),
        ];
    }
}
