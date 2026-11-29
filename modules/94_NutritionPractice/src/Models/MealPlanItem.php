<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NutritionPractice\Domain\Enums\FoodCategory;
use Modules\NutritionPractice\Domain\Enums\MealSlot;

/**
 * Food of a meal slot of a day of the week, with its nutrients and the allowed isocaloric substitutions.
 *
 * @property string $meal_plan_id
 * @property string|null $food_reference_id
 * @property int $day_of_week
 * @property MealSlot $meal_slot
 * @property string $food_name
 * @property FoodCategory $food_category
 * @property string $quantity_grams
 * @property string $kcal
 * @property string $proteins_g
 * @property string $carbs_g
 * @property string $fats_g
 * @property string $fiber_g
 * @property string|null $preparation_notes
 * @property list<array<string, mixed>>|null $allowed_substitutions
 * @property int $sort_order
 */
final class MealPlanItem extends BaseEnterpriseModel
{
    protected $table = 'meal_plan_items';

    protected function casts(): array
    {
        return [
            'meal_slot' => MealSlot::class,
            'food_category' => FoodCategory::class,
            'allowed_substitutions' => 'array',
            'quantity_grams' => 'decimal:1',
            'kcal' => 'decimal:1',
            'proteins_g' => 'decimal:1',
            'carbs_g' => 'decimal:1',
            'fats_g' => 'decimal:1',
            'fiber_g' => 'decimal:1',
        ];
    }

    /** @return BelongsTo<MealPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(MealPlan::class, 'meal_plan_id');
    }
}
