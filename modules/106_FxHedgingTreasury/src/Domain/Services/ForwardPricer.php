<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Mark-to-market of FX forwards, swaps and zero-cost collars with the discounted forward method:
 *  - forward: N x (F - K) x DF, where F is the market forward for the maturity and K the contract strike;
 *  - swap: the far leg as a forward plus the near leg (opposite sign) while the near value date lies ahead;
 *  - collar: the intrinsic value of the cap and the floor, N x (max(F - cap, 0) - max(floor - F, 0)) x DF (time value is not valued).
 * DF = 1 / (1 + r x days / 365) with r the money-market rate of the sell currency. All results are exact decimal strings.
 */
final class ForwardPricer
{
    public function value(DerivativeTerms $terms, MarketSnapshot $market, CarbonImmutable $valuationDate): DerivativeValuation
    {
        $days = max(0, (int) $valuationDate->startOfDay()->diffInDays($terms->maturityDate->startOfDay(), false));
        $discount = $this->discountFactor($market->discountRatePercent, $days);

        $inceptionForward = $terms->spotAtInception !== null ? Dec::add($terms->spotAtInception, $terms->swapPoints) : $terms->strike;

        $fairValue = match ($terms->instrument) {
            InstrumentType::FxForwardOutright => Dec::mul(Dec::mul($terms->notional, Dec::sub($market->forward, $terms->strike)), $discount),
            InstrumentType::FxSwap => $this->swapValue($terms, $market, $valuationDate, $discount),
            InstrumentType::FxOptionCollar => $this->collarValue($terms, $market->forward, $discount),
        };

        $hypothetical = match ($terms->instrument) {
            InstrumentType::FxOptionCollar => $fairValue,
            default => Dec::mul(Dec::mul($terms->notional, Dec::sub($market->forward, $inceptionForward)), $discount),
        };

        return new DerivativeValuation(
            fairValueSellCurrency: Dec::round($fairValue, Dec::MONEY),
            fairValueReporting: Dec::round(Dec::mul($fairValue, $market->sellToReportingRate), Dec::MONEY),
            hypotheticalFairValueReporting: Dec::round(Dec::mul($hypothetical, $market->sellToReportingRate), Dec::MONEY),
            discountFactor: Dec::round($discount, 8),
            forwardRate: $market->forward,
            spotRate: $market->spot,
            daysToMaturity: $days,
            observable: $market->observable,
        );
    }

    public function discountFactor(string $ratePercent, int $days): string
    {
        $growth = Dec::add('1', Dec::div(Dec::mul(Dec::div($ratePercent, '100'), (string) $days), '365'));

        return Dec::div('1', $growth);
    }

    private function swapValue(DerivativeTerms $terms, MarketSnapshot $market, CarbonImmutable $valuationDate, string $discount): string
    {
        $far = Dec::mul(Dec::mul($terms->notional, Dec::sub($market->forward, $terms->strike)), $discount);

        if ($terms->spotAtInception === null || ! $valuationDate->startOfDay()->lessThan($terms->valueDate->startOfDay())) {
            return $far;
        }

        $near = Dec::mul($terms->notional, Dec::sub($market->spot, $terms->spotAtInception));

        return Dec::sub($far, $near);
    }

    private function collarValue(DerivativeTerms $terms, string $forward, string $discount): string
    {
        $upper = $terms->optionCap !== null && Dec::cmp($forward, $terms->optionCap) > 0 ? Dec::sub($forward, $terms->optionCap) : '0';
        $lower = $terms->optionFloor !== null && Dec::cmp($terms->optionFloor, $forward) > 0 ? Dec::sub($terms->optionFloor, $forward) : '0';

        return Dec::mul(Dec::mul($terms->notional, Dec::sub($upper, $lower)), $discount);
    }
}
