<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Data;

use Carbon\CarbonImmutable;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;

/**
 * Everything the three statement engine needs, already resolved from the plan, the scenario and the ad hoc driver changes.
 */
final readonly class EngineInput
{
    /**
     * @param  list<array{category: string, share_pct: float, volume_growth_delta_pct: float, price_index_delta_pct: float}>  $revenueMix
     * @param  list<HeadcountLine>  $headcount
     * @param  list<CapexItem>  $capex
     * @param  list<DebtFacility>  $debts
     */
    public function __construct(
        public Jurisdiction $jurisdiction,
        public int $horizonMonths,
        public CarbonImmutable $startMonth,
        public OpeningBalance $opening,
        public DriverSet $drivers,
        public array $revenueMix = [],
        public array $headcount = [],
        public array $capex = [],
        public array $debts = [],
    ) {}

    public function withDrivers(DriverSet $drivers): self
    {
        return new self($this->jurisdiction, $this->horizonMonths, $this->startMonth, $this->opening, $drivers, $this->revenueMix, $this->headcount, $this->capex, $this->debts);
    }
}
