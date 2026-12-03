<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Cost center class: direct production, auxiliary service or structure overhead.
 */
enum CostCenterCategory: string
{
    use HasValues;

    case ProductionDirect = 'ProductionDirect';
    case AuxiliaryService = 'AuxiliaryService';
    case StructureOverhead = 'StructureOverhead';
}
