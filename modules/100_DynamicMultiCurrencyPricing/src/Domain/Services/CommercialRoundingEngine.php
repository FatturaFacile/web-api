<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Services;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingResult;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingSpec;

/**
 * Commercial and monetary rounding of a calculated price, on exact decimals:
 *
 * - SWISS_5_RAPPEN: the grid of 0.05 (`round(v * 20) / 20`, half up).
 * - PSYCHOLOGICAL_90 / _95 / _99: the grid of the whole amounts plus the ending (47.83 becomes 47.90 on the .90 profile and 47.95 on the .95 one).
 *   The ending needs a price of 1.00 or more; a smaller amount is rounded to the cent.
 * - HALF_UP_2_DECIMALS: the cent, half up.
 * - INDUSTRIAL_4_DECIMALS: four decimals, for components and bulk prices.
 * - CUSTOM_STEP: the multiples of the step of the profile.
 *
 * The direction of a profile moves the price to the nearest grid point (half up on a tie), always up (never undercuts the calculated
 * price, so the margin of the pegged price list is kept) or always down. A profile with tiers applies the strategy of the tier the amount
 * falls in (`from` inclusive, `to` exclusive), e.g. under 10 the cent, 10 to 100 the .90 ending and from 100 steps of 5.00.
 */
final class CommercialRoundingEngine
{
    private const array PSYCHOLOGICAL_ENDINGS = [
        'PSYCHOLOGICAL_90' => '0.90',
        'PSYCHOLOGICAL_95' => '0.95',
        'PSYCHOLOGICAL_99' => '0.99',
    ];

    /**
     * The commercial price of a calculated amount.
     */
    public function round(string $raw, RoundingSpec $spec): string
    {
        return $this->explain($raw, $spec)->rounded;
    }

    public function explain(string $raw, RoundingSpec $spec): RoundingResult
    {
        $amount = Decimal::plain($raw);
        [$strategy, $direction, $step, $places, $tierApplied] = $this->resolve($amount, $spec);

        $rounded = $this->apply($amount, $strategy, $direction, $step, $places);
        $delta = Decimal::sub($rounded, $amount, 4);
        $percent = Decimal::isPositive($amount) ? Decimal::mul(Decimal::div($delta, $amount, 8), '100', 4) : '0.0000';

        return new RoundingResult(Decimal::round($amount, 4), $rounded, $delta, $percent, $strategy->value, $tierApplied);
    }

    /**
     * Strategy, direction, step and decimals that apply to the amount: the tier it falls in, else the profile itself.
     *
     * @return array{0: RoundingStrategy, 1: RoundingDirection, 2: ?string, 3: int, 4: bool}
     */
    private function resolve(string $amount, RoundingSpec $spec): array
    {
        $magnitude = Decimal::abs($amount);

        foreach ($spec->tiers as $tier) {
            $from = $tier['from'] ?? null;
            $to = $tier['to'] ?? null;

            if (($from !== null && $from !== '' && Decimal::cmp($magnitude, (string) $from) < 0) || ($to !== null && $to !== '' && Decimal::cmp($magnitude, (string) $to) >= 0)) {
                continue;
            }

            $strategy = RoundingStrategy::tryFrom((string) ($tier['strategy'] ?? ''));

            if ($strategy === null) {
                throw FxPricingException::because('rounding_tier_invalid', ['strategy' => (string) ($tier['strategy'] ?? '')]);
            }

            return [
                $strategy,
                RoundingDirection::tryFrom((string) ($tier['direction'] ?? '')) ?? $spec->direction,
                isset($tier['step_value']) && $tier['step_value'] !== '' ? (string) $tier['step_value'] : $spec->stepValue,
                (int) ($tier['decimal_places'] ?? $spec->decimalPlaces),
                true,
            ];
        }

        return [$spec->strategy, $spec->direction, $spec->stepValue, $spec->decimalPlaces, false];
    }

    private function apply(string $amount, RoundingStrategy $strategy, RoundingDirection $direction, ?string $step, int $places): string
    {
        $negative = Decimal::isNegative($amount);
        $magnitude = Decimal::abs($amount);

        $rounded = match ($strategy) {
            RoundingStrategy::HALF_UP_2_DECIMALS => $this->snap($magnitude, '0.01', $direction, 2),
            RoundingStrategy::INDUSTRIAL_4_DECIMALS => $this->snap($magnitude, '0.0001', $direction, 4),
            RoundingStrategy::SWISS_5_RAPPEN => $this->snap($magnitude, '0.05', $direction, 2),
            RoundingStrategy::CUSTOM_STEP => $this->custom($magnitude, $step, $direction, $places),
            RoundingStrategy::PSYCHOLOGICAL_90, RoundingStrategy::PSYCHOLOGICAL_95, RoundingStrategy::PSYCHOLOGICAL_99 => $this->psychological($magnitude, self::PSYCHOLOGICAL_ENDINGS[$strategy->value], $direction),
        };

        return $negative && Decimal::isPositive($rounded) ? '-'.$rounded : $rounded;
    }

    private function custom(string $amount, ?string $step, RoundingDirection $direction, int $places): string
    {
        if ($step === null || ! Decimal::isPositive($step)) {
            throw FxPricingException::because('rounding_step_required');
        }

        $stepScale = str_contains($step, '.') ? strlen(rtrim(substr($step, (int) strrpos($step, '.') + 1), '0')) : 0;

        return $this->snap($amount, $step, $direction, max($places, $stepScale));
    }

    private function psychological(string $amount, string $ending, RoundingDirection $direction): string
    {
        // A price under 1.00 cannot carry a .90 ending: it keeps the cent grid.
        if (Decimal::cmp($amount, '1') < 0) {
            return $this->snap($amount, '0.01', $direction, 2);
        }

        $lattice = $this->snap(Decimal::sub($amount, $ending, 8), '1', $direction, 2);

        return Decimal::add($lattice, $ending, 2);
    }

    /**
     * The grid point of `$step` the (non negative) amount moves to, at `$scale` decimals.
     */
    private function snap(string $amount, string $step, RoundingDirection $direction, int $scale): string
    {
        return match ($direction) {
            RoundingDirection::UP => Decimal::ceilToStep($amount, $step, $scale),
            RoundingDirection::DOWN => Decimal::floorToStep($amount, $step, $scale),
            RoundingDirection::NEAREST => Decimal::mul(Decimal::round(Decimal::div($amount, $step, 12), 0), $step, $scale),
        };
    }
}
