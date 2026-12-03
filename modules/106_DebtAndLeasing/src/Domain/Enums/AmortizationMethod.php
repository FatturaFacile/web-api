<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum AmortizationMethod: string
{
    use HasValues;

    case FRENCH_CONSTANT_INSTALLMENT = 'french_constant_installment';
    case ITALIAN_CONSTANT_PRINCIPAL = 'italian_constant_principal';
    case SWISS_DIRECT_INDIRECT = 'swiss_direct_indirect';
}
