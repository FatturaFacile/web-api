<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * WHO classification of the body mass index.
 */
enum BmiClass: string
{
    use HasValues;

    case UNDERWEIGHT = 'underweight';
    case NORMAL = 'normal';
    case OVERWEIGHT = 'overweight';
    case OBESE_I = 'obese_i';
    case OBESE_II = 'obese_ii';
    case OBESE_III = 'obese_iii';
}
