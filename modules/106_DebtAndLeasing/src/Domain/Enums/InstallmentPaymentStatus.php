<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum InstallmentPaymentStatus: string
{
    use HasValues;

    case SCHEDULED = 'scheduled';
    case POSTED_TO_LEDGER = 'posted_to_ledger';
    case PAID = 'paid';
    case OVERDUE = 'overdue';
}
