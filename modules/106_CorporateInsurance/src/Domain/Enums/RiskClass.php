<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum RiskClass: string
{
    use HasValues;

    case BlueCollar = 'BLUE_COLLAR';
    case WhiteCollar = 'WHITE_COLLAR';
}
