<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ProRataResult;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RateInterval;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TreatmentLine;

/**
 * Pro rata temporis allocation of a supply across the rate intervals that its service period crosses (Swiss Art. 115 MWSTG, AFC Info 19): the net amount
 * is shared by time, every part takes the rate valid on its days, the VAT is rounded per line (0.05 CHF for Swiss francs) and the last part absorbs the
 * rounding of the allocation, so the parts always add up to the document amount. A period inside one interval gives a single line.
 */
final class ProRataSplitCalculator
{
    /**
     * @param  list<RateInterval>  $intervals  the intervals overlapping the period
     */
    public function split(array $intervals, CarbonImmutable $start, CarbonImmutable $end, string $netAmount, string $currency, AllocationMethod $method = AllocationMethod::DayCount): ProRataResult
    {
        $start = $start->startOfDay();
        $end = $end->startOfDay();

        if ($end->lessThan($start)) {
            throw TaxEngineException::because('invalid_period', ['from' => $start->toDateString(), 'to' => $end->toDateString()]);
        }

        $segments = $this->segments($intervals, $start, $end);
        $units = array_map(fn (array $segment): int => $this->units($segment['start'], $segment['end'], $method), $segments);
        $totalUnits = max(1, array_sum($units));
        $total = Money::toMinor($netAmount);

        $lines = [];
        $allocated = 0;
        $exactScaled = 0;
        $vatSum = 0;
        $count = count($segments);

        foreach ($segments as $index => $segment) {
            $net = $index === $count - 1 ? $total - $allocated : Money::divideHalfUp($total * $units[$index], $totalUnits);
            $allocated += $net;
            $rate = $segment['interval']->rateMilli();
            $vat = Money::roundVat(Money::vatOf($net, $rate), $currency);
            $exactScaled += $net * $rate;
            $vatSum += $vat;

            $lines[] = new TreatmentLine(
                periodStart: $segment['start'],
                periodEnd: $segment['end'],
                days: (int) $segment['start']->diff($segment['end'])->days + 1,
                units: $units[$index],
                vatCode: $segment['interval']->vatCode,
                ratePercent: $segment['interval']->percentageRate,
                netAmount: Money::fromMinor($net),
                vatAmount: Money::fromMinor($vat),
                grossAmount: Money::fromMinor($net + $vat),
                estvFormCode: $segment['interval']->estvFormCode,
                sdiNaturaCode: $segment['interval']->sdiNaturaCode,
                allocationShare: number_format($units[$index] / $totalUnits * 100, 4, '.', ''),
            );
        }

        return new ProRataResult(
            lines: $lines,
            isSplit: $count > 1,
            boundaryDates: array_map(static fn (array $segment): string => $segment['start']->toDateString(), array_slice($segments, 1)),
            allocationMethod: $method->value,
            totalUnits: (int) array_sum($units),
            totalNet: Money::fromMinor($total),
            totalVat: Money::fromMinor($vatSum),
            totalGross: Money::fromMinor($total + $vatSum),
            roundingAdjustment: number_format(($vatSum * Money::RATE_DIVISOR - $exactScaled) / (Money::RATE_DIVISOR * 100), 4, '.', ''),
        );
    }

    /**
     * The sub-periods of the period, one per interval it touches.
     *
     * @param  list<RateInterval>  $intervals
     * @return list<array{interval: RateInterval, start: CarbonImmutable, end: CarbonImmutable}>
     */
    private function segments(array $intervals, CarbonImmutable $start, CarbonImmutable $end): array
    {
        $segments = [];
        $cursor = $start;

        while ($cursor->lessThanOrEqualTo($end)) {
            $interval = null;

            foreach ($intervals as $candidate) {
                if ($candidate->contains($cursor)) {
                    $interval = $candidate;

                    break;
                }
            }

            if ($interval === null) {
                throw TaxEngineException::because('no_rate_for_date', ['date' => $cursor->toDateString()]);
            }

            $segmentEnd = $interval->validTo === null || $interval->validTo->startOfDay()->greaterThan($end) ? $end : $interval->validTo->startOfDay();
            $segments[] = ['interval' => $interval, 'start' => $cursor, 'end' => $segmentEnd];
            $cursor = $segmentEnd->addDay();
        }

        return $segments;
    }

    private function units(CarbonImmutable $start, CarbonImmutable $end, AllocationMethod $method): int
    {
        if ($method === AllocationMethod::DayCount) {
            return (int) $start->diff($end)->days + 1;
        }

        // European 30/360 over [start, end + 1 day): a full calendar month is 30 units, so 1 July to 31 December is 180.
        $exclusiveEnd = $end->addDay();
        $d1 = min(30, $start->day);
        $d2 = min(30, $exclusiveEnd->day);

        return ($exclusiveEnd->year - $start->year) * 360 + ($exclusiveEnd->month - $start->month) * 30 + ($d2 - $d1);
    }
}
