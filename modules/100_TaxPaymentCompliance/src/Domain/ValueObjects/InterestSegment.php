<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\ValueObjects;

/** Interest accrued over a run of days that share one calendar year and one rate. Amounts are in cents, unrounded precision kept in `exactCents`. */
final readonly class InterestSegment
{
    public function __construct(
        public int $year,
        public string $from,
        public string $to,
        public int $days,
        public int $daysInYear,
        public float $annualPercent,
        public float $exactCents,
    ) {}

    /**
     * @return array{year: int, from: string, to: string, days: int, days_in_year: int, annual_percent: float, amount: string}
     */
    public function toArray(): array
    {
        return [
            'year' => $this->year,
            'from' => $this->from,
            'to' => $this->to,
            'days' => $this->days,
            'days_in_year' => $this->daysInYear,
            'annual_percent' => $this->annualPercent,
            'amount' => number_format($this->exactCents / 100, 2, '.', ''),
        ];
    }
}
