<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Payment reconciliation state of an accrued fee.
 */
enum FeeStatus: string
{
    use HasValues;

    case ACCRUED = 'accrued';
    case PARTIALLY_COLLECTED = 'partially_collected';
    case LIQUIDATABLE = 'liquidatable';
    case SETTLED = 'settled';
}
