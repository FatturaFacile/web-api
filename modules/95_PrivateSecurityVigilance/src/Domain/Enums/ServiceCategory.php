<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Service category of a vigilance contract.
 */
enum ServiceCategory: string
{
    use HasValues;

    case TELE_ALARM_MONITORING = 'tele_alarm_monitoring';
    case NIGHT_PATROL_ROUNDS = 'night_patrol_rounds';
    case FIXED_GUARDING = 'fixed_guarding';
    case KEYHOLDING_RAPID_RESPONSE = 'keyholding_rapid_response';
    case HYBRID_PACKAGE = 'hybrid_package';
}
