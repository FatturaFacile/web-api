<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Category of the weekly shopping list.
 */
enum FoodCategory: string
{
    use HasValues;

    case PRODUCE = 'produce';
    case PROTEIN_MEAT_FISH = 'protein_meat_fish';
    case DAIRY_EGGS = 'dairy_eggs';
    case GRAINS_LEGUMES = 'grains_legumes';
    case FATS_OILS = 'fats_oils';
    case BEVERAGES_OTHER = 'beverages_other';
}
