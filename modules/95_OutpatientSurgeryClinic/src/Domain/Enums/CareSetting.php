<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Ambulatory (outpatient) or stationary (inpatient) episode.
 */
enum CareSetting: string
{
    use HasValues;

    case AMBULATORY = 'ambulatory';
    case STATIONARY = 'stationary';
}
