<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Type of alarm received by the control room.
 */
enum AlarmType: string
{
    use HasValues;

    case INTRUSION = 'intrusion';
    case PANIC_HOLD_UP = 'panic_hold_up';
    case FIRE_SMOKE = 'fire_smoke';
    case TECHNICAL_FAULT = 'technical_fault';
    case MAN_DOWN = 'man_down';
    case TAMPER = 'tamper';
}
