<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum MortgageRank: string
{
    use HasValues;

    case NONE = 'none';
    case FIRST_RANK = 'first_rank';
    case SECOND_RANK = 'second_rank';
}
