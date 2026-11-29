<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Application\Services\NutritionDictionary;
use Modules\NutritionPractice\Models\FoodReference;

/**
 * @mixin FoodReference
 */
final class FoodReferenceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'label' => app(NutritionDictionary::class)->foodLabel($this->name, (string) app()->getLocale()),
            'category' => $this->category->value,
            'kcal_per_100g' => (float) $this->kcal_per_100g,
            'proteins_per_100g' => (float) $this->proteins_per_100g,
            'carbs_per_100g' => (float) $this->carbs_per_100g,
            'fats_per_100g' => (float) $this->fats_per_100g,
            'fiber_per_100g' => (float) $this->fiber_per_100g,
            'unit_grams' => $this->unit_grams === null ? null : (float) $this->unit_grams,
        ];
    }
}
