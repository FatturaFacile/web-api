<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Services;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\BreachDirection;

/**
 * The FX pegging corridor: `[reference * (1 - lower / 100), reference * (1 + upper / 100)]` around the reference rate. A spot rate outside it
 * is a breach on the upper or the lower side; the evaluation counts consecutive days, resetting when the rate is back inside.
 */
final class FxCorridorEvaluator
{
    /**
     * @return array{lower: string, upper: string}
     */
    public function bounds(string $referenceRate, string $lowerTolerancePct, string $upperTolerancePct): array
    {
        return [
            'lower' => Decimal::mul($referenceRate, Decimal::sub('1', Decimal::div($lowerTolerancePct, '100', 10), 10), 6),
            'upper' => Decimal::mul($referenceRate, Decimal::add('1', Decimal::div($upperTolerancePct, '100', 10), 10), 6),
        ];
    }

    /**
     * The side of the corridor the spot rate left, null while it is inside (the bounds themselves are inside).
     */
    public function breach(string $spotRate, string $referenceRate, string $lowerTolerancePct, string $upperTolerancePct): ?BreachDirection
    {
        $bounds = $this->bounds($referenceRate, $lowerTolerancePct, $upperTolerancePct);

        return match (true) {
            Decimal::cmp($spotRate, $bounds['upper'], 6) > 0 => BreachDirection::ABOVE_UPPER,
            Decimal::cmp($spotRate, $bounds['lower'], 6) < 0 => BreachDirection::BELOW_LOWER,
            default => null,
        };
    }

    /**
     * Deviation of the spot rate from the reference in percent (4 decimals), signed.
     */
    public function deviationPercent(string $spotRate, string $referenceRate): string
    {
        if (! Decimal::isPositive($referenceRate)) {
            return '0.0000';
        }

        return Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($spotRate, $referenceRate, 10), $referenceRate, 10), '100', 8), 4);
    }

    /**
     * The streak after one more daily evaluation: one more day outside the corridor, zero when the rate is back inside.
     *
     * @return array{streak: int, direction: ?BreachDirection}
     */
    public function nextStreak(int $currentStreak, ?BreachDirection $breach): array
    {
        return $breach === null ? ['streak' => 0, 'direction' => null] : ['streak' => $currentStreak + 1, 'direction' => $breach];
    }
}
