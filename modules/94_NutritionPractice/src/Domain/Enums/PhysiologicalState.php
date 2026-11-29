<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Physiological state of the patient (energy and nutrient needs change).
 */
enum PhysiologicalState: string
{
    use HasValues;

    case STANDARD = 'standard';
    case PREGNANCY_TRIMESTER_1 = 'pregnancy_trimester_1';
    case PREGNANCY_TRIMESTER_2 = 'pregnancy_trimester_2';
    case PREGNANCY_TRIMESTER_3 = 'pregnancy_trimester_3';
    case LACTATION = 'lactation';
    case ATHLETE = 'athlete';
}
