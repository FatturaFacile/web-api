<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum CounterSource: string
{
    use HasValues;

    case Manual = 'manual';
    case Mes = 'mes';
    case Iot = 'iot';
    case Api = 'api';
}
