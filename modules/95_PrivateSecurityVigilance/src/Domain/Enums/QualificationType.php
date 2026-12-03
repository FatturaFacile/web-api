<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Qualification of a security guard.
 */
enum QualificationType: string
{
    use HasValues;

    case ARMED_GPG = 'armed_gpg';
    case UNARMED_SECURITY = 'unarmed_security';
    case PATROL_DRIVER = 'patrol_driver';
    case CONTROL_ROOM_OPERATOR = 'control_room_operator';
}
