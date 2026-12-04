<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Services;

use Carbon\CarbonInterface;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\ValueObjects\DemurrageTerms;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;

/**
 * Chooses the terms of a custody. Order of precedence (the most specific rule wins, the newest valid_from breaks a tie):
 * 1. the counterparty and the container type, 2. the counterparty and any type, 3. the default tier of the counterparty kind for the container type,
 * 4. the default tier of the counterparty kind for any type, 5. the defaults of the container type itself.
 */
final class DemurrageRuleResolver
{
    public const string SOURCE_CUSTOMER_TYPE = 'counterparty_type_rule';

    public const string SOURCE_CUSTOMER_ANY = 'counterparty_rule';

    public const string SOURCE_TIER_TYPE = 'tier_type_rule';

    public const string SOURCE_TIER_ANY = 'tier_rule';

    public const string SOURCE_TYPE_DEFAULT = 'container_type_default';

    /**
     * @param  iterable<RtiDemurrageRule>  $rules
     */
    public function resolve(iterable $rules, RtiContainerType $type, CounterpartyType $counterpartyType, ?string $counterpartyId, CarbonInterface $on): DemurrageTerms
    {
        $best = null;
        $bestRank = PHP_INT_MAX;
        $day = $on->toDateString();

        foreach ($rules as $rule) {
            if (! $rule->is_active || $rule->counterparty_type !== $counterpartyType) {
                continue;
            }

            if ($rule->valid_from !== null && $rule->valid_from->toDateString() > $day) {
                continue;
            }

            if ($rule->valid_to !== null && $rule->valid_to->toDateString() < $day) {
                continue;
            }

            $rank = $this->rank($rule, (string) $type->getKey(), $counterpartyId);

            if ($rank === null) {
                continue;
            }

            if ($rank < $bestRank || ($rank === $bestRank && $this->newer($rule, $best))) {
                $best = $rule;
                $bestRank = $rank;
            }
        }

        if ($best === null) {
            return new DemurrageTerms(
                freeDays: $type->default_free_days,
                dailyRate: $type->default_daily_demurrage_rate,
                graceDays: 0,
                buyoutThresholdDays: null,
                replacementPrice: $type->replacement_value,
                currency: $type->currency,
                source: self::SOURCE_TYPE_DEFAULT,
            );
        }

        return new DemurrageTerms(
            freeDays: $best->free_days,
            dailyRate: $best->daily_demurrage_rate,
            graceDays: $best->grace_period_days,
            buyoutThresholdDays: $best->buyout_threshold_days,
            replacementPrice: $best->replacement_unit_price ?? $type->replacement_value,
            currency: $best->currency !== '' ? $best->currency : $type->currency,
            source: [1 => self::SOURCE_CUSTOMER_TYPE, 2 => self::SOURCE_CUSTOMER_ANY, 3 => self::SOURCE_TIER_TYPE, 4 => self::SOURCE_TIER_ANY][$bestRank],
        );
    }

    private function rank(RtiDemurrageRule $rule, string $typeId, ?string $counterpartyId): ?int
    {
        $typeSpecific = $rule->rti_container_type_id !== null;

        if ($typeSpecific && $rule->rti_container_type_id !== $typeId) {
            return null;
        }

        if ($rule->counterparty_id !== null) {
            if ($counterpartyId === null || $rule->counterparty_id !== $counterpartyId) {
                return null;
            }

            return $typeSpecific ? 1 : 2;
        }

        return $typeSpecific ? 3 : 4;
    }

    private function newer(RtiDemurrageRule $candidate, ?RtiDemurrageRule $current): bool
    {
        if ($current === null) {
            return true;
        }

        return ($candidate->valid_from?->toDateString() ?? '') > ($current->valid_from?->toDateString() ?? '');
    }
}
