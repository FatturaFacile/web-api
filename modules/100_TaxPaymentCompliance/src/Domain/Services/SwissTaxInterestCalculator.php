<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Interest on Swiss tax installments: remunerative interest (interessi rimuneratori / Vergütungszins) on amounts paid before the due date and default
 * interest (interessi moratori / Verzugszins) on amounts paid late or still open after the grace period. Simple interest on a 360 or 365 day basis, in cents.
 */
final class SwissTaxInterestCalculator
{
    /**
     * @param  list<array{due_date: string, billed: int, paid: int, payment_date: string|null}>  $installments  amounts in cents
     * @return array{remunerative: int, default: int, lines: list<array{due_date: string, kind: string, days: int, amount: int}>}
     */
    public function calculate(array $installments, CarbonImmutable $asOf, float $remunerativePercent, float $defaultPercent, int $dayBasis, int $graceDays = 0): array
    {
        $remunerative = 0;
        $default = 0;
        $lines = [];

        foreach ($installments as $installment) {
            $due = CarbonImmutable::parse($installment['due_date'])->startOfDay();
            $paidAt = $installment['payment_date'] === null ? null : CarbonImmutable::parse($installment['payment_date'])->startOfDay();

            if ($paidAt !== null && $installment['paid'] > 0 && $paidAt->lessThan($due)) {
                $days = (int) $paidAt->diffInDays($due);
                $amount = (int) round($installment['paid'] * $remunerativePercent / 100 * $days / $dayBasis);
                $remunerative += $amount;
                $lines[] = ['due_date' => $due->toDateString(), 'kind' => 'remunerative', 'days' => $days, 'amount' => $amount];
            }

            $open = max(0, $installment['billed'] - $installment['paid']);
            $paidLate = $paidAt !== null && $paidAt->greaterThan($due) ? min($installment['billed'], $installment['paid']) : 0;
            $bases = [
                [$paidLate, $paidAt === null ? 0 : (int) $due->diffInDays($paidAt, false) - $graceDays],
                [$open, (int) $due->diffInDays($asOf->startOfDay(), false) - $graceDays],
            ];

            foreach ($bases as [$base, $lateDays]) {
                if ($base > 0 && $lateDays > 0) {
                    $amount = (int) round($base * $defaultPercent / 100 * $lateDays / $dayBasis);
                    $default += $amount;
                    $lines[] = ['due_date' => $due->toDateString(), 'kind' => 'default', 'days' => $lateDays, 'amount' => $amount];
                }
            }
        }

        return ['remunerative' => $remunerative, 'default' => $default, 'lines' => $lines];
    }
}
