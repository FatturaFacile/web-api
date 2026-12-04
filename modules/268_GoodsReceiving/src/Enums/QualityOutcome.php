<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Decision on the quarantined quantity of a line.
 */
enum QualityOutcome: string
{
    case Approve = 'approve';
    case Downgrade = 'downgrade';
    case RejectReturn = 'reject_return';
}
