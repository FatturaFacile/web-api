<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * State of the Sistema TS transmission of an invoice.
 */
enum TransmissionStatus: string
{
    use HasValues;

    case NOT_APPLICABLE = 'not_applicable';
    case PENDING = 'pending';
    case OPPOSED = 'opposed';
    case TRANSMITTED = 'transmitted';
    case REJECTED = 'rejected';
}
