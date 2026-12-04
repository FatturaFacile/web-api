<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum LeasingStatus: string
{
    use HasValues;

    case ACTIVE = 'active';
    case REDEEMED = 'redeemed';
    case TERMINATED = 'terminated';
    case EXPIRED = 'expired';
}
