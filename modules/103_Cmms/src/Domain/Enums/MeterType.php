<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum MeterType: string
{
    use HasValues;

    case OperatingHours = 'operating_hours';
    case Cycles = 'cycles';
    case Kilometers = 'kilometers';
    case Custom = 'custom';
}
