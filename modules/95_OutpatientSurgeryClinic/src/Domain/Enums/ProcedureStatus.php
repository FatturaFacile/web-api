<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a surgical procedure (WHO checklist gated).
 */
enum ProcedureStatus: string
{
    use HasValues;

    case SCHEDULED = 'scheduled';
    case CHECKED_IN = 'checked_in';
    case SIGNED_IN = 'signed_in';
    case TIMED_OUT = 'timed_out';
    case IN_SURGERY = 'in_surgery';
    case SIGNED_OUT = 'signed_out';
    case COMPLETED = 'completed';
    case CANCELLED = 'cancelled';
}
