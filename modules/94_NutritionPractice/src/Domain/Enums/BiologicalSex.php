<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Biological sex, used by the sex specific equations and thresholds.
 */
enum BiologicalSex: string
{
    use HasValues;

    case MALE = 'male';
    case FEMALE = 'female';
}
