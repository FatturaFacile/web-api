<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\ShoppingList;

/**
 * @mixin ShoppingList
 */
final class ShoppingListResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'meal_plan_id' => $this->meal_plan_id,
            'pantry_exclusions' => $this->pantry_exclusions ?? [],
            'items' => $this->items,
            'total_weight_grams' => (float) $this->total_weight_grams,
            'total_units' => $this->total_units,
            'generated_at' => $this->generated_at->toIso8601String(),
        ];
    }
}
