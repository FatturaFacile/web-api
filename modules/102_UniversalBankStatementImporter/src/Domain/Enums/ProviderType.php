<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Kind of institution that produced the statement.
 */
enum ProviderType: string
{
    use HasValues;

    case BANK = 'bank';
    case CREDIT_CARD = 'credit_card';
    case FINTECH = 'fintech';
    case PSP = 'psp';
}
