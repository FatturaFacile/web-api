<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Result of the opening + movements = closing check.
 */
enum BalanceStatus: string
{
    use HasValues;

    case VERIFIED = 'verified';
    case MISMATCH = 'mismatch';
    /** The file carries no opening or no closing balance (OFX, partial CSV exports). */
    case NOT_VERIFIABLE = 'not_verifiable';
}
