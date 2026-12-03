<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum DayCountConvention: string
{
    use HasValues;

    case ACT_360 = 'act_360';
    case ACT_365 = 'act_365';
    case THIRTY_E_360 = 'thirty_e_360';
}
