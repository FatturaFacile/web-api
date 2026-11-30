<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Modules\SoftwareMspOperations\Domain\Enums\PenaltyType;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;

/**
 * Service credit owed for the breached SLA targets of a period. Each breach is compensated according to the tier it belongs to (a percentage of the
 * monthly fee or a fixed amount); the total never exceeds the cap, a percentage of the monthly fee of the period.
 */
final class PenaltyCalculator
{
    /**
     * @param  list<array{type: PenaltyType, value: string}>  $breaches  one entry per breached target
     * @return array{gross: string, capped: string, cap: string|null}
     */
    public function calculate(array $breaches, string $monthlyFee, ?string $capPercent): array
    {
        $gross = '0';

        foreach ($breaches as $breach) {
            $gross = Decimal::add($gross, match ($breach['type']) {
                PenaltyType::NONE => '0',
                PenaltyType::PERCENT_OF_FEE => Decimal::div(Decimal::mul($monthlyFee, $breach['value'], 8), '100', 8),
                PenaltyType::FIXED => $breach['value'],
            }, 8);
        }

        $gross = Decimal::money($gross);
        $cap = $capPercent === null ? null : Decimal::money(Decimal::div(Decimal::mul($monthlyFee, $capPercent, 8), '100', 8));
        $capped = $cap !== null ? Decimal::min($gross, $cap) : $gross;

        return ['gross' => $gross, 'capped' => $capped, 'cap' => $cap];
    }
}
