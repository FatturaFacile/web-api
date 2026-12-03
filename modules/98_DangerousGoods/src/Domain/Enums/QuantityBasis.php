<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum QuantityBasis: string
{
    use HasValues;

    case Kilograms = 'kg';
    case Litres = 'l';
}
