<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum ScheduleOwnerType: string
{
    use HasValues;

    case LOAN = 'loan';
    case LEASING = 'leasing';
}
