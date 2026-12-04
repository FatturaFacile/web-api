<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of an alarm intervention.
 */
enum AlarmOutcome: string
{
    use HasValues;

    case FALSE_ALARM_USER = 'false_alarm_user';
    case FALSE_ALARM_TECHNICAL = 'false_alarm_technical';
    case VERIFIED_BREAK_IN = 'verified_break_in';
    case ATTEMPTED_INTRUSION = 'attempted_intrusion';
    case DOOR_WINDOW_LEFT_OPEN = 'door_window_left_open';
    case POLICE_HANDED_OVER = 'police_handed_over';
    case OTHER = 'other';
}
