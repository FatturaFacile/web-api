<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum GuaranteePurpose: string
{
    use HasValues;

    case PUBLIC_TENDER_DEPOSIT = 'public_tender_deposit';
    case PERFORMANCE_BOND = 'performance_bond';
    case LEASE_DEPOSIT = 'lease_deposit';
    case CUSTOMS_GUARANTEE = 'customs_guarantee';
    case ADVANCE_PAYMENT_BOND = 'advance_payment_bond';
}
