<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum TrafficLight: string
{
    use HasValues;

    case Green = 'green';
    case Amber = 'amber';
    case Red = 'red';
}
