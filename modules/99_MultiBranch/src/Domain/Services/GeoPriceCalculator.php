<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Services;

use Modules\MultiBranch\Domain\Enums\SurchargeType;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\ValueObjects\ResolvedPrice;

/**
 * Unit price and transport zone surcharge of a geographic price list. A specific item price of the list wins over the base price; otherwise the base price list
 * price is adjusted by the signed regional markup / discount percentage. The surcharge is a fixed amount per line, a percentage of the line or an amount per
 * weight tier of the line.
 */
final class GeoPriceCalculator
{
    /**
     * @param  list<array{up_to_kg: float|int|string|null, amount: float|int|string}>  $weightTiers  Ascending; a null limit is the open last tier.
     *
     * @throws MultiBranchRuleViolation
     */
    public static function compute(
        ?string $priceListId,
        ?string $priceListCode,
        string $currency,
        ?float $itemOverridePrice,
        ?float $basePrice,
        float $markupPct,
        SurchargeType $surchargeType,
        float $surchargeValue,
        array $weightTiers,
        float $quantity,
        float $totalWeightKg,
    ): ResolvedPrice {
        if ($quantity <= 0) {
            throw MultiBranchRuleViolation::because('quantity_invalid');
        }

        if ($itemOverridePrice !== null) {
            $source = ResolvedPrice::SOURCE_ITEM_OVERRIDE;
            $base = $itemOverridePrice;
            $unit = $itemOverridePrice;
            $markup = 0.0;
        } elseif ($basePrice !== null) {
            $source = ResolvedPrice::SOURCE_BASE_PRICE_LIST;
            $base = $basePrice;
            $markup = $markupPct;
            $unit = round($basePrice * (1 + $markupPct / 100), 4);
        } else {
            throw MultiBranchRuleViolation::because('price_not_found');
        }

        $subtotal = round($unit * $quantity, 2);
        $surcharge = self::surcharge($surchargeType, $surchargeValue, $weightTiers, $subtotal, $totalWeightKg);

        return new ResolvedPrice($priceListId, $priceListCode, $source, $currency, round($base, 4), $markup, max(0.0, $unit), $quantity, $surcharge, $subtotal, round($subtotal + $surcharge, 2));
    }

    /**
     * @param  list<array{up_to_kg: float|int|string|null, amount: float|int|string}>  $weightTiers
     */
    public static function surcharge(SurchargeType $type, float $value, array $weightTiers, float $subtotal, float $totalWeightKg): float
    {
        return match ($type) {
            SurchargeType::Fixed => round($value, 2),
            SurchargeType::Percentage => round($subtotal * $value / 100, 2),
            SurchargeType::PerWeightTier => self::tierAmount($weightTiers, $totalWeightKg),
        };
    }

    /**
     * @param  list<array{up_to_kg: float|int|string|null, amount: float|int|string}>  $tiers
     */
    private static function tierAmount(array $tiers, float $weight): float
    {
        foreach ($tiers as $tier) {
            $limit = $tier['up_to_kg'] ?? null;

            if ($limit === null || $weight <= (float) $limit) {
                return round((float) $tier['amount'], 2);
            }
        }

        // Heavier than the last closed tier: the last tier applies.
        return $tiers === [] ? 0.0 : round((float) $tiers[array_key_last($tiers)]['amount'], 2);
    }
}
