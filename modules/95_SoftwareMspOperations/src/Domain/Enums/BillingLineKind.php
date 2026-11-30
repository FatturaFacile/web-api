<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Kind of a line staged for the customer invoice.
 */
enum BillingLineKind: string
{
    use HasValues;

    case SEAT_RECURRING = 'seat_recurring';
    case PRORATA_ADJUSTMENT = 'prorata_adjustment';
    case SLA_CREDIT = 'sla_credit';
    case HOURS_PACK = 'hours_pack';
    case HOURS_OVERAGE = 'hours_overage';
}
