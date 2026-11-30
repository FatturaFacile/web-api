<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRuleType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;

/**
 * Fee splitting engine of the surgical team. Amounts are integer cents. A doctor share is a percentage of the distributable base or a fixed tariff per
 * procedure; the base excludes the room rental and the consumable materials when the rule asks for the deduction (they stay with the clinic). The clinic
 * share is always the remainder, so the shares add up to the billed amount to the cent.
 *
 * The accrual is tied to the cash actually received: an accrued share becomes payable only for the fraction of the invoice that was collected.
 */
final class FeeSplitCalculator
{
    /**
     * @param  list<array{role: string, rule_type: string, rule_value: float, deduct_room_rental: bool, deduct_materials: bool}>  $rules  one rule per doctor role (the clinic is the remainder)
     * @return list<array{role: string, rule_type: string, rule_value: float, gross_cents: int, room_rental_deduction_cents: int, materials_deduction_cents: int, accrued_cents: int}>
     *
     * @throws ClinicException fee_split_exceeds_total
     */
    public function split(int $grossCents, int $roomRentalCents, int $materialsCents, array $rules): array
    {
        $shares = [];
        $allocated = 0;

        foreach ($rules as $rule) {
            $role = FeeRole::from($rule['role']);

            if ($role === FeeRole::CLINIC) {
                continue;
            }

            $roomDeduction = $rule['deduct_room_rental'] ? $roomRentalCents : 0;
            $materialsDeduction = $rule['deduct_materials'] ? $materialsCents : 0;
            $base = max(0, $grossCents - $roomDeduction - $materialsDeduction);

            $accrued = match (FeeRuleType::from($rule['rule_type'])) {
                FeeRuleType::PERCENTAGE => (int) round($base * $rule['rule_value'] / 100),
                FeeRuleType::FIXED => min($base, (int) round($rule['rule_value'] * 100)),
            };

            $shares[] = [
                'role' => $role->value,
                'rule_type' => $rule['rule_type'],
                'rule_value' => $rule['rule_value'],
                'gross_cents' => $grossCents,
                'room_rental_deduction_cents' => $roomDeduction,
                'materials_deduction_cents' => $materialsDeduction,
                'accrued_cents' => $accrued,
            ];
            $allocated += $accrued;
        }

        if ($allocated > $grossCents) {
            throw ClinicException::because('fee_split_exceeds_total');
        }

        $shares[] = [
            'role' => FeeRole::CLINIC->value,
            'rule_type' => FeeRuleType::PERCENTAGE->value,
            'rule_value' => $grossCents > 0 ? round(($grossCents - $allocated) * 100 / $grossCents, 2) : 0.0,
            'gross_cents' => $grossCents,
            'room_rental_deduction_cents' => 0,
            'materials_deduction_cents' => 0,
            'accrued_cents' => $grossCents - $allocated,
        ];

        return $shares;
    }

    /**
     * The part of an accrued share backed by the cash received: the collected fraction of the invoice, rounded down to the cent.
     */
    public function collectedCents(int $accruedCents, int $invoiceGrossCents, int $invoicePaidCents): int
    {
        if ($invoiceGrossCents <= 0 || $invoicePaidCents <= 0) {
            return 0;
        }

        $paid = min($invoicePaidCents, $invoiceGrossCents);

        return intdiv($accruedCents * $paid, $invoiceGrossCents);
    }

    public function status(int $accruedCents, int $collectedCents, int $settledCents): FeeStatus
    {
        if ($settledCents >= $accruedCents && $accruedCents > 0) {
            return FeeStatus::SETTLED;
        }

        if ($collectedCents <= 0) {
            return FeeStatus::ACCRUED;
        }

        return $collectedCents >= $accruedCents ? FeeStatus::LIQUIDATABLE : FeeStatus::PARTIALLY_COLLECTED;
    }

    /**
     * The amount that can be paid out now: collected and not yet settled.
     */
    public function liquidatableCents(int $collectedCents, int $settledCents): int
    {
        return max(0, $collectedCents - $settledCents);
    }
}
