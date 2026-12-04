<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Incoming quality-control state of a receipt line.
 */
enum QualityStatus: string
{
    case NotRequired = 'not_required';
    case PendingInspection = 'pending_inspection';
    case Passed = 'passed';
    case Downgraded = 'downgraded';
    case RejectedToReturn = 'rejected_to_return';
}
