<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Valuation standard: Swiss BAB / Swiss GAAP FER or Italian OIC 13.
 */
enum AccountingStandard: string
{
    use HasValues;

    case CH_BAB_FER = 'CH_BAB_FER';
    case IT_OIC13 = 'IT_OIC13';
}
