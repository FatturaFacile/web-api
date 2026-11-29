<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a patient record.
 */
enum RecordStatus: string
{
    use HasValues;

    case ACTIVE = 'active';
    case PAUSED = 'paused';
    case DISCHARGED = 'discharged';
    case ARCHIVED = 'archived';
}
