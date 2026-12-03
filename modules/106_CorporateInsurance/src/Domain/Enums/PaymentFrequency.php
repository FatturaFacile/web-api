<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum PaymentFrequency: string
{
    use HasValues;

    case Annual = 'ANNUAL';
    case SemiAnnual = 'SEMI_ANNUAL';
    case Quarterly = 'QUARTERLY';
    case Monthly = 'MONTHLY';
}
