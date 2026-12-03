<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Role of a member of the surgical team.
 */
enum StaffRole: string
{
    use HasValues;

    case SURGEON = 'surgeon';
    case ASSISTANT_SURGEON = 'assistant_surgeon';
    case ANESTHESIOLOGIST = 'anesthesiologist';
    case SCRUB_NURSE = 'scrub_nurse';
    case NURSE = 'nurse';
}
