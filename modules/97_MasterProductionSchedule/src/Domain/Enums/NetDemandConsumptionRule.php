<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * How firm customer orders consume the statistical forecast of a bucket.
 */
enum NetDemandConsumptionRule: string
{
    case MaxOfForecastOrActual = 'MaxOfForecastOrActual';
    case ForecastPlusActual = 'ForecastPlusActual';
    case BackwardForwardForecastConsumption = 'BackwardForwardForecastConsumption';

}
