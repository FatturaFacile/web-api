<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Fiscal jurisdiction of the practice.
 */
enum Jurisdiction: string
{
    use HasValues;

    case IT = 'IT';
    case CH = 'CH';
}
