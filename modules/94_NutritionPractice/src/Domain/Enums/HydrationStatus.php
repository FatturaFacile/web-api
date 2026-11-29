<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Hydration balance read from the ECW/TBW ratio.
 */
enum HydrationStatus: string
{
    use HasValues;

    case LOW = 'low';
    case BALANCED = 'balanced';
    case BORDERLINE = 'borderline';
    case EXCESS = 'excess';
}
