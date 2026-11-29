<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\NutritionPractice\Domain\Enums\FoodCategory;

/**
 * Food of the reference table (nutrients per 100 g); rows without tenant are the global reference used by the isocaloric substitutions.
 *
 * @property string $name
 * @property FoodCategory $category
 * @property string $kcal_per_100g
 * @property string $proteins_per_100g
 * @property string $carbs_per_100g
 * @property string $fats_per_100g
 * @property string $fiber_per_100g
 * @property string|null $unit_grams
 */
final class FoodReference extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'nutrition_food_references';

    protected function casts(): array
    {
        return [
            'category' => FoodCategory::class,
            'kcal_per_100g' => 'decimal:1',
            'proteins_per_100g' => 'decimal:1',
            'carbs_per_100g' => 'decimal:1',
            'fats_per_100g' => 'decimal:1',
            'fiber_per_100g' => 'decimal:1',
            'unit_grams' => 'decimal:1',
        ];
    }
}
