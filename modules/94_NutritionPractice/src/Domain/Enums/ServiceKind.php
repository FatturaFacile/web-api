<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Italian VAT treatment of a service: healthcare (exempt, art. 10 n. 18) or wellness (taxable).
 */
enum ServiceKind: string
{
    use HasValues;

    case HEALTHCARE = 'healthcare';
    case WELLNESS = 'wellness';
}
