<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Activity pool type (activity based costing).
 */
enum ActivityType: string
{
    use HasValues;

    case MachineSetup = 'MachineSetup';
    case QualityInspection = 'QualityInspection';
    case PurchaseOrderProcessing = 'PurchaseOrderProcessing';
    case PalletPicking = 'PalletPicking';
    case EngineeringChange = 'EngineeringChange';
    case Custom = 'Custom';
}
