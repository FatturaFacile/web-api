<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Splits the cumulative fair value of a derivative into its effective and ineffective portion with the "lesser of" rule against the hypothetical
 * derivative (the perfect hedge of the hedged item): the effective portion is the smaller of the two absolute changes, with the sign of both,
 * and zero when they move in opposite directions. A speculative derivative has no effective portion. The dollar-offset ratio
 * (|derivative| / |hypothetical derivative|) is returned as documentation of the 80-125% corridor.
 */
final class HedgeEffectivenessCalculator
{
    /**
     * @return array{effective: string, ineffective: string, offset_ratio: string|null, within_corridor: bool|null}
     */
    public function split(HedgePurpose $purpose, string $cumulativeFairValue, string $cumulativeHypothetical): array
    {
        if ($purpose === HedgePurpose::SpeculativeNonHedge) {
            return ['effective' => Dec::money('0'), 'ineffective' => Dec::money($cumulativeFairValue), 'offset_ratio' => null, 'within_corridor' => null];
        }

        $effective = '0';
        $sameDirection = (Dec::isPositive($cumulativeFairValue) && Dec::isPositive($cumulativeHypothetical))
            || (Dec::isNegative($cumulativeFairValue) && Dec::isNegative($cumulativeHypothetical));

        if ($sameDirection) {
            $effective = Dec::cmp(Dec::abs($cumulativeFairValue), Dec::abs($cumulativeHypothetical)) <= 0 ? $cumulativeFairValue : $cumulativeHypothetical;
        }

        $ratio = null;
        $within = null;

        if (! Dec::isZero($cumulativeHypothetical)) {
            $ratio = Dec::round(Dec::mul(Dec::div(Dec::abs($cumulativeFairValue), Dec::abs($cumulativeHypothetical)), '100'), 2);
            $low = (string) config('fx_hedging.effectiveness.low', '80');
            $high = (string) config('fx_hedging.effectiveness.high', '125');
            $within = $sameDirection && Dec::cmp($ratio, $low) >= 0 && Dec::cmp($ratio, $high) <= 0;
        }

        return [
            'effective' => Dec::money($effective),
            'ineffective' => Dec::money(Dec::sub($cumulativeFairValue, $effective)),
            'offset_ratio' => $ratio,
            'within_corridor' => $within,
        ];
    }
}
