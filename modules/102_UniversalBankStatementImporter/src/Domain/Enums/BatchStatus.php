<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of a committed import. A preview is never stored: the file is read again at commit.
 */
enum BatchStatus: string
{
    use HasValues;

    case IMPORTED = 'imported';
    case PARTIALLY_IMPORTED = 'partially_imported';
    case FAILED = 'failed';
    case RECONCILED = 'reconciled';
}
