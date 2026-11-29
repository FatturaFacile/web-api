<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Meal slot of the day.
 */
enum MealSlot: string
{
    use HasValues;

    case BREAKFAST = 'breakfast';
    case MORNING_SNACK = 'morning_snack';
    case LUNCH = 'lunch';
    case AFTERNOON_SNACK = 'afternoon_snack';
    case DINNER = 'dinner';
    case PRE_WORKOUT = 'pre_workout';
    case POST_WORKOUT = 'post_workout';
    case EVENING_SNACK = 'evening_snack';
}
