<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Kind of an entry of the immutable hours ledger.
 */
enum LedgerKind: string
{
    use HasValues;

    case TICKET_TIME = 'ticket_time';
    case MANUAL_DEBIT = 'manual_debit';
    case MANUAL_CREDIT = 'manual_credit';
    case TOP_UP = 'top_up';
    case REVERSAL = 'reversal';
    case ROLLOVER = 'rollover';
    case EXPIRY = 'expiry';
}
