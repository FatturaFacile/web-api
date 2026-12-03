<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum FiscalJurisdiction: string
{
    use HasValues;

    case ItEu = 'IT_EU';
    case Ch = 'CH';
}
