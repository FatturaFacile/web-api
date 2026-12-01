<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Availability of a guard.
 */
enum AvailabilityStatus: string
{
    use HasValues;

    case AVAILABLE = 'available';
    case ON_DUTY = 'on_duty';
    case OFF_DUTY = 'off_duty';
    case ON_LEAVE = 'on_leave';
}
