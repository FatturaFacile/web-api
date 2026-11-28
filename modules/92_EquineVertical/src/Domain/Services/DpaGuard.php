<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use DateTimeImmutable;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;

/**
 * Regulatory guard of the food chain status. A NON_DPA horse is excluded from human consumption for life: no food withdrawal applies.
 * On a DPA horse a banned molecule is refused, an essential substance (Reg. (EU) 1950/2006, 122/2013) imposes the 6 month withdrawal and
 * the passport endorsement, any other substance its meat withdrawal.
 */
final class DpaGuard
{
    /**
     * @param  array{banned_for_dpa: bool, essential_substance: bool, meat_withdrawal_days: int}  $substance
     * @return array{allowed: bool, blocked_reason_code: string|null, requires_passport_endorsement: bool, essential_withdrawal_days: int|null, meat_withdrawal_until: DateTimeImmutable|null}
     */
    public function evaluate(FoodChainStatus $status, array $substance, DateTimeImmutable $administeredAt): array
    {
        $none = ['allowed' => true, 'blocked_reason_code' => null, 'requires_passport_endorsement' => false, 'essential_withdrawal_days' => null, 'meat_withdrawal_until' => null];

        if ($status === FoodChainStatus::NON_DPA) {
            return $none;
        }

        if ($substance['banned_for_dpa']) {
            return ['allowed' => false, 'blocked_reason_code' => 'substance_banned_for_dpa'] + $none;
        }

        if ($substance['essential_substance']) {
            $days = (int) config('equine_vertical.dpa.essential_withdrawal_days');

            return ['requires_passport_endorsement' => true, 'essential_withdrawal_days' => $days, 'meat_withdrawal_until' => $administeredAt->modify('+'.$days.' days')] + $none;
        }

        $days = $substance['meat_withdrawal_days'];

        return ['meat_withdrawal_until' => $days > 0 ? $administeredAt->modify('+'.$days.' days') : null] + $none;
    }
}
