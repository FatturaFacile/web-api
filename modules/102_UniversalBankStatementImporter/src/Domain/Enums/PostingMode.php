<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Where a normalized line goes after the import.
 */
enum PostingMode: string
{
    use HasValues;

    /** Handed to the bank reconciliation engine (Mod 012) against the open items. */
    case RECONCILIATION_QUEUE = 'reconciliation_queue';
    /** Booked straight to a ledger account. */
    case DIRECT_GL = 'direct_gl';
    case IGNORED = 'ignored';
}
