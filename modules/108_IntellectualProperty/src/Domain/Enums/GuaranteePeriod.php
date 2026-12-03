<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum GuaranteePeriod: string
{
    use HasValues;

    case QUARTERLY = 'QUARTERLY';
    case ANNUAL = 'ANNUAL';
}
