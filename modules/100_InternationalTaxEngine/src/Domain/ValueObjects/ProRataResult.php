<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

/**
 * Outcome of the pro rata temporis allocation of a supply across the rate intervals of its service period.
 */
final readonly class ProRataResult
{
    /**
     * @param  list<TreatmentLine>  $lines
     * @param  list<string>  $boundaryDates  first day of every interval after the first one (the legal cut-off dates)
     */
    public function __construct(
        public array $lines,
        public bool $isSplit,
        public array $boundaryDates,
        public string $allocationMethod,
        public int $totalUnits,
        public string $totalNet,
        public string $totalVat,
        public string $totalGross,
        public string $roundingAdjustment,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'is_pro_rata_split' => $this->isSplit,
            'boundary_dates' => $this->boundaryDates,
            'allocation_method' => $this->allocationMethod,
            'total_units' => $this->totalUnits,
            'total_net_amount' => $this->totalNet,
            'total_vat_amount' => $this->totalVat,
            'total_gross_amount' => $this->totalGross,
            'rounding_adjustment' => $this->roundingAdjustment,
            'lines' => array_map(static fn (TreatmentLine $line): array => $line->toArray(), $this->lines),
        ];
    }
}
