<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Bank covenants configurable per plan.
 */
enum CovenantCode: string
{
    use HasValues;

    case DSCR_6M = 'dscr_6m';
    case DSCR_12M = 'dscr_12m';
    case PFN_EBITDA = 'pfn_ebitda';
    case PFN_EQUITY = 'pfn_equity';
    case MIN_LIQUIDITY = 'min_liquidity';
}
