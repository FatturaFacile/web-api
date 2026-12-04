<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum LeasingAccountingMethod: string
{
    use HasValues;

    case PATRIMONIAL_IFRS16_SWISS_GAAP = 'patrimonial_ifrs16_swiss_gaap';
    case FINANCIAL_COMMITMENT_OIC12 = 'financial_commitment_oic12';
}
