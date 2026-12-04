<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum LoanStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case ACTIVE = 'active';
    case RENEGOTIATED = 'renegotiated';
    case EARLY_SETTLED = 'early_settled';
    case CLOSED = 'closed';
}
