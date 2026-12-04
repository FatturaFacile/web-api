<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Carbon\CarbonImmutable;

/**
 * The recurring Italian deadlines paid with the Modello F24 (VAT, withholding, income tax advances and balances, stamp
 * duty on e-invoices), for a calendar year, moved to the next working day when they fall on a weekend or an Italian
 * public holiday. The rules are the ordinary statutory ones: a decree can postpone a date, so the calendar is a
 * planning aid and the payer still checks the current provisions.
 */
final class F24DeadlineCalendar
{
    /**
     * @return list<array{key: string, kind: string, period: string, nominal_date: string, due_date: string, tax_codes: list<string>}>
     */
    public function forYear(int $year): array
    {
        $deadlines = [];

        for ($month = 1; $month <= 12; $month++) {
            $previous = CarbonImmutable::create($year, $month, 1)->subMonthNoOverflow();
            $period = $previous->format('Y-m');
            $deadlines[] = $this->make('vat_monthly', $period, $year, $month, 16, ['60'.str_pad((string) $previous->month, 2, '0', STR_PAD_LEFT)]);
            $deadlines[] = $this->make('withholding', $period, $year, $month, 16, ['1040']);
            $deadlines[] = $this->make('social_security', $period, $year, $month, 16, []);
        }

        $deadlines[] = $this->make('vat_annual_balance', (string) ($year - 1), $year, 3, 16, ['6099']);
        $deadlines[] = $this->make('vat_quarterly', "{$year}-Q1", $year, 5, 16, ['6031']);
        $deadlines[] = $this->make('vat_quarterly', "{$year}-Q2", $year, 8, 20, ['6032']);
        $deadlines[] = $this->make('vat_quarterly', "{$year}-Q3", $year, 11, 16, ['6033']);
        $deadlines[] = $this->make('vat_advance', (string) $year, $year, 12, 27, ['6013', '6035']);

        $deadlines[] = $this->make('income_tax_balance', (string) ($year - 1), $year, 6, 30, ['4001', '2003', '3800']);
        $deadlines[] = $this->make('income_tax_first_advance', (string) $year, $year, 6, 30, ['4033', '2001', '3812']);
        $deadlines[] = $this->make('income_tax_second_advance', (string) $year, $year, 11, 30, ['4034', '2002', '3812']);

        $deadlines[] = $this->make('stamp_duty_einvoice', ($year - 1).'-Q4', $year, 2, (int) CarbonImmutable::create($year, 2, 1)->endOfMonth()->day, ['2524']);
        $deadlines[] = $this->make('stamp_duty_einvoice', "{$year}-Q1", $year, 5, 31, ['2521']);
        $deadlines[] = $this->make('stamp_duty_einvoice', "{$year}-Q2", $year, 9, 30, ['2522']);
        $deadlines[] = $this->make('stamp_duty_einvoice', "{$year}-Q3", $year, 11, 30, ['2523']);

        usort($deadlines, static fn (array $a, array $b): int => [$a['due_date'], $a['kind']] <=> [$b['due_date'], $b['kind']]);

        return $deadlines;
    }

    /**
     * The date itself when it is a working day, otherwise the next working day.
     */
    public function nextWorkingDay(CarbonImmutable $date): CarbonImmutable
    {
        while ($date->isWeekend() || $this->isHoliday($date)) {
            $date = $date->addDay();
        }

        return $date;
    }

    /**
     * Italian public holidays: fixed ones plus Easter Monday.
     */
    public function isHoliday(CarbonImmutable $date): bool
    {
        $fixed = ['01-01', '01-06', '04-25', '05-01', '06-02', '08-15', '11-01', '12-08', '12-25', '12-26'];

        return in_array($date->format('m-d'), $fixed, true) || $date->isSameDay($this->easter($date->year)->addDay());
    }

    /**
     * Easter Sunday (Gauss algorithm, Gregorian calendar).
     */
    public function easter(int $year): CarbonImmutable
    {
        $a = $year % 19;
        $b = intdiv($year, 100);
        $c = $year % 100;
        $d = intdiv($b, 4);
        $e = $b % 4;
        $f = intdiv($b + 8, 25);
        $g = intdiv($b - $f + 1, 3);
        $h = (19 * $a + $b - $d - $g + 15) % 30;
        $i = intdiv($c, 4);
        $k = $c % 4;
        $l = (32 + 2 * $e + 2 * $i - $h - $k) % 7;
        $m = intdiv($a + 11 * $h + 22 * $l, 451);
        $month = intdiv($h + $l - 7 * $m + 114, 31);
        $day = (($h + $l - 7 * $m + 114) % 31) + 1;

        return CarbonImmutable::create($year, $month, $day)->startOfDay();
    }

    /**
     * @param  list<string>  $taxCodes
     * @return array{key: string, kind: string, period: string, nominal_date: string, due_date: string, tax_codes: list<string>}
     */
    private function make(string $kind, string $period, int $year, int $month, int $day, array $taxCodes): array
    {
        $nominal = CarbonImmutable::create($year, $month, $day)->startOfDay();

        return [
            'key' => "{$kind}:{$period}",
            'kind' => $kind,
            'period' => $period,
            'nominal_date' => $nominal->toDateString(),
            'due_date' => $this->nextWorkingDay($nominal)->toDateString(),
            'tax_codes' => $taxCodes,
        ];
    }
}
