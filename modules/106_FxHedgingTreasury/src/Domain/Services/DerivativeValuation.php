<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

/**
 * Result of the valuation of a derivative: fair value in the sell currency and in the reporting currency, the fair value of the hypothetical
 * derivative (the perfect hedge of the hedged item, used to split the effective from the ineffective portion) and the discount factor.
 */
final readonly class DerivativeValuation
{
    public function __construct(
        public string $fairValueSellCurrency,
        public string $fairValueReporting,
        public string $hypotheticalFairValueReporting,
        public string $discountFactor,
        public string $forwardRate,
        public string $spotRate,
        public int $daysToMaturity,
        public bool $observable,
    ) {}
}
