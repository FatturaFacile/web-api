<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Service type of a shift.
 */
enum ServiceType: string
{
    use HasValues;

    case FIXED_GUARDING = 'fixed_guarding';
    case MOBILE_PATROL = 'mobile_patrol';
    case UNARMED_CONCIERGE = 'unarmed_concierge';
    case CONTROL_ROOM_WATCH = 'control_room_watch';
    case ALARM_STANDBY = 'alarm_standby';
}
