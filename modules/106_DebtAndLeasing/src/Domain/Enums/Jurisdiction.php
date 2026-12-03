<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum Jurisdiction: string
{
    use HasValues;

    case IT = 'IT';
    case CH = 'CH';
}
