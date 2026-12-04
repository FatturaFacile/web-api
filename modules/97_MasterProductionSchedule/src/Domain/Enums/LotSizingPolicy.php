<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * How a net requirement is turned into an MPS receipt quantity.
 */
enum LotSizingPolicy: string
{
    case LotForLot = 'LotForLot';
    case FixedOrderQty = 'FixedOrderQty';
    case EconomicOrderQty = 'EconomicOrderQty_EOQ';
    case PeriodOrderQty = 'PeriodOrderQty';

}
