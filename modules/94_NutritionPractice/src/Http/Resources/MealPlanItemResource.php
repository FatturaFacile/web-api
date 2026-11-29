<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\MealPlanItem;

/**
 * @mixin MealPlanItem
 */
final class MealPlanItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'meal_plan_id' => $this->meal_plan_id,
            'food_reference_id' => $this->food_reference_id,
            'day_of_week' => $this->day_of_week,
            'meal_slot' => $this->meal_slot->value,
            'food_name' => $this->food_name,
            'food_category' => $this->food_category->value,
            'quantity_grams' => (float) $this->quantity_grams,
            'kcal' => (float) $this->kcal,
            'proteins_g' => (float) $this->proteins_g,
            'carbs_g' => (float) $this->carbs_g,
            'fats_g' => (float) $this->fats_g,
            'fiber_g' => (float) $this->fiber_g,
            'preparation_notes' => $this->preparation_notes,
            'allowed_substitutions' => $this->allowed_substitutions ?? [],
            'sort_order' => $this->sort_order,
        ];
    }
}
