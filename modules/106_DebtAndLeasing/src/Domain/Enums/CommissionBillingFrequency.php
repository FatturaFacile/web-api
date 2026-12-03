<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum CommissionBillingFrequency: string
{
    use HasValues;

    case MONTHLY = 'monthly';
    case QUARTERLY = 'quarterly';
    case SEMI_ANNUAL = 'semi_annual';
    case ANNUAL = 'annual';
}
