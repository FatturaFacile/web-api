<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum GeographicZone: string
{
    use HasValues;

    case Switzerland = 'CH';
    case Italy = 'IT';
    case Eu = 'EU';
    case UsaCanada = 'USA_CANADA';
    case RestOfWorld = 'REST_OF_WORLD';
}
