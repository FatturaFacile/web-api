<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Recurrence of a patrol tour.
 */
enum PatrolRecurrence: string
{
    use HasValues;

    case DAILY = 'daily';
    case WEEKDAYS = 'weekdays';
    case WEEKENDS = 'weekends';
    case WEEKLY = 'weekly';
    case ON_DEMAND = 'on_demand';
}
