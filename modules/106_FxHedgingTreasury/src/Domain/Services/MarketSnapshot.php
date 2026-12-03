<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

/**
 * Market inputs of one valuation: the spot and the forward rate for the maturity (sell currency per buy currency), the discount rate of the
 * sell currency (percent p.a.), the rate that converts the sell currency into the reporting currency and whether the forward comes from
 * observable market points (BCE / BNS or a manual override) rather than from the interest-rate-parity fallback.
 */
final readonly class MarketSnapshot
{
    public function __construct(
        public string $spot,
        public string $forward,
        public string $discountRatePercent,
        public string $sellToReportingRate,
        public bool $observable,
    ) {}
}
