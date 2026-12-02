<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Phase of the WHO Surgical Safety Checklist.
 */
enum ChecklistPhase: string
{
    use HasValues;

    case SIGN_IN = 'sign_in';
    case TIME_OUT = 'time_out';
    case SIGN_OUT = 'sign_out';
}
