<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * Statement file formats the engine reads. `xlsx` covers every spreadsheet container (xlsx, xls, ods).
 */
enum FileFormat: string
{
    use HasValues;

    case MT940 = 'mt940';
    case MT942 = 'mt942';
    case BAI2 = 'bai2';
    case OFX = 'ofx';
    case QIF = 'qif';
    case CSV = 'csv';
    case XLSX = 'xlsx';

    public function isTabular(): bool
    {
        return $this === self::CSV || $this === self::XLSX;
    }
}
