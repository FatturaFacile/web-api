<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\NutritionFoodData;
use Modules\NutritionPractice\Models\FoodReference;

/**
 * Global reference foods of the nutrition practice (Mod 270): the nutrients per 100 g the planner and the isocaloric substitutions work with. The
 * rows have no company (visible to all) and are replaced by their canonical name, so the seeder is idempotent.
 */
final class NutritionReferenceDataSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (NutritionFoodData::foods() as $name => $food) {
            FoodReference::query()->updateOrCreate(
                ['tenant_id' => null, 'name' => $name],
                [
                    'category' => $food[0],
                    'kcal_per_100g' => $food[1],
                    'proteins_per_100g' => $food[2],
                    'carbs_per_100g' => $food[3],
                    'fats_per_100g' => $food[4],
                    'fiber_per_100g' => $food[5],
                    'unit_grams' => $food[6],
                ],
            );
        }
    }
}
