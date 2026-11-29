<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Cardiometabolic risk class.
 */
enum RiskLevel: string
{
    use HasValues;

    case LOW = 'low';
    case MODERATE = 'moderate';
    case HIGH = 'high';
}
