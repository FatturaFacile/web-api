<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Modules\FxHedgingTreasury\Domain\Enums\PoolingType;
use Modules\FxHedgingTreasury\Domain\Enums\SweepDirection;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Plans the daily sweep of a cash pool.
 *  - Zero balancing (ZBA): every participant account goes to 0.00. A positive balance moves up to the master account, a negative one is funded down.
 *  - Target balancing: every account goes to the pool target. When the participant has a floor and/or a ceiling the account is left alone while the
 *    balance stays inside the band.
 *  - Notional pooling: no cash moves; the offset is virtual (the balances stay, the pooled position is recorded for the interest).
 * The transfer is signed from the participant: positive = upstream to the master account, negative = downstream to the participant.
 */
final class CashPoolSweepCalculator
{
    /**
     * @param  list<array{participant_id: string, balance: string, floor: string|null, ceiling: string|null}>  $participants
     * @return array{transfers: list<array{participant_id: string, balance_before: string, transfer_amount: string, balance_after: string, direction: string, is_virtual: bool}>, net_to_master: string, upstream_total: string, downstream_total: string}
     */
    public function plan(PoolingType $type, string $targetBalance, array $participants): array
    {
        $transfers = [];
        $net = '0';
        $up = '0';
        $down = '0';

        foreach ($participants as $participant) {
            $balance = Dec::money($participant['balance']);
            $target = $type === PoolingType::TargetBalancing ? Dec::money($targetBalance) : '0.00';
            $amount = $this->amount($type, $balance, $target, $participant['floor'], $participant['ceiling']);

            $virtual = $type === PoolingType::NotionalPooling;
            $direction = Dec::isZero($amount) ? SweepDirection::None : ($virtual ? SweepDirection::Virtual : (Dec::isPositive($amount) ? SweepDirection::Upstream : SweepDirection::Downstream));

            $transfers[] = [
                'participant_id' => $participant['participant_id'],
                'balance_before' => $balance,
                'transfer_amount' => Dec::money($amount),
                'balance_after' => $virtual ? $balance : Dec::money(Dec::sub($balance, $amount)),
                'direction' => $direction->value,
                'is_virtual' => $virtual,
            ];

            $net = Dec::add($net, $amount);

            if (Dec::isPositive($amount)) {
                $up = Dec::add($up, $amount);
            } elseif (Dec::isNegative($amount)) {
                $down = Dec::add($down, Dec::abs($amount));
            }
        }

        return ['transfers' => $transfers, 'net_to_master' => Dec::money($net), 'upstream_total' => Dec::money($up), 'downstream_total' => Dec::money($down)];
    }

    private function amount(PoolingType $type, string $balance, string $target, ?string $floor, ?string $ceiling): string
    {
        if ($type === PoolingType::TargetBalancing && ($floor !== null || $ceiling !== null)) {
            $belowFloor = $floor !== null && Dec::cmp($balance, $floor) < 0;
            $aboveCeiling = $ceiling !== null && Dec::cmp($balance, $ceiling) > 0;

            if (! $belowFloor && ! $aboveCeiling) {
                return '0.00';
            }
        }

        return Dec::money(Dec::sub($balance, $type === PoolingType::NotionalPooling ? '0' : $target));
    }
}
