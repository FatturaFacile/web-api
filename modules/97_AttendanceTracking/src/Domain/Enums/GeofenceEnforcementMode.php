<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

/**
 * How the establishment handles punches recorded outside a configured geofence zone.
 */
enum GeofenceEnforcementMode: string
{
    use HasValues;

    case Disabled = 'disabled';
    case WarnOnly = 'warn_only';
    case StrictBlock = 'strict_block';
}
