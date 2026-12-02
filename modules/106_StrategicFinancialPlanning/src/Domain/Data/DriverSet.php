<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Data;

/**
 * Scenario drivers: a global value per driver and optional month range overrides (the narrowest range wins, then the latest).
 */
final readonly class DriverSet
{
    /**
     * @param  array<string, float>  $values
     * @param  array<string, list<array{from: int|null, to: int|null, value: float}>>  $overrides
     */
    public function __construct(public array $values, public array $overrides = []) {}

    public function get(string $key, int $month = 1): float
    {
        $best = null;
        $bestSpan = PHP_INT_MAX;

        foreach ($this->overrides[$key] ?? [] as $override) {
            $from = $override['from'] ?? 1;
            $to = $override['to'] ?? PHP_INT_MAX;

            if ($month >= $from && $month <= $to && ($to - $from) <= $bestSpan) {
                $best = $override['value'];
                $bestSpan = $to - $from;
            }
        }

        return $best ?? ($this->values[$key] ?? 0.0);
    }

    /**
     * @param  array<string, float>  $changes
     */
    public function with(array $changes): self
    {
        return new self(array_replace($this->values, $changes), $this->overrides);
    }

    /** The same drivers with one driver shifted by a delta (its month overrides move by the same delta). */
    public function shifted(string $key, float $delta): self
    {
        $overrides = $this->overrides;

        foreach ($overrides[$key] ?? [] as $index => $override) {
            $overrides[$key][$index]['value'] = $override['value'] + $delta;
        }

        return new self(array_replace($this->values, [$key => ($this->values[$key] ?? 0.0) + $delta]), $overrides);
    }
}
