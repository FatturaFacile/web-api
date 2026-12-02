<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * Editable cell of the MPS matrix.
 */
enum MpsCellField: string
{
    case ConfirmedMpsReceipt = 'confirmed_mps_receipt_qty';
    case ForecastDemand = 'forecast_demand_qty';
    case Lock = 'is_manually_locked';

}
