<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * State of a seat change: a change asked in the customer portal waits for approval.
 */
enum SeatEventStatus: string
{
    use HasValues;

    case PENDING_APPROVAL = 'pending_approval';
    case APPLIED = 'applied';
    case REJECTED = 'rejected';
}
