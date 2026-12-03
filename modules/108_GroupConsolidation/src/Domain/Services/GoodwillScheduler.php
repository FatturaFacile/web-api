<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Subsequent measurement of the first consolidation difference: straight-line amortization over 5 to 10 years (OIC 17 / Swiss GAAP FER 30) or impairment
 * only (IFRS 3), by fiscal year. The year of the acquisition is pro-rated by the days from the acquisition date to the year end. A negative difference
 * (badwill / consolidation reserve) is released over the same horizon. `$impairments` are the write-downs recorded by the user by fiscal year.
 */
final class GoodwillScheduler
{
    private const int MaxYears = 60;

    /**
     * @param  string  $amount  Absolute first consolidation difference
     * @param  array<int, string>  $impairments  Write-down by fiscal year
     * @return list<array{fiscal_year: int, opening: string, amortization: string, impairment: string, accumulated_amortization: string, net_book_value: string}>
     */
    public function schedule(string $amount, GoodwillPolicy $policy, ?int $years, ?string $acquisitionDate, int $toFiscalYear, array $impairments = []): array
    {
        if (Dec::isZero($amount)) {
            return [];
        }

        $start = $acquisitionDate !== null ? CarbonImmutable::parse($acquisitionDate) : CarbonImmutable::create($toFiscalYear, 1, 1);
        $firstYear = $start->year;

        if ($firstYear > $toFiscalYear) {
            return [];
        }

        $life = max(1, $years ?? 5);
        $annual = Dec::div($amount, (string) $life);
        $opening = Dec::norm($amount);
        $accumulated = Dec::zero();
        $rows = [];

        for ($year = $firstYear; $year <= $toFiscalYear && ($year - $firstYear) < self::MaxYears; $year++) {
            $amortization = Dec::zero();

            if ($policy === GoodwillPolicy::Amortize) {
                $fraction = $year === $firstYear ? $this->yearFraction($start) : '1';
                $amortization = Dec::min(Dec::mul($annual, $fraction), $opening);
            }

            $impairment = Dec::min($impairments[$year] ?? Dec::zero(), Dec::sub($opening, $amortization));

            if (Dec::isNegative($impairment)) {
                $impairment = Dec::zero();
            }

            $closing = Dec::sub(Dec::sub($opening, $amortization), $impairment);
            $accumulated = Dec::add($accumulated, Dec::add($amortization, $impairment));

            $rows[] = [
                'fiscal_year' => $year,
                'opening' => $opening,
                'amortization' => $amortization,
                'impairment' => $impairment,
                'accumulated_amortization' => $accumulated,
                'net_book_value' => $closing,
            ];

            $opening = $closing;
        }

        return $rows;
    }

    /**
     * Fraction of the year from the acquisition day (included) to the 31st of December.
     */
    private function yearFraction(CarbonImmutable $start): string
    {
        $daysInYear = $start->isLeapYear() ? 366 : 365;
        $remaining = (int) $start->diffInDays($start->endOfYear()->startOfDay(), true) + 1;

        return bcdiv((string) min($remaining, $daysInYear), (string) $daysInYear, 12);
    }
}
