<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Asset class of a securities holding.
 */
enum AssetClass: string
{
    use HasValues;

    case TimeDeposit = 'time_deposit';
    case GovernmentBond = 'government_bond';
    case CorporateBond = 'corporate_bond';
    case MoneyMarketFund = 'money_market_fund';
    case Equity = 'equity';
}
