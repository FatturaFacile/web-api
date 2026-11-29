<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\ValueObjects;

use DateTimeImmutable;
use InvalidArgumentException;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * Data window of a survey reference period: `2026` (year), `2026-Q3` (quarter) or `2026-10` (month). The LSE / RSS wage structure survey is declared per
 * year but reads the payroll of the reference month October.
 */
final readonly class ReferencePeriod
{
    private function __construct(
        public DateTimeImmutable $from,
        public DateTimeImmutable $to,
        public int $year,
        public string $kind,
    ) {}

    public static function forSurvey(SurveyCode $survey, string $period): self
    {
        if ($survey === SurveyCode::LSE_RSS && preg_match('/^\d{4}$/', $period) === 1) {
            return self::month((int) $period, 10);
        }

        if (preg_match('/^(\d{4})$/', $period, $m) === 1) {
            $year = (int) $m[1];

            return new self(new DateTimeImmutable("{$year}-01-01"), new DateTimeImmutable("{$year}-12-31"), $year, 'YEAR');
        }

        if (preg_match('/^(\d{4})-Q([1-4])$/', $period, $m) === 1) {
            $year = (int) $m[1];
            $startMonth = ((int) $m[2] - 1) * 3 + 1;
            $from = new DateTimeImmutable(sprintf('%d-%02d-01', $year, $startMonth));

            return new self($from, $from->modify('+2 months')->modify('last day of this month'), $year, 'QUARTER');
        }

        if (preg_match('/^(\d{4})-(0[1-9]|1[0-2])$/', $period, $m) === 1) {
            return self::month((int) $m[1], (int) $m[2]);
        }

        throw new InvalidArgumentException("Unsupported reference period [{$period}].");
    }

    public static function isValid(string $period): bool
    {
        return preg_match('/^\d{4}(-Q[1-4]|-(0[1-9]|1[0-2]))?$/', $period) === 1;
    }

    public static function month(int $year, int $month): self
    {
        $from = new DateTimeImmutable(sprintf('%d-%02d-01', $year, $month));

        return new self($from, $from->modify('last day of this month'), $year, 'MONTH');
    }

    public function fullYear(): self
    {
        return new self(new DateTimeImmutable("{$this->year}-01-01"), new DateTimeImmutable("{$this->year}-12-31"), $this->year, 'YEAR');
    }

    public function withBounds(DateTimeImmutable $from, DateTimeImmutable $to): self
    {
        return new self($from, $to, $this->year, $this->kind);
    }

    /**
     * Calendar months touched by the window (1 for a month, 3 for a quarter, 12 for a year).
     */
    public function months(): int
    {
        return ((int) $this->to->format('Y') - (int) $this->from->format('Y')) * 12 + (int) $this->to->format('n') - (int) $this->from->format('n') + 1;
    }

    public function days(): int
    {
        return (int) $this->from->diff($this->to)->days + 1;
    }
}
