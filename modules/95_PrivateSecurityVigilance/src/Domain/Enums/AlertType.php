<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Type of an operational alert of the central operations room.
 */
enum AlertType: string
{
    use HasValues;

    case MAN_DOWN_EMERGENCY = 'man_down_emergency';
    case MISSED_PATROL_CHECKPOINT = 'missed_patrol_checkpoint';
    case OUT_OF_SEQUENCE_SCAN = 'out_of_sequence_scan';
    case ALARM_SLA_BREACH = 'alarm_sla_breach';
    case EXPIRED_GUARD_CREDENTIAL_ATTEMPT = 'expired_guard_credential_attempt';
    case CREDENTIAL_EXPIRING = 'credential_expiring';
}
