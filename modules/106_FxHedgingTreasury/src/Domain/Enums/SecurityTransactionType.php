<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Movement of the securities ledger.
 */
enum SecurityTransactionType: string
{
    use HasValues;

    case Buy = 'buy';
    case Sell = 'sell';
    case CouponReceipt = 'coupon_receipt';
    case MaturityRedemption = 'maturity_redemption';
    case YearEndValuation = 'year_end_valuation';
}
