<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum IpCurrency: string
{
    use HasValues;

    case CHF = 'CHF';
    case EUR = 'EUR';
    case USD = 'USD';
}
