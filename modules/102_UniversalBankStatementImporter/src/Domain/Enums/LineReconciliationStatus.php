<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Reconciliation state of an imported line.
 */
enum LineReconciliationStatus: string
{
    use HasValues;

    case PENDING = 'pending';
    case AUTO_MATCHED = 'auto_matched';
    case MANUALLY_MATCHED = 'manually_matched';
    case POSTED_DIRECT = 'posted_direct';
    case IGNORED = 'ignored';
}
