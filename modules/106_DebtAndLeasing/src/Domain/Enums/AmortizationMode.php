<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum AmortizationMode: string
{
    use HasValues;

    case DIRECT = 'direct';
    case INDIRECT = 'indirect';
}
