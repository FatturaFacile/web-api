<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum IpType: string
{
    use HasValues;

    case PATENT = 'PATENT';
    case UTILITY_MODEL = 'UTILITY_MODEL';
    case INDUSTRIAL_DESIGN = 'INDUSTRIAL_DESIGN';
    case TRADEMARK = 'TRADEMARK';
    case DOMAIN_NAME = 'DOMAIN_NAME';
    case TRADE_SECRET_KNOWHOW = 'TRADE_SECRET_KNOWHOW';
    case COPYRIGHT_SOFTWARE = 'COPYRIGHT_SOFTWARE';
}
