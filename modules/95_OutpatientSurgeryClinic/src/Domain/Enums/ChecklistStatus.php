<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * State of one checklist phase.
 */
enum ChecklistStatus: string
{
    use HasValues;

    case OPEN = 'open';
    case COMPLETED = 'completed';
}
