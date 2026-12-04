<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Line field a regex rule is matched against (`any` joins all of them).
 */
enum MatchField: string
{
    use HasValues;

    case DESCRIPTION = 'description';
    case REFERENCE = 'reference';
    case COUNTERPARTY_NAME = 'counterparty_name';
    case COUNTERPARTY_IBAN = 'counterparty_iban';
    case ANY = 'any';
}
