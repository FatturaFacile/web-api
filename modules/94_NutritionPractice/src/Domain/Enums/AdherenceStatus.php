<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * How the patient followed the planned meal.
 */
enum AdherenceStatus: string
{
    use HasValues;

    case FOLLOWED = 'followed';
    case SUBSTITUTED = 'substituted';
    case OFF_PLAN = 'off_plan';
    case SKIPPED = 'skipped';
}
