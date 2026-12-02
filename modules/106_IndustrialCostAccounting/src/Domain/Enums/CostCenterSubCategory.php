<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Functional sub category of a cost center.
 */
enum CostCenterSubCategory: string
{
    use HasValues;

    case Maintenance = 'Maintenance';
    case Quality = 'Quality';
    case InternalLogistics = 'InternalLogistics';
    case Energy = 'Energy';
    case InformationTechnology = 'InformationTechnology';
    case Administration = 'Administration';
    case SalesOverhead = 'SalesOverhead';
    case Production = 'Production';
}
