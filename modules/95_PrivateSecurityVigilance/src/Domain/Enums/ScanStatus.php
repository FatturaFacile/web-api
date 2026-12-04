<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Result of an NFC checkpoint scan.
 */
enum ScanStatus: string
{
    use HasValues;

    case ON_TIME = 'on_time';
    case EARLY = 'early';
    case LATE = 'late';
    case OUT_OF_SEQUENCE = 'out_of_sequence';
    case GEOFENCE_MISMATCH = 'geofence_mismatch';
    case MISSED = 'missed';
}
