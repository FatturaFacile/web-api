<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Accounting designation of a derivative (OIC 32 / Swiss GAAP FER 27).
 */
enum HedgePurpose: string
{
    use HasValues;

    case CashFlowHedge = 'cash_flow_hedge';
    case FairValueHedge = 'fair_value_hedge';
    case SpeculativeNonHedge = 'speculative_non_hedge';
}
