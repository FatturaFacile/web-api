<?php

declare(strict_types=1);

namespace Modules\Projects\Support;

use Carbon\CarbonImmutable;
use InvalidArgumentException;

/**
 * An ISO 8601 week (Monday to Sunday), written `2026-W49`.
 */
final readonly class IsoWeek
{
    private function __construct(public int $year, public int $week) {}

    public static function parse(string $value): self
    {
        if (preg_match('/^(\d{4})-W(0[1-9]|[1-4]\d|5[0-3])$/', $value, $matches) !== 1) {
            throw new InvalidArgumentException("Invalid ISO week [{$value}].");
        }

        $week = new self((int) $matches[1], (int) $matches[2]);

        // 2027-W53 does not exist: setISODate would roll it into the next year.
        if ($week->start()->isoWeekYear !== $week->year) {
            throw new InvalidArgumentException("Invalid ISO week [{$value}].");
        }

        return $week;
    }

    public static function fromDate(CarbonImmutable|string $date): self
    {
        $day = $date instanceof CarbonImmutable ? $date : CarbonImmutable::parse($date);

        return new self($day->isoWeekYear, $day->isoWeek);
    }

    public static function isValid(string $value): bool
    {
        try {
            self::parse($value);

            return true;
        } catch (InvalidArgumentException) {
            return false;
        }
    }

    public function start(): CarbonImmutable
    {
        return CarbonImmutable::now()->setISODate($this->year, $this->week, 1)->startOfDay();
    }

    public function end(): CarbonImmutable
    {
        return $this->start()->addDays(6);
    }

    public function previous(): self
    {
        return self::fromDate($this->start()->subWeek());
    }

    public function next(): self
    {
        return self::fromDate($this->start()->addWeek());
    }

    /**
     * The seven dates of the week, Monday first.
     *
     * @return list<string>
     */
    public function dates(): array
    {
        $start = $this->start();

        return array_map(static fn (int $offset): string => $start->addDays($offset)->toDateString(), range(0, 6));
    }

    public function contains(string $date): bool
    {
        return in_array($date, $this->dates(), true);
    }

    public function toString(): string
    {
        return sprintf('%04d-W%02d', $this->year, $this->week);
    }
}
