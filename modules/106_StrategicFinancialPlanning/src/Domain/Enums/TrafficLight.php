<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Traffic light of a covenant or statutory early warning check.
 */
enum TrafficLight: string
{
    use HasValues;

    case GREEN = 'green';
    case AMBER = 'amber';
    case RED = 'red';
}
