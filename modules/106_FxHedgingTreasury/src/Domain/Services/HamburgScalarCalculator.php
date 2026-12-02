<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\DayCountConvention;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Hamburg scalar method (saldo scalare amburghese) on the intercompany current account of a participant: the account balance is kept by value
 * date, every interval between two movements yields a number = balance x days / 100, credit numbers (numeri creditori) for a positive balance and
 * debit numbers (numeri debitori) for a negative one. Interest = numbers x annual rate (%) / divisor (360 for ACT/360 and 30/360, 365 for ACT/365).
 * A positive balance means the participant lends to the pool (lending rate), a negative one that it borrows (borrowing rate).
 */
final class HamburgScalarCalculator
{
    public function divisor(DayCountConvention $convention): string
    {
        return $convention === DayCountConvention::Act365 ? '365' : '360';
    }

    public function days(DayCountConvention $convention, CarbonImmutable $from, CarbonImmutable $toExclusive): int
    {
        if ($convention !== DayCountConvention::Thirty360) {
            return max(0, (int) $from->startOfDay()->diffInDays($toExclusive->startOfDay(), false));
        }

        $d1 = min(30, $from->day);
        $d2 = $toExclusive->day;

        if ($d2 === 31 && $d1 === 30) {
            $d2 = 30;
        }

        return max(0, ($toExclusive->year - $from->year) * 360 + ($toExclusive->month - $from->month) * 30 + ($d2 - $d1));
    }

    /**
     * @param  list<array{value_date: string, balance_after: string}>  $movements  in booking order; the last movement of a day sets the balance of that day
     * @return array{intervals: list<array{from: string, to: string, days: int, balance: string, numbers: string, side: string}>, creditor_numbers: string, debtor_numbers: string, credit_interest: string, debit_interest: string, net_interest: string, closing_balance: string}
     */
    public function statement(array $movements, string $openingBalance, CarbonImmutable $from, CarbonImmutable $to, DayCountConvention $convention, string $creditRatePercent, string $debitRatePercent): array
    {
        $end = $to->startOfDay()->addDay();
        $points = [['date' => $from->startOfDay(), 'balance' => Dec::norm($openingBalance)]];

        foreach ($movements as $movement) {
            $date = CarbonImmutable::parse($movement['value_date'])->startOfDay();

            if ($date->lessThanOrEqualTo($from->startOfDay())) {
                $points[0]['balance'] = Dec::norm($movement['balance_after']);

                continue;
            }

            if ($date->greaterThan($to->startOfDay())) {
                continue;
            }

            $points[] = ['date' => $date, 'balance' => Dec::norm($movement['balance_after'])];
        }

        $intervals = [];
        $creditor = '0';
        $debtor = '0';
        $count = count($points);

        for ($i = 0; $i < $count; $i++) {
            $start = $points[$i]['date'];
            $stop = $i + 1 < $count ? $points[$i + 1]['date'] : $end;
            $days = $this->days($convention, $start, $stop);

            if ($days === 0) {
                continue;
            }

            $balance = $points[$i]['balance'];
            $numbers = Dec::div(Dec::mul($balance, (string) $days), '100');
            $side = Dec::isPositive($balance) ? 'credit' : (Dec::isNegative($balance) ? 'debit' : 'none');

            if ($side === 'credit') {
                $creditor = Dec::add($creditor, $numbers);
            } elseif ($side === 'debit') {
                $debtor = Dec::add($debtor, Dec::abs($numbers));
            }

            $intervals[] = [
                'from' => $start->toDateString(), 'to' => $stop->subDay()->toDateString(), 'days' => $days, 'balance' => Dec::money($balance),
                'numbers' => Dec::round($numbers, 4), 'side' => $side,
            ];
        }

        $divisor = $this->divisor($convention);
        $credit = Dec::money(Dec::div(Dec::mul($creditor, $creditRatePercent), $divisor));
        $debit = Dec::money(Dec::div(Dec::mul($debtor, $debitRatePercent), $divisor));

        return [
            'intervals' => $intervals,
            'creditor_numbers' => Dec::round($creditor, 4),
            'debtor_numbers' => Dec::round($debtor, 4),
            'credit_interest' => $credit,
            'debit_interest' => $debit,
            'net_interest' => Dec::money(Dec::sub($credit, $debit)),
            'closing_balance' => Dec::money($points[$count - 1]['balance']),
        ];
    }
}
