<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Party of the fee split.
 */
enum FeeRole: string
{
    use HasValues;

    case LEAD_SURGEON = 'lead_surgeon';
    case ASSISTANT_SURGEON = 'assistant_surgeon';
    case ANESTHESIOLOGIST = 'anesthesiologist';
    case CLINIC = 'clinic';
}
