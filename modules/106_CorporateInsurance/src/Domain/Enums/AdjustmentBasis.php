<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum AdjustmentBasis: string
{
    use HasValues;

    case RevenueByGeo = 'REVENUE_BY_GEO';
    case PayrollByRiskClass = 'PAYROLL_BY_RISK_CLASS';
    case AverageInventoryValue = 'AVERAGE_INVENTORY_VALUE';
    case AssetValue = 'ASSET_VALUE';
}
