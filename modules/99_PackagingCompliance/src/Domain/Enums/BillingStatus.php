<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Settlement status of a delivered batch of containers.
 */
enum BillingStatus: string
{
    use HasValues;

    case Open = 'OPEN';
    case PartiallyReturned = 'PARTIALLY_RETURNED';
    case FullyReturned = 'FULLY_RETURNED';
    case OverdueBilled = 'OVERDUE_BILLED';
}
