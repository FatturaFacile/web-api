<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\MealPlan;

/**
 * @mixin MealPlan
 */
final class MealPlanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nutrition_record_id' => $this->nutrition_record_id,
            'title' => $this->title,
            'start_date' => $this->start_date->toDateString(),
            'end_date' => $this->end_date?->toDateString(),
            'daily_kcal_target' => $this->daily_kcal_target,
            'macros_target' => $this->macros_target,
            'hydration_target_ml' => $this->hydration_target_ml,
            'daily_water_reminder_interval_min' => $this->daily_water_reminder_interval_min,
            'published_to_app_at' => $this->published_to_app_at?->toIso8601String(),
            'app_sync_version' => $this->app_sync_version,
            'status' => $this->status->value,
            'out_of_sync' => $this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at),
            'created_at' => $this->created_at?->toIso8601String(),
            'items' => MealPlanItemResource::collection($this->whenLoaded('items')),
            'shopping_list' => $this->whenLoaded('shoppingList', fn () => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList)),
        ];
    }
}
