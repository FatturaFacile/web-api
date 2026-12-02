<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum Jurisdiction: string
{
    use HasValues;

    case Switzerland = 'CH';
    case Italy = 'IT';
}
