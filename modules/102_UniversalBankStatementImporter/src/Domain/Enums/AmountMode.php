<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * How the direction of a tabular movement is expressed.
 */
enum AmountMode: string
{
    use HasValues;

    /** One amount column; the sign tells the direction. */
    case SINGLE_SIGNED = 'single_signed';
    /** One debit and one credit column. */
    case SEPARATE_DEBIT_CREDIT = 'separate_debit_credit';
    /** An unsigned amount column plus a column with CR/DR or +/- markers. */
    case SIGN_COLUMN = 'sign_column';
}
