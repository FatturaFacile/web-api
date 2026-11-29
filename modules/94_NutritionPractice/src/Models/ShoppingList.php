<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Aggregated weekly shopping list of a meal plan; the patient app checks the items off.
 *
 * @property string $meal_plan_id
 * @property list<string>|null $pantry_exclusions
 * @property list<array<string, mixed>> $items
 * @property string $total_weight_grams
 * @property int $total_units
 * @property CarbonInterface $generated_at
 */
final class ShoppingList extends BaseEnterpriseModel
{
    protected $table = 'meal_plan_shopping_lists';

    protected function casts(): array
    {
        return [
            'pantry_exclusions' => 'array',
            'items' => 'array',
            'generated_at' => 'datetime',
            'total_weight_grams' => 'decimal:1',
        ];
    }

    /** @return BelongsTo<MealPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(MealPlan::class, 'meal_plan_id');
    }
}
