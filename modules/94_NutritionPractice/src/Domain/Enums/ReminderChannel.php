<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Channel of the follow-up reminders.
 */
enum ReminderChannel: string
{
    use HasValues;

    case WHATSAPP = 'whatsapp';
    case EMAIL = 'email';
    case BOTH = 'both';
}
