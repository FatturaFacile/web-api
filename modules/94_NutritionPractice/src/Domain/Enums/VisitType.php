<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Kind of visit.
 */
enum VisitType: string
{
    use HasValues;

    case INITIAL = 'initial';
    case FOLLOW_UP = 'follow_up';
}
